using Microsoft.AspNetCore.Server.Kestrel.Core.Internal.Http;
using Microsoft.AspNetCore.SignalR;
using System;
using TradingCoins.Server.Hubs;
using TradingCoins.Server.WorkerHandlers;
using TradingCoins.Shared.Abstraction;
using TradingCoins.Shared.Data;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Settings;

namespace TradingCoins.Server.Workers
{
    public class NotificationsHubWorker : BackgroundService
    {
        private const int INTERVAL_MS = 10;

        private readonly ILogger<NotificationsHubWorker> _logger;

        private readonly IWorkerHandler _workerHandler;

        private readonly ICacheService _serverCache;

        private readonly IHubContext<NotificationsHub> _hubContext;

        private readonly Dictionary<HubNotificationType, object> _processDict = new();

        private readonly Dictionary<string, SolTokenEntity> _processSolTokenDict = new();

        private readonly Queue<string> _processSolTokenQueue = new();

        public NotificationsHubWorker(ILogger<NotificationsHubWorker> logger,
            IWorkerHandler workerHandler,
            ICacheService serverCache,
            IHubContext<NotificationsHub> hubContext)
        {
            _logger = logger;
            _workerHandler = workerHandler;
            _serverCache = serverCache;
            _hubContext = hubContext;
        }

        public override async Task StartAsync(CancellationToken cancellationToken)
        {
            _serverCache.ServerSettings.Updated += serverSettings_Updated;
            _serverCache.ServerStatus.Updated += serverStatus_Updated;
            _serverCache.SolToken.Updated += solToken_Updated;
            _serverCache.SolTokenInfoFavorites.Updated += solTokenInfoFavorites_Updated;

            _workerHandler.RegisterAction<NotificationsHubWorker>(INTERVAL_MS, onEveryInterval);

            await base.StartAsync(cancellationToken);

            _logger.LogInformation($"{GetType()}: STARTED");
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            _serverCache.ServerSettings.Updated -= serverSettings_Updated;
            _serverCache.ServerStatus.Updated -= serverStatus_Updated;
            _serverCache.SolToken.Updated -= solToken_Updated;
            _serverCache.SolTokenInfoFavorites.Updated -= solTokenInfoFavorites_Updated;

            _workerHandler.UnregisteredActions<NotificationsHubWorker>();

            await base.StopAsync(cancellationToken);

            _logger.LogInformation($"{GetType()}: STOPPED");
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await _workerHandler.ProcessStepAsync<NotificationsHubWorker>();
            }
        }

        private async Task onEveryInterval()
        {
            {//SERVER_SETTINGS
                var tuple = tryGetTupleToProcess(HubNotificationType.SERVER_SETTINGS);
                if (tuple != null)
                {
                    await _hubContext.Clients.All.SendAsync(tuple.Item1, tuple.Item2);
                    await Task.Delay(INTERVAL_MS);
                }
            }

            {//SERVER_STATUS
                var tuple = tryGetTupleToProcess(HubNotificationType.SERVER_STATUS);
                if (tuple != null)
                {
                    await _hubContext.Clients.All.SendAsync(tuple.Item1, tuple.Item2);
                    await Task.Delay(INTERVAL_MS);
                }
            }

            {//Sol Tokens
                const int MAX_SOL_TOKENS = 1000;

                var tokensToProcess = new List<SolTokenEntity>();

                lock (_processSolTokenDict)
                {
                    //_logger.LogDebug($"Sol Tokens Queue: {_processSolTokenQueue.Count}");

                    for (var i = 0; i < MAX_SOL_TOKENS; i++)
                    {
                        if (!_processSolTokenQueue.TryDequeue(out string? address))
                            break;

                        if (_processSolTokenDict.TryGetValue(address, out SolTokenEntity? solTokenEntity))
                            tokensToProcess.Add(solTokenEntity);
                    }
                }

                if (tokensToProcess.Any())
                    await _hubContext.Clients.All.SendAsync(HubNotificationType.SOL_TOKENS_COLLECTION, tokensToProcess);
            }

            {//Sol Token Info Favorites
                var tuple = tryGetTupleToProcess(HubNotificationType.SOL_TOKEN_INFO_FAVORITES);
                if (tuple != null)
                {
                    await _hubContext.Clients.All.SendAsync(tuple.Item1, tuple.Item2);
                    await Task.Delay(INTERVAL_MS);
                }
            }
        }

        private Task serverSettings_Updated(IEnumerable<ServerSettings> serverSettings)
        {
            if (serverSettings != null && serverSettings.Any())
            {
                lock (_processDict)
                {
                    _processDict[HubNotificationType.SERVER_SETTINGS] = serverSettings.First();
                }
            }

            return Task.CompletedTask;
        }

        private Task serverStatus_Updated(IEnumerable<ServerStatusEntity> serverStatus)
        {
            if (serverStatus != null && serverStatus.Any())
            {
                lock (_processDict)
                {
                    _processDict[HubNotificationType.SERVER_STATUS] = serverStatus.First();
                }
            }

            return Task.CompletedTask;
        }

        private Task solToken_Updated(IEnumerable<SolTokenEntity> tokens)
        {
            if (tokens != null && tokens.Any())
            {
                lock (_processSolTokenDict)
                {
                    foreach (var token in tokens)
                    {
                        if (string.IsNullOrWhiteSpace(token.Address))
                            continue;

                        _processSolTokenDict[token.Address] = token;

                        if (!_processSolTokenQueue.Contains(token.Address))
                            _processSolTokenQueue.Enqueue(token.Address);
                    }
                }
            }

            return Task.CompletedTask;
        }

        private Task solTokenInfoFavorites_Updated(IEnumerable<SolTokenInfoEntity> tokens)
        {
            lock (_processDict)
            {
                _processDict[HubNotificationType.SOL_TOKEN_INFO_FAVORITES] = tokens ?? new SolTokenInfoEntity[0];
            }

            return Task.CompletedTask;
        }

        private Tuple<HubNotificationType, object>? tryGetTupleToProcess(HubNotificationType hubNotificationType)
        {
            lock (_processDict)
            {
                if (!_processDict.ContainsKey(hubNotificationType))
                    return null;

                var result = _processDict[hubNotificationType];

                _processDict.Remove(hubNotificationType);

                return new Tuple<HubNotificationType, object>(hubNotificationType, result);
            }
        }
    }
}