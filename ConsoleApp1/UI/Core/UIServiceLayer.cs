using GameLogMonitor;

namespace UI.Core
{
    /// <summary>
    /// UI服务层 - 统一的数据源访问入口
    /// 职责：封装各个Manager的数据获取，提供统一的接口给UI层
    /// </summary>
    public class UIServiceLayer : IUIDataSource
    {
        private readonly CurrentDropManager _currentDropManager;
        private readonly FarmingCostManager _farmingCostManager;
        private readonly FarmingCostTotalManager _farmingCostTotalManager;
        private readonly TradingManager _tradingManager;
        private readonly PriceDataRepository _priceDataRepository;
        private readonly ProfitCalculationService _profitCalculationService;
        private readonly TotalDropManager _totalDropManager;

        public UIServiceLayer(
            CurrentDropManager currentDropManager,
            FarmingCostManager farmingCostManager,
            FarmingCostTotalManager farmingCostTotalManager,
            TradingManager tradingManager,
            PriceDataRepository priceDataRepository,
            ProfitCalculationService profitCalculationService,
            TotalDropManager totalDropManager)
        {
            _currentDropManager = currentDropManager;
            _farmingCostManager = farmingCostManager;
            _farmingCostTotalManager = farmingCostTotalManager;
            _tradingManager = tradingManager;
            _priceDataRepository = priceDataRepository;
            _profitCalculationService = profitCalculationService;
            _totalDropManager = totalDropManager;
        }

        // ========== 收益数据 ==========
        public CurrentDropSummary GetRevenueSummary()
        {
            return _currentDropManager.GetCurrentDropSummary();
        }

        public IEnumerable<DropRoundData> GetRevenueRounds()
        {
            return _currentDropManager.GetAllDropRounds();
        }

        // ========== 成本数据 ==========
        public IEnumerable<FarmingRoundData> GetFarmingRounds()
        {
            return _farmingCostManager.GetAllFarmingRounds();
        }

        public int GetTotalRounds()
        {
            return _farmingCostTotalManager.GetTotalRounds();
        }

        public double GetTotalCost()
        {
            return _farmingCostTotalManager.GetTotalFarmingCost();
        }

        // ========== 交易数据 ==========
        public TradingSummary GetTradingSummary()
        {
            return _tradingManager.GetTradingSummary();
        }

        // ========== 物价数据 ==========
        public PriceDataSummary GetPriceSummary()
        {
            return _priceDataRepository.GetPriceDataSummary();
        }

        public IEnumerable<ItemPriceInfo> GetAllPrices()
        {
            return _priceDataRepository.GetAllPriceData();
        }


        public System.TimeSpan GetActiveTime()
        {
            var summary = GetRevenueSummary();
            return summary?.ActiveTime ?? TimeSpan.Zero;
        }

        // ========== 利润数据（已计算完成） ==========
        public TotalProfitInfo GetTotalProfit()
        {
            return _profitCalculationService.CalculateTotalProfit();
        }

        public RoundProfitInfo GetCurrentRoundProfit()
        {
            return _profitCalculationService.GetCurrentRoundProfit();
        }

        public System.Collections.Generic.IEnumerable<RoundProfitInfo> GetAllRoundsProfit()
        {
            return _profitCalculationService.GetAllRoundsProfit();
        }

        // ========== 总掉落数据 ==========
        public TotalDropSummary GetTotalDropSummary()
        {
            return _totalDropManager.GetTotalDropSummary();
        }
    }
}
