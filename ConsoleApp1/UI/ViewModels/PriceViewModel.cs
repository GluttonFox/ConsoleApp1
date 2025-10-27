using System.Collections.Generic;
using System.Linq;
using UI.Core;
using GameLogMonitor;

namespace UI.ViewModels
{
    /// <summary>
    /// 物价视图模型 - 管理物价相关的显示数据
    /// </summary>
    public class PriceViewModel : BaseViewModel
    {
        public PriceViewModel(IUIDataSource dataSource) : base(dataSource) { }

        /// <summary>
        /// 物价显示数据
        /// </summary>
        public PriceDisplayData Data { get; private set; }

        public override void Refresh()
        {
            var summary = DataSource.GetPriceSummary();
            var allPrices = DataSource.GetAllPrices();

            Data = new PriceDisplayData
            {
                TotalItems = summary?.TotalItems ?? 0,
                AveragePrice = summary?.AveragePrice ?? 0.0,
                MaxPrice = summary?.MaxPrice ?? 0.0,
                MinPrice = summary?.MinPrice ?? 0.0,
                LastUpdateTime = summary?.LastUpdateTime ?? 0,
                DataSource = summary?.DataSource,
                TypeCounts = summary?.TypeCounts?.ToDictionary(x => x.Key, x => x.Value) ?? new Dictionary<string, int>(),
                Prices = allPrices.ToList()
            };
        }
    }

    /// <summary>
    /// 物价显示数据 - 用于UI显示的所有物价相关信息
    /// </summary>
    public class PriceDisplayData
    {
        /// <summary>
        /// 总物品数量
        /// 价格数据中记录的所有物品的总数量
        /// </summary>
        public int TotalItems { get; set; }

        /// <summary>
        /// 平均价格
        /// 所有物品价格的平均值
        /// </summary>
        public double AveragePrice { get; set; }

        /// <summary>
        /// 最高价格
        /// 所有物品中的最高价格
        /// </summary>
        public double MaxPrice { get; set; }

        /// <summary>
        /// 最低价格
        /// 所有物品中的最低价格
        /// </summary>
        public double MinPrice { get; set; }

        /// <summary>
        /// 最后更新时间
        /// Unix时间戳，表示价格数据最后一次更新的时间
        /// </summary>
        public long LastUpdateTime { get; set; }

        /// <summary>
        /// 数据来源
        /// 价格数据的来源标识，如"API"、"文件"等
        /// </summary>
        public string DataSource { get; set; }

        /// <summary>
        /// 按类型统计的数量
        /// 字典，键为物品类型，值为该类型的物品数量
        /// </summary>
        public Dictionary<string, int> TypeCounts { get; set; } = new();

        /// <summary>
        /// 物价列表
        /// 所有物品的价格详细信息，包括物品名称、类型、价格、最后更新时间、数据来源等
        /// </summary>
        public List<ItemPriceInfo> Prices { get; set; } = new();
    }
}
