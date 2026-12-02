using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;
using System.Text;
using System.Text.Json.Nodes;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
    .AddJsonFile("ocelot.json", optional: false, reloadOnChange: true)
    .AddEnvironmentVariables();

var bankingToolBaseUrl = builder.Configuration["DownstreamServices:BankingToolApi:BaseUrl"]
    ?? throw new InvalidOperationException("DownstreamServices:BankingToolApi:BaseUrl is not configured.");

var bankingToolUri = new Uri(bankingToolBaseUrl);

builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
{
    ["Routes:0:DownstreamScheme"] = bankingToolUri.Scheme,
    ["Routes:0:DownstreamHostAndPorts:0:Host"] = bankingToolUri.Host,
    ["Routes:0:DownstreamHostAndPorts:0:Port"] = bankingToolUri.IsDefaultPort
        ? (bankingToolUri.Scheme == "https" ? "443" : "80")
        : bankingToolUri.Port.ToString()
});

const string angularCorsPolicy = "AngularLocalDevelopment";

builder.Services.AddCors(options =>
{
    options.AddPolicy(angularCorsPolicy, policy => policy
        .WithOrigins(
            "http://localhost:4200",
            "https://localhost:4200",
            "http://localhost:55530",
            "https://localhost:55530",
            "http://127.0.0.1:55530",
            "https://127.0.0.1:55530")
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials());
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSwaggerForOcelot(builder.Configuration);
builder.Services.AddHttpClient("BankingToolApiSwagger", client =>
{
    client.BaseAddress = bankingToolUri;
});
builder.Services.AddHealthChecks();

builder.WebHost.ConfigureKestrel(options =>
{
    options.ConfigureHttpsDefaults(httpsOptions =>
    {
        httpsOptions.SslProtocols = System.Security.Authentication.SslProtocols.Tls12 |
                                     System.Security.Authentication.SslProtocols.Tls13;
    });
});

var securityKey = builder.Configuration["AppSettings:SecurityKey"];
if (!string.IsNullOrWhiteSpace(securityKey))
{
    builder.Services
        .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.SaveToken = true;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = builder.Configuration["AppSettings:Issuer"],
                ValidateAudience = true,
                ValidAudience = builder.Configuration["AppSettings:Audience"],
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(securityKey)),
                ValidateLifetime = true
            };
        });
}

builder.Services.AddOcelot(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerForOcelotUI(options =>
    {
        options.PathToSwaggerGenerator = "/swagger/docs";
        options.ServerOcelot = "/";
    }, options =>
    {
        options.DocumentTitle = "BankingTool API Gateway";
    });
}

app.MapGet("/swagger/v1/swagger.json", async (IHttpClientFactory httpClientFactory) =>
{
    var client = httpClientFactory.CreateClient("BankingToolApiSwagger");
    using var handler = new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
    };
    using var downstreamClient = new HttpClient(handler)
    {
        BaseAddress = bankingToolUri
    };

    try
    {
        var json = await downstreamClient.GetStringAsync("/swagger/v1/swagger.json");
        var document = JsonNode.Parse(json)?.AsObject();
        if (document is not null)
        {
            document["servers"] = new JsonArray(new JsonObject
            {
                ["url"] = app.Configuration["Gateway:BaseUrl"] ?? "https://localhost:7213"
            });
        }

        return Results.Ok(document);
    }
    catch (HttpRequestException exception)
    {
        app.Logger.LogWarning(exception, "Unable to retrieve downstream Swagger document.");
        return Results.Problem("The BankingTool API Swagger document is unavailable.", statusCode: 502);
    }
});

app.UseHttpsRedirection();
app.UseCors(angularCorsPolicy);

app.Use(async (context, next) =>
{
    app.Logger.LogInformation(
        "Gateway request: {Method} {Path}{QueryString} from {RemoteIpAddress}",
        context.Request.Method,
        context.Request.Path,
        context.Request.QueryString,
        context.Connection.RemoteIpAddress);

    await next();

    app.Logger.LogInformation(
        "Gateway response: {Method} {Path} returned {StatusCode}",
        context.Request.Method,
        context.Request.Path,
        context.Response.StatusCode);
});

app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health");
app.MapGet("/", () => Results.Ok(new
{
    service = "BankingTool.ApiGateway",
    status = "Running",
    downstream = bankingToolBaseUrl
}));

await app.UseOcelot();
app.Run();
