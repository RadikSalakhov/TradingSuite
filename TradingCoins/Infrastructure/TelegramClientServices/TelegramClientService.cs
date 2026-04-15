using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Collections;
using System.Net;
using TradingCoins.Application.Abstraction.InfrastructureServices;
using TradingCoins.Application.Configuration;
using TradingCoins.Shared.Abstraction;

namespace TradingCoins.Infrastructure.TelegramClientServices
{
    public class TelegramClientService : ITelegramClientService
    {
        private readonly ILogger<TelegramClientService> _logger;

        private readonly TelegramOptions _telegramOptions;

        private readonly ICacheService _serverCache;

        private readonly Queue _messagesQueue = new Queue();

        public TelegramClientService(
            ILogger<TelegramClientService> logger,
            IOptions<TelegramOptions> telegramOptions,
            ICacheService serverCache)
        {
            _logger = logger;
            _telegramOptions = telegramOptions.Value;
            _serverCache = serverCache;
        }

        public async Task SendMessage(string message)
        {
            var url = _telegramOptions.TelegramUrl;
            var token = WebUtility.UrlEncode(_telegramOptions.TelegramBotToken);
            var chatId = _telegramOptions.TelegramChatId;

            if (string.IsNullOrWhiteSpace(url) || string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(chatId))
                return;

            using var httpClient = new HttpClient
            {
                BaseAddress = new Uri(url)
            };

            var requestUri = $"bot{token}/sendMessage?chat_id={chatId}&text={WebUtility.UrlEncode(message)}";

            await httpClient.GetAsync(requestUri);
        }

        public Task EnqueueMessage(string message)
        {
            lock (_messagesQueue)
            {
                _messagesQueue.Enqueue(message);
            }

            return Task.CompletedTask;
        }

        public async Task ProcessMessages()
        {
            var message = string.Empty;
            lock (_messagesQueue)
            {
                if (_messagesQueue.Count > 0)
                    message = _messagesQueue.Dequeue() as string;
            }

            if (!string.IsNullOrWhiteSpace(message))
                await SendMessage(message);
        }
    }
}