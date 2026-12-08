using FinPilot.Library.Service;
using Microsoft.Azure.Cosmos;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

IEncriptDecriptService encryptionService = new EncriptDecriptService();

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
    .AddJsonFile("appsettings.Development.json", optional: true, reloadOnChange: false)
    .AddEnvironmentVariables()
    .Build();

var connectionName = "FinFlowConnection";
var sqlConnectionString = configuration.GetConnectionString(connectionName)
    ?? throw new InvalidOperationException($"Connection string '{connectionName}' is not configured.");
var finFlowEncryptionKey = configuration["FinFlow:EncryptionKey"]
    ?? throw new InvalidOperationException("FinFlow:EncryptionKey is not configured.");
var finPilotEncryptionKey = configuration["FinPilot:EncryptionKey"]
    ?? throw new InvalidOperationException("FinPilot:EncryptionKey is not configured.");

await using var sqlConnection = new SqlConnection(sqlConnectionString);
await sqlConnection.OpenAsync();

var states = await ReadStatesAsync(sqlConnection);
var cities = await ReadCitiesAsync(sqlConnection);
var roles = await ReadRolesAsync(sqlConnection);
var users = await ReadUsersAsync(sqlConnection, encryptionService, finFlowEncryptionKey, finPilotEncryptionKey);
var userRoles = await ReadUserRolesAsync(sqlConnection);

Console.WriteLine($"Read {states.Count} states, {cities.Count} cities, {roles.Count} roles, {users.Count} users, and {userRoles.Count} user-role mappings.");

var cosmosEndpoint = configuration["FinPilotCosmosDb:Endpoint"]
    ?? throw new InvalidOperationException("FinPilotCosmosDb:Endpoint is not configured.");
var cosmosKey = configuration["FinPilotCosmosDb:Key"]
    ?? throw new InvalidOperationException("FinPilotCosmosDb:Key is not configured.");
var databaseName = configuration["FinPilotCosmosDb:DatabaseName"]
    ?? throw new InvalidOperationException("FinPilotCosmosDb:DatabaseName is not configured.");

var cosmosClient = new CosmosClient(cosmosEndpoint, cosmosKey, new CosmosClientOptions
{
    SerializerOptions = new CosmosSerializationOptions
    {
        PropertyNamingPolicy = CosmosPropertyNamingPolicy.CamelCase
    }
});

var databaseResponse = await cosmosClient.CreateDatabaseIfNotExistsAsync(databaseName);
var database = databaseResponse.Database;

await UpsertRecordsAsync(database, "State", "/id", states);
await UpsertRecordsAsync(database, "City", "/id", cities);
await UpsertRecordsAsync(database, "Role", "/id", roles);
await UpsertRecordsAsync(database, "Users", "/id", users);
await UpsertRecordsAsync(database, "UserRole", "/id", userRoles);

cosmosClient.Dispose();
Console.WriteLine("Cosmos DB migration completed successfully.");

static async Task UpsertRecordsAsync<T>(Database database, string containerName, string partitionKeyPath, IReadOnlyCollection<T> records)
{
    var containerResponse = await database.CreateContainerIfNotExistsAsync(containerName, partitionKeyPath);
    var container = containerResponse.Container;

    foreach (var record in records)
    {
        await container.UpsertItemAsync(record);
    }

    Console.WriteLine($"Migrated {records.Count} records to container '{containerName}'.");
}

static async Task<List<State>> ReadStatesAsync(SqlConnection connection)
{
    const string sql = "SELECT StateId, StateName, Abbreviation, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy, IsDeleted FROM [State]";
    await using var command = new SqlCommand(sql, connection);
    await using var reader = await command.ExecuteReaderAsync();
    var records = new List<State>();

    while (await reader.ReadAsync())
    {
        records.Add(new State
        {
            id = $"state-{reader.GetInt32(0)}",
            StateId = reader.GetInt32(0),
            StateName = reader.GetString(1),
            Abbreviation = reader.IsDBNull(2) ? null : reader.GetString(2),
            CreatedDate = reader.GetDateTime(3),
            CreatedBy = reader.GetString(4),
            ModifiedDate = reader.IsDBNull(5) ? null : reader.GetDateTime(5),
            ModifiedBy = reader.IsDBNull(6) ? null : reader.GetString(6),
            IsDeleted = reader.GetBoolean(7)
        });
    }

    return records;
}

static async Task<List<City>> ReadCitiesAsync(SqlConnection connection)
{
    const string sql = "SELECT CityId, StateId, CityName, PostalCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy, IsDeleted FROM City";
    await using var command = new SqlCommand(sql, connection);
    await using var reader = await command.ExecuteReaderAsync();
    var records = new List<City>();

    while (await reader.ReadAsync())
    {
        records.Add(new City
        {
            id = $"city-{reader.GetInt32(0)}",
            CityId = reader.GetInt32(0),
            StateId = reader.GetInt32(1),
            CityName = reader.GetString(2),
            PostalCode = reader.IsDBNull(3) ? null : reader.GetString(3),
            CreatedDate = reader.GetDateTime(4),
            CreatedBy = reader.GetString(5),
            ModifiedDate = reader.IsDBNull(6) ? null : reader.GetDateTime(6),
            ModifiedBy = reader.IsDBNull(7) ? null : reader.GetString(7),
            IsDeleted = reader.GetBoolean(8)
        });
    }

    return records;
}

static async Task<List<Role>> ReadRolesAsync(SqlConnection connection)
{
    const string sql = "SELECT RoleId, RoleName, RoleCode, RoleLevel, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy, IsDeleted FROM Role";
    await using var command = new SqlCommand(sql, connection);
    await using var reader = await command.ExecuteReaderAsync();
    var records = new List<Role>();

    while (await reader.ReadAsync())
    {
        records.Add(new Role
        {
            id = $"role-{reader.GetInt32(0)}",
            RoleId = reader.GetInt32(0),
            RoleName = reader.GetString(1),
            RoleCode = reader.GetString(2),
            RoleLevel = reader.GetInt32(3),
            CreatedDate = reader.GetDateTime(4),
            CreatedBy = reader.GetString(5),
            ModifiedDate = reader.IsDBNull(6) ? null : reader.GetDateTime(6),
            ModifiedBy = reader.IsDBNull(7) ? null : reader.GetString(7),
            IsDeleted = reader.GetBoolean(8)
        });
    }

    return records;
}

static async Task<List<Users>> ReadUsersAsync(SqlConnection connection, IEncriptDecriptService encryptionService, string finFlowKey, string finPilotKey)
{
    const string sql = "SELECT UserId, Password, EmailId, FirstName, LastName, City, [State], IsActive, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy, IsDeleted FROM Users";
    await using var command = new SqlCommand(sql, connection);
    await using var reader = await command.ExecuteReaderAsync();
    var records = new List<Users>();

    while (await reader.ReadAsync())
    {
        var encryptedPassword = reader.GetString(1);
        string plaintextPassword;

        try
        {
            plaintextPassword = encryptionService.DecryptData(encryptedPassword, finFlowKey);
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException($"Could not decrypt password for user ID {reader.GetInt32(0)}.", exception);
        }

        records.Add(new Users
        {
            id = $"user-{reader.GetInt32(0)}",
            UserId = reader.GetInt32(0),
            Password = encryptionService.EncryptData(plaintextPassword, finPilotKey),
            EmailId = reader.GetString(2),
            FirstName = reader.GetString(3),
            LastName = reader.GetString(4),
            CityId = reader.GetInt32(5),
            StateId = reader.GetInt32(6),
            IsActive = reader.GetBoolean(7),
            CreatedDate = reader.GetDateTime(8),
            CreatedBy = reader.GetString(9),
            ModifiedDate = reader.IsDBNull(10) ? null : reader.GetDateTime(10),
            ModifiedBy = reader.IsDBNull(11) ? null : reader.GetString(11),
            IsDeleted = reader.GetBoolean(12)
        });
    }

    return records;
}

static async Task<List<UserRole>> ReadUserRolesAsync(SqlConnection connection)
{
    const string sql = "SELECT UserId, RoleId FROM UserRole";
    await using var command = new SqlCommand(sql, connection);
    await using var reader = await command.ExecuteReaderAsync();
    var records = new List<UserRole>();

    while (await reader.ReadAsync())
    {
        var userId = reader.GetInt32(0);
        var roleId = reader.GetInt32(1);
        records.Add(new UserRole
        {
            id = $"user-role-{userId}-{roleId}",
            UserId = userId,
            RoleId = roleId
        });
    }

    return records;
}

sealed class State
{
    public string id { get; set; } = string.Empty;
    public int StateId { get; set; }
    public string StateName { get; set; } = string.Empty;
    public string? Abbreviation { get; set; }
    public DateTime CreatedDate { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? ModifiedDate { get; set; }
    public string? ModifiedBy { get; set; }
    public bool IsDeleted { get; set; }
}

sealed class City
{
    public string id { get; set; } = string.Empty;
    public int CityId { get; set; }
    public int StateId { get; set; }
    public string CityName { get; set; } = string.Empty;
    public string? PostalCode { get; set; }
    public DateTime CreatedDate { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? ModifiedDate { get; set; }
    public string? ModifiedBy { get; set; }
    public bool IsDeleted { get; set; }
}

sealed class Role
{
    public string id { get; set; } = string.Empty;
    public int RoleId { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public string RoleCode { get; set; } = string.Empty;
    public int RoleLevel { get; set; }
    public DateTime CreatedDate { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? ModifiedDate { get; set; }
    public string? ModifiedBy { get; set; }
    public bool IsDeleted { get; set; }
}

sealed class Users
{
    public string id { get; set; } = string.Empty;
    public int UserId { get; set; }
    public string Password { get; set; } = string.Empty;
    public string EmailId { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public int CityId { get; set; }
    public int StateId { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? ModifiedDate { get; set; }
    public string? ModifiedBy { get; set; }
    public bool IsDeleted { get; set; }
}

sealed class UserRole
{
    public string id { get; set; } = string.Empty;
    public int UserId { get; set; }
    public int RoleId { get; set; }
}
