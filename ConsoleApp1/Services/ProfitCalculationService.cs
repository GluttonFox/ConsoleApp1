using System.Collections.Generic;
using System.Linq;

namespace GameLogMonitor
{
    /// <summary>
    /// 利润计算服务 - 提供测试数据
    /// </summary>
    public class ProfitCalculationService
    {
        public TotalProfitInfo CalculateTotalProfit()
        {
            return new TotalProfitInfo
            {
                TotalDropValue = 3500.0,
                TotalProfit = 2450.0, // 3500 - 1050
                AverageProfitPerRound = 1225.0
            };
        }

        public RoundProfitInfo GetCurrentRoundProfit()
        {
            return new RoundProfitInfo
            {
                NetProfit = 600.0, // 2000 - 1400 (estimated)
                CostValue = 1400.0
            };
        }

        public IEnumerable<RoundProfitInfo> GetAllRoundsProfit()
        {
            return new List<RoundProfitInfo>
            {
                new RoundProfitInfo { NetProfit = 950.0, CostValue = 250.0 },
                new RoundProfitInfo { NetProfit = 600.0, CostValue = 800.0 }
            };
        }
    }
}

