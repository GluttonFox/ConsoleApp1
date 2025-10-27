using System;
using System.Collections.Generic;
using GameLogMonitor;

namespace UI.Core
{
    /// <summary>
    /// 数据源接口 - 定义所有UI所需的数据获取方法
    /// 所有数据都已经在Model层完成计算，UI直接使用即可
    /// </summary>
    public interface IUIDataSource
    {
        // 收益数据 (已计算完成)
        CurrentDropSummary GetRevenueSummary();
        IEnumerable<DropRoundData> GetRevenueRounds();
        
        // 成本数据 (已计算完成)
        IEnumerable<FarmingRoundData> GetFarmingRounds();
        int GetTotalRounds();
        double GetTotalCost();
        
        // 交易数据 (已计算完成)
        TradingSummary GetTradingSummary();
        
        // 物价数据
        PriceDataSummary GetPriceSummary();
        IEnumerable<ItemPriceInfo> GetAllPrices();
        
        // 利润数据（已计算完成）
        TotalProfitInfo GetTotalProfit();
        RoundProfitInfo GetCurrentRoundProfit();
        IEnumerable<RoundProfitInfo> GetAllRoundsProfit();
        
        // 总掉落数据( 已计算完成 )
        TotalDropSummary GetTotalDropSummary();
        
        TimeSpan GetActiveTime();
    }
}
