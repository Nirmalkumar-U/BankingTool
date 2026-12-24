using Autofac;
using FinFlow.Api.ApplicationSetUp;
using FinFlow.Api.BackgroundServices;
using FinFlow.Api.CustomeDI;

namespace FinFlow.Api
{
    public class Startup(IConfiguration configuration)
    {
        public IConfiguration Configuration { get; } = configuration;
        public void ConfigureDI(ContainerBuilder builder)
        {
            builder.RegisterModule(new FinFlowModule());
        }
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddDefaultService(Configuration);
            services.AddConnection(Configuration);
            services.AddSingletonService();
            services.AddHostedService<DailyMutualFundUpdateHostedService>();
            services.AddJWTService(Configuration);
        }
        public void Configure(WebApplication app, IWebHostEnvironment env, IHostApplicationLifetime hostApplicationLifetime, IHttpContextAccessor httpContextAccessor)
        {
            app.AddMiddleware(Configuration);
            app.AddDefaultMiddleware(env);
            ApplicationAppContext.ApplicationAppContext.Configure(httpContextAccessor, Configuration);
        }
    }
}
