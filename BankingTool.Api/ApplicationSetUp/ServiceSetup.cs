using BankingTool.Model;
using BankingTool.Repository;
using BankingTool.Service.IService;
using BankingTool.Service.Service;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BankingTool.Api.ApplicationSetUp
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
                    builder.WithOrigins(
                            "https://localhost:55530",
                            "http://localhost:55530",
                            "https://127.0.0.1:55530",
                            "http://127.0.0.1:55530")
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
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
            return services;
        }

        public static IServiceCollection AddConnection(this IServiceCollection services, IConfiguration configuration)
        {
            string branch = ThisAssembly.Git.Branch;
            string connectionString = branch.Contains("dev", StringComparison.OrdinalIgnoreCase)
                ? configuration.GetConnectionString("BankingToolConnection")
                : configuration.GetConnectionString("BankingToolConnection_Local");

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
                    OnMessageReceived = context =>
                    {
                        if (context.Request.Cookies.TryGetValue("accessToken", out var accessToken))
                        {
                            context.Token = accessToken;

                            if (IsExpiredToken(accessToken))
                            {
                                context.HttpContext.Items["JwtTokenExpired"] = true;
                            }
                        }

                        return Task.CompletedTask;
                    },
                    OnAuthenticationFailed = context =>
                    {
                        if (IsExpiredException(context.Exception))
                        {
                            context.HttpContext.Items["JwtTokenExpired"] = true;
                        }

                        return Task.CompletedTask;
                    },
                    OnChallenge = async context =>
                    {
                        context.HandleResponse();

                        var isExpired = (context.HttpContext.Items.TryGetValue("JwtTokenExpired", out var expired)
                            && expired is true)
                            || IsExpiredException(context.AuthenticateFailure);

                        if (!isExpired && context.HttpContext.Request.Cookies.TryGetValue("accessToken", out var accessToken))
                        {
                            isExpired = IsExpiredToken(accessToken);
                        }

                        if (isExpired)
                        {
                            context.HttpContext.Items["JwtTokenExpired"] = true;
                        }

                        var statusCode = isExpired
                            ? 498
                            : StatusCodes.Status401Unauthorized;


                        context.Response.StatusCode = statusCode;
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

        private static bool IsExpiredException(Exception? exception)
        {
            while (exception is not null)
            {
                if (exception is SecurityTokenExpiredException)
                {
                    return true;
                }

                exception = exception.InnerException;
            }

            return false;
        }

        private static bool IsExpiredToken(string accessToken)
        {
            try
            {
                var token = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler().ReadJwtToken(accessToken);
                return token.Payload.Exp.HasValue && token.ValidTo < DateTime.UtcNow;
            }
            catch
            {
                return false;
            }
        }
    }
}
