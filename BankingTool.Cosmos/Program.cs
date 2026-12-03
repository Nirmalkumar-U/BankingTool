using FinPilot.Api.Service;
using Microsoft.Azure.Cosmos;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddSingleton(s =>
{
    var configuration = s.GetRequiredService<IConfiguration>();
    var endpoint = configuration["FinPilotCosmosDb:Endpoint"]
        ?? throw new InvalidOperationException("FinPilotCosmosDb:Endpoint is not configured.");
    var key = configuration["FinPilotCosmosDb:Key"]
        ?? throw new InvalidOperationException("FinPilotCosmosDb:Key is not configured.");

    var options = new CosmosClientOptions
    {
        SerializerOptions = new CosmosSerializationOptions
        {
            PropertyNamingPolicy = CosmosPropertyNamingPolicy.CamelCase
        }
    };

    return new CosmosClient(endpoint, key, options);
});

builder.Services.AddScoped<UserLogService>();
builder.Services.AddScoped<CreditCardLogService>();
builder.Services.AddHostedService<CosmosInitializer>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("cosmos-v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "BankingTool Cosmos API",
        Version = "v1",
        Description = "Azure Cosmos DB endpoints for user login logs and credit-card payment logs."
    });

    options.TagActionsBy(apiDescription =>
    {
        var route = apiDescription.RelativePath ?? string.Empty;

        return route.StartsWith("api/user-logs", StringComparison.OrdinalIgnoreCase)
            ? ["User Logs"]
            : ["Credit Card Logs"];
    });

    options.DocInclusionPredicate((documentName, apiDescription) =>
        documentName == "cosmos-v1" && apiDescription.GroupName == "cosmos-v1");

    options.DescribeAllParametersInCamelCase();
});

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/cosmos-v1/swagger.json", "BankingTool Cosmos API v1");
    options.RoutePrefix = "swagger";
    options.DocumentTitle = "BankingTool Cosmos API";
    options.DisplayRequestDuration();
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
