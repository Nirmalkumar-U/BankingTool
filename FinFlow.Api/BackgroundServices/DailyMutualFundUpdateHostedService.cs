using FinFlow.Service.IService;

namespace FinFlow.Api.BackgroundServices
{
    public class DailyMutualFundUpdateHostedService(
        IServiceScopeFactory serviceScopeFactory,
        IConfiguration configuration,
        ILogger<DailyMutualFundUpdateHostedService> logger) : BackgroundService
    {
        private readonly IServiceScopeFactory _serviceScopeFactory = serviceScopeFactory;
        private readonly IConfiguration _configuration = configuration;
        private readonly ILogger<DailyMutualFundUpdateHostedService> _logger = logger;

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var updateHour = GetUpdateHour();

            await RunUpdateAsync(stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                var nextRun = GetNextRunTime(updateHour);
                var delay = nextRun - DateTime.Now;

                try
                {
                    await Task.Delay(delay, stoppingToken);
                    await RunUpdateAsync(stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Daily mutual fund update failed.");
                }
            }
        }

        private async Task RunUpdateAsync(CancellationToken stoppingToken)
        {
            if (stoppingToken.IsCancellationRequested)
            {
                return;
            }

            try
            {
                using var scope = _serviceScopeFactory.CreateScope();
                var mutualFundsService = scope.ServiceProvider.GetRequiredService<IMutualFundsService>();
                var result = await mutualFundsService.InsertDailyMutualFundValue();

                if (!result.Status)
                {
                    _logger.LogWarning("Daily mutual fund update completed with status false.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Daily mutual fund update failed.");
            }
        }

        private int GetUpdateHour()
        {
            var configuredHour = _configuration["AppSettings:MutualFundUpdateHour"];
            return int.TryParse(configuredHour, out var hour) && hour is >= 0 and <= 23
                ? hour
                : 20;
        }

        private static DateTime GetNextRunTime(int updateHour)
        {
            var now = DateTime.Now;
            var nextRun = now.Date.AddHours(updateHour);

            if (now >= nextRun)
            {
                nextRun = nextRun.AddDays(1);
            }

            return nextRun;
        }
    }
}
