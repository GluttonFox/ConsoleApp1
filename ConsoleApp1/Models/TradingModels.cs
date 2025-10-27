using System;
using System.Collections.Generic;

namespace GameLogMonitor
{
    /// <summary>
    /// 交易汇总
    /// </summary>
    public class TradingSummary
    {
        /// <summary>
        /// 购买消耗总数
        /// </summary>
        public int TotalBuyConsumeQuantity { get; set; }
        
        /// <summary>
        /// 购买消耗总值
        /// </summary>
        public double TotalBuyConsumeValue { get; set; }
        
        /// <summary>
        /// 接收获得总数
        /// </summary>
        public int TotalReceiveQuantity { get; set; }
        
        /// <summary>
        /// 接收获得总值
        /// </summary>
        public double TotalReceiveValue { get; set; }
        
        /// <summary>
        /// 净交易利润
        /// </summary>
        public double NetTradingProfit { get; set; }
        
        /// <summary>
        /// 交易物品列表
        /// </summary>
        public List<TradingItemInfo> TradingItems { get; set; } = new();
        
        /// <summary>
        /// 交易记录列表
        /// </summary>
        public List<TradingRecord> TradingRecords { get; set; } = new();
    }
    
    /// <summary>
    /// 交易物品信息
    /// </summary>
    public class TradingItemInfo
    {
        /// <summary>
        /// 物品名称
        /// </summary>
        public string ItemName { get; set; } = string.Empty;
        
        /// <summary>
        /// 接收数量
        /// </summary>
        public int ReceiveQuantity { get; set; }
        
        /// <summary>
        /// 接收价值
        /// </summary>
        public double ReceiveValue { get; set; }
        
        /// <summary>
        /// 购买消耗数量
        /// </summary>
        public int BuyConsumeQuantity { get; set; }
        
        /// <summary>
        /// 购买消耗价值
        /// </summary>
        public double BuyConsumeValue { get; set; }
    }
    
    /// <summary>
    /// 交易记录
    /// </summary>
    public class TradingRecord
    {
        /// <summary>
        /// 交易ID
        /// </summary>
        public string SaleId { get; set; } = string.Empty;
        
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        
        /// <summary>
        /// 购买记录列表
        /// </summary>
        public List<TradingBuyRecord> BuyRecords { get; set; } = new();
        
        /// <summary>
        /// 接收记录列表
        /// </summary>
        public List<TradingReceiveRecord> ReceiveRecords { get; set; } = new();
    }
    
    /// <summary>
    /// 交易购买记录
    /// </summary>
    public class TradingBuyRecord
    {
        /// <summary>
        /// 物品名称
        /// </summary>
        public string ItemName { get; set; } = string.Empty;
        
        /// <summary>
        /// 数量
        /// </summary>
        public int Quantity { get; set; }
    }
    
    /// <summary>
    /// 交易接收记录
    /// </summary>
    public class TradingReceiveRecord
    {
        /// <summary>
        /// 物品名称
        /// </summary>
        public string ItemName { get; set; } = string.Empty;
        
        /// <summary>
        /// 数量
        /// </summary>
        public int Quantity { get; set; }
    }
}

