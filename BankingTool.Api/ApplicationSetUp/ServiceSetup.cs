using FinPilot.Library.Service;
using FinFlow.Service.IService;
using FinFlow.Service.Service;
using FinFlow.Repository.DataContext;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using FinPilot.Library.Dto.Appsettings;
using IMutualFundsService = FinFlow.Service.IService.IMutualFundsService;
using MutualFundsService = FinFlow.Service.Service.MutualFundsService;

namespace FinFlow.Api.ApplicationSetUp
{
    public static class ServiceSetup
    {
        public static IServiceCollection AddDefaultService(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddControllers();
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            services.AddCors(opt =>
            {
                opt.AddPolicy("AllowAllOrigins", builder =>
                {
                    builder.AllowAnyOrigin()
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });

            services.AddControllers().AddJsonOptions(option =>
            {
                option.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                option.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
            });

            services.AddMemoryCache();
            services.AddLazyCache();
            services.AddHttpContextAccessor();

            var appSettings = configuration.GetSection("AppSettings");

            services.Configure<AppSettingsDto>(appSettings);

            // Add services to the container.
            services.AddControllers(options =>
            {
                options.AllowEmptyInputInBodyModelBinding = true;
            });

            services.Configure<GzipCompressionProviderOptions>(options =>
            {
                options.Level = CompressionLevel.Optimal;
            });

            services.AddResponseCompression(options =>
            {
                options.EnableForHttps = true;
                options.Providers.Add<GzipCompressionProvider>();
            });

            services.AddScoped<IEncriptDecriptService, EncriptDecriptService>();
            return services;
        }

        public static IServiceCollection AddConnection(this IServiceCollection services, IConfiguration configuration)
        {
            string branch = ThisAssembly.Git.Branch;
            string connectionString = branch.Contains("dev", StringComparison.OrdinalIgnoreCase)
                ? configuration.GetConnectionString("FinFlowConnection")
                : configuration.GetConnectionString("FinFlowConnection_Local");

            services.AddDbContext<DataContext>(option =>
            {
                option.UseSqlServer(connectionString);
            });
            return services;
        }
        public static IServiceCollection AddSingletonService(this IServiceCollection services)
        {
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddHttpClient<IMutualFundsService, MutualFundsService>();
            return services;
        }
        public static IServiceCollection AddJWTService(this IServiceCollection services, IConfiguration configuration)
        {
            var securityKey = configuration["AppSettings:SecurityKey"];
            var mySecurityKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(securityKey));
            services.AddAuthentication(op =>
            {
                op.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
                op.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                op.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = configuration["AppSettings:Issuer"],
                    ValidateAudience = true,
                    ValidAudience = configuration["AppSettings:Audience"],
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = mySecurityKey,
                    ValidateLifetime = true
                };

                options.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        if (context.Exception is SecurityTokenExpiredException)
                        {
                            context.HttpContext.Items["JwtTokenExpired"] = true;
                        }

                        return Task.CompletedTask;
                    },
                    OnChallenge = async context =>
                    {
                        context.HandleResponse();

                        var isExpired = context.HttpContext.Items.TryGetValue("JwtTokenExpired", out var expired)
                            && expired is true;

                        context.Response.StatusCode = isExpired
                            ? 498
                            : StatusCodes.Status401Unauthorized;
                        context.Response.ContentType = "application/json";

                        await context.Response.WriteAsJsonAsync(new
                        {
                            message = isExpired
                                ? "Token expired, refresh required."
                                : "Unauthorized."
                        });
                    }
                };
            });
            return services;
        }
    }
}
