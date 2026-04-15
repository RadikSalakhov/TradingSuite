using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Text;
using TradingCoins.Application.Abstraction.GeneralHistoryServices;
using TradingCoins.Application.Abstraction.JupiterServices;
using TradingCoins.Application.Abstraction.RepositoryServices;
using TradingCoins.Application.Services.SolnetServices;
using TradingCoins.Shared.Abstraction;
using TradingCoins.Shared.Data;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Utilitis;

namespace TradingCoins.Application.Services.GeneralHistoryServices
{
    public class GeneralHistoryService : IGeneralHistoryService
    {
        private readonly ILogger<SolnetTokensService> _logger;

        private readonly IServiceProvider _serviceProvider;

        private readonly ICacheService _serverCache;

        private readonly IJupiterTokenInfoService _jupiterTokenInfoService;

        private readonly List<GeneralHistoryEntity> _buffer = new List<GeneralHistoryEntity>();

        private DateTime _bufferDT = DateTime.MinValue;

        public GeneralHistoryService(
           ILogger<SolnetTokensService> logger,
           IServiceProvider serviceProvider,
           ICacheService serverCache,
           IJupiterTokenInfoService jupiterTokenInfoService)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            _serverCache = serverCache;
            _jupiterTokenInfoService = jupiterTokenInfoService;
        }

        public async Task Process()
        {
            var serverSettings = _serverCache.ServerSettings.Get();
            if (!serverSettings.Control.TradingBotEnabled)
                return;

            var curDT = CommonUtilities.TrimUtcNowDT(TimeSpan.TicksPerMinute);

            if (_bufferDT == DateTime.MinValue)
                _bufferDT = curDT;

            if (_bufferDT == curDT)
            {
                await addToBuffer();
            }
            else
            {
                await processBuffer();

                _bufferDT = curDT;
            }
        }

        public async Task<IEnumerable<HistoryResponseEntry>> GetHistoryEntries(HistoryRequestEntry request)
        {
            var step = request.Step > 0 ? request.Step : 1;
            var roundTicks = step * TimeSpan.TicksPerMinute;

            return await getHistoryEntries(request, roundTicks);
        }

        private async Task addToBuffer()
        {
            var generalHistory = GeneralHistoryEntity.Create(DateTime.UtcNow);

            generalHistory.Main.SolPrice = _jupiterTokenInfoService.SolPriceUSD;
            generalHistory.Main.RallyCoeff = _serverCache.SolToken.GetRallyCoeff();
            generalHistory.Main.TotalPNLMinus = _serverCache.SolToken.GetTotalPNL(mode: false);
            generalHistory.Main.TotalPNLPlus = _serverCache.SolToken.GetTotalPNL(mode: true);

            _buffer.Add(generalHistory);
        }

        private async Task processBuffer()
        {
            if (!_buffer.Any())
                return;

            using var scope = _serviceProvider.CreateScope();

            var generalHistoryRepositoryService = scope.ServiceProvider.GetRequiredService<IGeneralHistoryRepositoryService>();

            var generalHistory = GeneralHistoryEntity.CreateAverage(_bufferDT, _buffer);

            await generalHistoryRepositoryService.CreateOrUpdate(generalHistory);

            _buffer.Clear();
        }

        private async Task<IEnumerable<HistoryResponseEntry>> getHistoryEntries(HistoryRequestEntry request, long roundTicks)
        {
            if (request == null)
                return [];

            var entitiesDict = await getGeneralHistoryEntities(request.Days, request.Sustain, roundTicks);
            if (!entitiesDict.Any())
                return [];

            var mainCollection = new HistoryResponsesCollection();
            var diffCollection = new HistoryResponsesCollection();
            var cumulativeCollection = new HistoryResponsesCollection();

            //Main
            foreach (var kvp in entitiesDict.OrderBy(v => v.Key))
            {
                var refDT = kvp.Key;
                var generalHistoryEntry = kvp.Value.Main;

                if (request.Main.TotalPNLMinus)
                    addEntry(mainCollection.TotalPNLMinus, "Total PNL Minus", refDT, -generalHistoryEntry.TotalPNLMinus);

                if (request.Main.TotalPNLPlus)
                    addEntry(mainCollection.TotalPNLPlus, "Total PNL Plus", refDT, generalHistoryEntry.TotalPNLPlus);

                if (request.Main.SolPrice)
                    addEntry(mainCollection.SolPrice, "Sol Price", refDT, generalHistoryEntry.SolPrice);

                if (request.Main.TotalPNL)
                    addEntry(mainCollection.TotalPNL, "Total PNL", refDT, generalHistoryEntry.TotalPNL);

                if (request.Main.RallyCoeff)
                    addEntry(mainCollection.RallyCoeff, "Rally Coeff", refDT, generalHistoryEntry.RallyCoeff);
            }

            //Diff
            foreach (var kvp in entitiesDict.OrderBy(v => v.Key))
            {
                var refDT = kvp.Key;
                var generalHistoryEntry = kvp.Value.Diff;

                if (request.Diff.TotalPNLMinus)
                    addEntry(diffCollection.TotalPNLMinus, "DIFF Total PNL Minus", refDT, -generalHistoryEntry.TotalPNLMinus);

                if (request.Diff.TotalPNLPlus)
                    addEntry(diffCollection.TotalPNLPlus, "DIFF Total PNL Plus", refDT, generalHistoryEntry.TotalPNLPlus);

                if (request.Diff.SolPrice)
                    addEntry(diffCollection.SolPrice, "DIFF Sol Price", refDT, generalHistoryEntry.SolPrice);

                if (request.Diff.TotalPNL)
                    addEntry(diffCollection.TotalPNL, "DIFF Total PNL", refDT, generalHistoryEntry.TotalPNL);

                if (request.Diff.RallyCoeff)
                    addEntry(diffCollection.RallyCoeff, "Diff Rally Coeff", refDT, generalHistoryEntry.RallyCoeff);
            }

            //Cumulative
            foreach (var kvp in entitiesDict.OrderBy(v => v.Key))
            {
                var refDT = kvp.Key;
                var generalHistoryEntry = kvp.Value.Cumulative;

                //if (request.Cumulative.TotalPNLMinus)
                addEntry(cumulativeCollection.TotalPNLMinus, "CUM Total PNL Minus", refDT, -generalHistoryEntry.TotalPNLMinus);

                if (request.Cumulative.TotalPNLPlus)
                    addEntry(cumulativeCollection.TotalPNLPlus, "CUM Total PNL Plus", refDT, generalHistoryEntry.TotalPNLPlus);

                //if (request.Cumulative.SolPrice)
                addEntry(cumulativeCollection.SolPrice, "CUM Sol Price", refDT, generalHistoryEntry.SolPrice);

                //if (request.Cumulative.TotalPNL)
                addEntry(cumulativeCollection.TotalPNL, "CUM Total PNL", refDT, generalHistoryEntry.TotalPNL);

                if (request.Cumulative.RallyCoeff)
                    addEntry(cumulativeCollection.RallyCoeff, "CUM Rally Coeff", refDT, generalHistoryEntry.RallyCoeff);
            }

            //Normalize
            mainCollection.Normalize();
            diffCollection.Normalize();
            cumulativeCollection.Normalize();

            //Indicators
            var indicatorAEntries = new List<HistoryResponseEntry>();
            var indicatorBEntries = new List<HistoryResponseEntry>();

            //Indicators
            if (request.IndicatorA && cumulativeCollection.SolPrice.Count == cumulativeCollection.TotalPNL.Count)
            {
                for (var i = 0; i < cumulativeCollection.SolPrice.Count; i++)
                {
                    var refDT = cumulativeCollection.SolPrice[i].RefDT;
                    if (cumulativeCollection.TotalPNL[i].RefDT != refDT)
                        continue;

                    var totalPnl = cumulativeCollection.TotalPNL[i].NormalValue;
                    var solPrice = cumulativeCollection.SolPrice[i].NormalValue;

                    var indicatorValue = totalPnl + solPrice;

                    addEntry(indicatorAEntries, "Indicator A", refDT,
                        MathUtilities.Fit(indicatorValue, 0M, 2M, -1M, 1M),
                        MathUtilities.Fit(indicatorValue, 0M, 2M, 0M, 1M));
                }
            }

            if (request.IndicatorB && cumulativeCollection.SolPrice.Count == cumulativeCollection.TotalPNLMinus.Count)
            {
                for (var i = 0; i < cumulativeCollection.SolPrice.Count; i++)
                {
                    var refDT = cumulativeCollection.SolPrice[i].RefDT;
                    if (cumulativeCollection.TotalPNLMinus[i].RefDT != refDT)
                        continue;

                    var totalPNLMinus = cumulativeCollection.TotalPNLMinus[i].NormalValue;

                    var indicatorValue = MathUtilities.Fit(totalPNLMinus, 0M, 1M, 1M, 0M);

                    addEntry(indicatorBEntries, "Indicator B", refDT,
                        indicatorValue,
                        indicatorValue);
                }
            }

            var result = new List<HistoryResponseEntry>();

            mainCollection.PopulateResult(result, request.Main);
            diffCollection.PopulateResult(result, request.Diff);
            cumulativeCollection.PopulateResult(result, request.Cumulative);

            //Indicators
            if (request.IndicatorA && indicatorAEntries.Any())
                result.AddRange(indicatorAEntries);

            if (request.IndicatorB && indicatorBEntries.Any())
                result.AddRange(indicatorBEntries);

            return result;
        }

        private void addEntry(List<HistoryResponseEntry> entriesList, string name, DateTime refDT, decimal value, decimal normalValue = 0)
        {
            var newEntry = new HistoryResponseEntry
            {
                Name = name,
                RefDT = refDT,
                Value = value,
                NormalValue = normalValue
            };

            entriesList.Add(newEntry);
        }

        private async Task<Dictionary<DateTime, GeneralHistoryEntity>> getGeneralHistoryEntities(int days, decimal sustain, long roundTicks)
        {
            using var scope = _serviceProvider.CreateScope();

            var generalHistoryRepositoryService = scope.ServiceProvider.GetRequiredService<IGeneralHistoryRepositoryService>();

            var fromDT = DateTime.UtcNow.AddDays(-days);

            return await generalHistoryRepositoryService.GetDict(fromDT, sustain, roundTicks);
        }
    }
}