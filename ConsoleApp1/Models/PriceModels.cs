using System.Collections.Generic;

namespace GameLogMonitor
{
    /// <summary>
    /// 物价数据汇总
    /// </summary>
    public class PriceDataSummary
    {
        /// <summary>
        /// 总物品数
        /// </summary>
        public int TotalItems { get; set; }
        
        /// <summary>
        /// 平均价格
        /// </summary>
        public double AveragePrice { get; set; }
        
        /// <summary>
        /// 最高价格
        /// </summary>
        public double MaxPrice { get; set; }
        
        /// <summary>
        /// 最低价格
        /// </summary>
        public double MinPrice { get; set; }
        
        /// <summary>
        /// 最后更新时间（Unix时间戳）
        /// </summary>
        public long LastUpdateTime { get; set; }
        
        /// <summary>
        /// 数据来源
        /// </summary>
        public string DataSource { get; set; } = string.Empty;
        
        /// <summary>
        /// 类型统计
        /// </summary>
        public Dictionary<string, int> TypeCounts { get; set; } = new();
    }
    
    /// <summary>
    /// 物品价格信息
    /// </summary>
    public class ItemPriceInfo
    {
        /// <summary>
        /// 物品名称
        /// </summary>
        public string Name { get; set; } = string.Empty;
        
        /// <summary>
        /// 类型
        /// </summary>
        public string Type { get; set; } = string.Empty;
        
        /// <summary>
        /// 价格
        /// </summary>
        public double Price { get; set; }
        
        /// <summary>
        /// 最后更新时间（Unix时间戳）
        /// </summary>
        public long LastTime { get; set; }
        
        /// <summary>
        /// 数据来源
        /// </summary>
        public string From { get; set; } = string.Empty;
    }
}

