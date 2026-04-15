using System.Globalization;
using System.Xml.XPath;
using TradingCoins.Shared.Data;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Utilitis;

namespace TradingCoins.Infrastructure.JupiterClientServices.DTO
{
    public class JupiterSearchResposneDTO
    {
        public string? id { get; set; }

        public string? name { get; set; }

        public string? symbol { get; set; }

        public string? icon { get; set; }

        public decimal? decimals { get; set; }

        public string? twitter { get; set; }

        public string? telegram { get; set; }

        public string? website { get; set; }

        public string? dev { get; set; }

        public decimal? circSupply { get; set; }

        public decimal? totalSupply { get; set; }

        public string? tokenProgram { get; set; }

        public string? launchpad { get; set; }

        public string? partnerConfig { get; set; }

        public string? graduatedPool { get; set; }

        public string? graduatedAt { get; set; }

        public string? runnerDate { get; set; }

        public decimal? holderCount { get; set; }

        public decimal? fdv { get; set; }

        public decimal? mcap { get; set; }

        public decimal? usdPrice { get; set; }

        public decimal? priceBlockId { get; set; }

        public decimal? liquidity { get; set; }

        public JupiterSearchStatsDTO? stats5m { get; set; }

        public JupiterSearchStatsDTO? stats1h { get; set; }

        public JupiterSearchStatsDTO? stats6h { get; set; }

        public JupiterSearchStatsDTO? stats24h { get; set; }

        public JupiterSearchPoolDTO? firstPool { get; set; }

        public JupiterSearchAuditDTO? audit { get; set; }

        public decimal? organicScore { get; set; }

        public string? organicScoreLabel { get; set; }

        public bool? isVerified { get; set; }

        public string[]? cexes { get; set; }

        public string[]? tags { get; set; }

        public string? updatedAt { get; set; }

        public SolTokenInfoEntity? ToSolTokenInfoEntity()
        {
            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(symbol))
                return null;

            var result = SolTokenInfoEntity.Create(id);

            result.Name = name ?? string.Empty;
            result.Symbol = symbol;
            result.PriceUSD = usdPrice ?? 0M;
            result.CircSupply = circSupply ?? 0M;
            result.TotalSupply = totalSupply ?? 0M;
            result.HoldersAmount = holderCount ?? 0M;
            result.OrganicScore = organicScore ?? 0M;
            result.Liquidity = liquidity ?? 0M;
            result.FDV = fdv ?? 0M;
            result.TopHoldersCoeff = (audit?.topHoldersPercentage ?? 1M) / 100M;
            result.IsVerified = isVerified ?? false;
            result.HighSingleOwnership = audit?.highSingleOwnership ?? false;
            result.HasSecurityIssues = audit?.HasSecurityIssues() ?? false;
            result.TokenProgram = tokenProgram ?? string.Empty;

            if (!string.IsNullOrWhiteSpace(graduatedAt) && DateTime.TryParse(graduatedAt, CultureInfo.InvariantCulture, out DateTime outGraduationDT))
            {
                result.GraduationDT = outGraduationDT;
                result.GraduationDays = (decimal)(DateTime.UtcNow - outGraduationDT).TotalDays;
            }

            result.TxnsTotal.CopyFrom(ToTxnsRanges());
            result.Volume.CopyFrom(ToVolumeRanges());
            result.PriceChange.CopyFrom(ToPriceChangeRanges());

            return result;
        }

        public RangesValues ToTxnsRanges()
        {
            return new RangesValues
            {
                M5 = (stats5m?.numSells ?? 0) + (stats5m?.numBuys ?? 0),
                H1 = (stats1h?.numSells ?? 0) + (stats1h?.numBuys ?? 0),
                H6 = (stats6h?.numSells ?? 0) + (stats6h?.numBuys ?? 0),
                H24 = (stats24h?.numSells ?? 0) + (stats24h?.numBuys ?? 0)
            };
        }

        public RangesValues ToVolumeRanges()
        {
            return new RangesValues
            {
                M5 = (stats5m?.sellVolume ?? 0) + (stats5m?.buyVolume ?? 0),
                H1 = (stats1h?.sellVolume ?? 0) + (stats1h?.buyVolume ?? 0),
                H6 = (stats6h?.sellVolume ?? 0) + (stats6h?.buyVolume ?? 0),
                H24 = (stats24h?.sellVolume ?? 0) + (stats24h?.buyVolume ?? 0)
            };
        }

        public RangesValues ToPriceChangeRanges()
        {
            return new RangesValues
            {
                M5 = (stats5m?.priceChange ?? 0) / 100M,
                H1 = (stats1h?.priceChange ?? 0) / 100M,
                H6 = (stats6h?.priceChange ?? 0) / 100M,
                H24 = (stats24h?.priceChange ?? 0) / 100M
            };
        }
    }
}