using TradingCoins.Client.Abstraction;
using TradingCoins.Client.Hubs;

namespace TradingCoins.Client.Services
{
    public class ClientWatchDogService : IClientWatchDogService
    {
        private readonly ILogger<ClientWatchDogService> _logger;
        private readonly IHubClient _hubClient;

        private CancellationTokenSource? _cancellationTokenSource;
        private DateTime _lastDT;

        public ClientWatchDogService(
            ILogger<ClientWatchDogService> logger,
            IHubClient hubClient)
        {
            _logger = logger;
            _hubClient = hubClient;
        }

        public async Task StartAsync()
        {
            await StopAsync();

            _cancellationTokenSource = new CancellationTokenSource();

            await Task.Run(() => worker(_cancellationTokenSource.Token), _cancellationTokenSource.Token);
        }

        public Task StopAsync()
        {
            if (_cancellationTokenSource != null)
            {
                _cancellationTokenSource.Cancel();
                _cancellationTokenSource = null;
            }

            return Task.CompletedTask;
        }

        private async Task worker(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                var elapsedMS = (DateTime.UtcNow - _lastDT).TotalMilliseconds;
                if (elapsedMS < 1000)
                {
                    await Task.Delay(100);
                    continue;
                }

                try
                {
                    await step();
                }
                catch (Exception exp)
                {
                    _logger.LogError(exp, exp.Message);
                }
                finally
                {
                    _lastDT = DateTime.UtcNow;
                }
            }
        }

        private async Task step()
        {
            await _hubClient.CheckConnection();
        }
    }
}