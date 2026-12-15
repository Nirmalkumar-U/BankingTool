using FinPilot.Api.CosmosInitializer;
using FinPilot.Api.Domain;
using FinPilot.Api.Service;
using FinPilot.Library.Service;
using FluentValidation;
using Microsoft.Azure.Cosmos;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;


var builder = WebApplication.CreateBuilder(args);

var finFlowBaseUrl = builder.Configuration["FinFlowApi:BaseUrl"]
    ?? throw new InvalidOperationException("FinFlowApi:BaseUrl is not configured.");
var finFlowApiKey = builder.Configuration["FinFlowApi:ApiKey"];
var finFlowTimeoutSeconds = int.TryParse(builder.Configuration["FinFlowApi:TimeoutSeconds"], out var timeoutSeconds)
    ? timeoutSeconds
    : 100;

builder.Services.AddHttpContextAccessor();

builder.Services.AddHttpClient(BaseFinFlowApiService.HttpClientName, client =>
{
    client.BaseAddress = new Uri(finFlowBaseUrl);
    client.Timeout = TimeSpan.FromSeconds(finFlowTimeoutSeconds);
    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

    if (!string.IsNullOrWhiteSpace(finFlowApiKey))
        client.DefaultRequestHeaders.Add("X-Api-Key", finFlowApiKey);
});

builder.Services.AddScoped<IBankAccountService, BankAccountService>();
builder.Services.AddScoped<IBankAccountDomain, BankAccountDomain>();
builder.Services.AddScoped<FinPilot.Library.Service.IWalletService, WalletService>(); 
builder.Services.AddScoped<IWalletDomain, WalletDomain>();
builder.Services.AddScoped<IBudgetService, BudgetService>();
builder.Services.AddScoped<IBudgetDomain, BudgetDomain>();
builder.Services.AddScoped<IBudgetPlannerService, BudgetPlannerService>();
builder.Services.AddScoped<IBudgetPlannerDomain, BudgetPlannerDomain>();
builder.Services.AddScoped<IBulkTransactionService, BulkTransactionService>();
builder.Services.AddScoped<IBulkTransactionDomain, BulkTransactionDomain>();
builder.Services.AddScoped<ICalenderService, CalenderService>();
builder.Services.AddScoped<ICalenderDomain, CalenderDomain>();
builder.Services.AddScoped<INoteService, NoteService>();
builder.Services.AddScoped<INoteDomain, NoteDomain>();
builder.Services.AddScoped<ICreditCardService, CreditCardService>();
builder.Services.AddScoped<ICreditCardDomain, CreditCardDomain>();
builder.Services.AddScoped<ICreditCardTransactionService, CreditCardTransactionService>();
builder.Services.AddScoped<ICreditCardTransactionDomain, CreditCardTransactionDomain>();
builder.Services.AddScoped<ICreditCardStatementService, CreditCardStatementService>();
builder.Services.AddScoped<ICreditCardStatementDomain, CreditCardStatementDomain>();
builder.Services.AddScoped<IMutualFundsService, MutualFundsService>();
builder.Services.AddScoped<IMutualFundsDomain, MutualFundsDomain>();
builder.Services.AddScoped<FinPilot.Library.Service.IUserService, UserService>();
builder.Services.AddScoped<IUserDomain, UserDomain>();
builder.Services.AddScoped<IEncriptDecriptService, EncriptDecriptService>();
builder.Services.AddScoped<IRequestValidationService, RequestValidationService>();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddScoped<IValidatorFactory, ServiceProviderValidatorFactory>();

// Add services to the container.

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
});

const string corsPolicyName = "FinPilotCors";
var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>()
    ?? [builder.Configuration["AppSettings:AllowedOrigin"] ?? "https://localhost:55530"];

builder.Services.AddCors(options =>
{
    options.AddPolicy(corsPolicyName, policy =>
    {
        if (allowedOrigins.Length == 1 && allowedOrigins[0] == "*")
        {
            policy.AllowAnyOrigin()
                .AllowAnyHeader()
                .AllowAnyMethod();
        }
        else
        {
            policy.WithOrigins(allowedOrigins.Where(origin => !string.IsNullOrWhiteSpace(origin)).ToArray())
                .AllowAnyHeader()
                .AllowAnyMethod();
        }
    });
});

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
    options.CustomSchemaIds(type => type.FullName?.Replace('+', '.') ?? type.Name);

    options.SwaggerDoc("cosmos-v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "BankingTool Cosmos API",
        Version = "v1",
        Description = "FinPilot APIs, including BankAccount endpoints and Cosmos data services."
    });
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

app.UseCors(corsPolicyName);

app.UseAuthorization();

app.MapControllers();

app.Run();
