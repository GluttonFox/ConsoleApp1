using System.Collections.Generic;
using System.Linq;
using UI.Core;
using GameLogMonitor;

namespace UI.ViewModels
{
    /// <summary>
    /// 交易视图模型 - 管理交易相关的显示数据
    /// </summary>
    public class TradingViewModel : BaseViewModel
    {
        public TradingViewModel(IUIDataSource dataSource) : base(dataSource) { }

        /// <summary>
        /// 交易显示数据
        /// </summary>
        public TradingDisplayData Data { get; private set; }

        public override void Refresh()
        {
            var summary = DataSource.GetTradingSummary();

            Data = new TradingDisplayData
            {
                TotalBuyConsumeQuantity = summary?.TotalBuyConsumeQuantity ?? 0,
                TotalBuyConsumeValue = summary?.TotalBuyConsumeValue ?? 0.0,
                TotalReceiveQuantity = summary?.TotalReceiveQuantity ?? 0,
                TotalReceiveValue = summary?.TotalReceiveValue ?? 0.0,
                NetTradingProfit = summary?.NetTradingProfit ?? 0.0,
                TradingItems = summary?.TradingItems?.ToList() ?? new List<TradingItemInfo>(),
                TradingRecords = summary?.TradingRecords?.ToList() ?? new List<TradingRecord>()
            };
        }
    }

    /// <summary>
    /// 交易显示数据 - 用于UI显示的所有交易相关信息
    /// </summary>
    public class TradingDisplayData
    {
        /// <summary>
        /// 购买时消耗的火总数量
        /// 所有交易中购买商品时消耗的火（特殊货币）的总数量
        /// </summary>
        public int TotalBuyConsumeQuantity { get; set; }

        /// <summary>
        /// 购买时消耗的火总价值
        /// 所有交易中购买商品时消耗的火的总价值
        /// </summary>
        public double TotalBuyConsumeValue { get; set; }

        /// <summary>
        /// 接收获得的物品总数量
        /// 所有交易中接收获得的物品的总数量
        /// </summary>
        public int TotalReceiveQuantity { get; set; }

        /// <summary>
        /// 接收获得的物品总价值
        /// 所有交易中接收获得的物品的总价值
        /// </summary>
        public double TotalReceiveValue { get; set; }

        /// <summary>
        /// 净交易利润
        /// 接收获得价值减去购买消耗价值，正数表示盈利
        /// </summary>
        public double NetTradingProfit { get; set; }

        /// <summary>
        /// 交易物品汇总列表
        /// 按物品分组的交易统计信息，包括每个物品的买入数量、买入价值、接收数量、接收价值等
        /// </summary>
        public List<TradingItemInfo> TradingItems { get; set; } = new();

        /// <summary>
        /// 完整交易记录列表
        /// 每一笔交易的详细信息，包括交易ID、创建时间、购买记录、接收记录等
        /// </summary>
        public List<TradingRecord> TradingRecords { get; set; } = new();
    }
}
