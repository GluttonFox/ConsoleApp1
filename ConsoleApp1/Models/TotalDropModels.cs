using System;
using System.Collections.Generic;

namespace GameLogMonitor
{
    /// <summary>
    /// 总掉落汇总
    /// </summary>
    public class TotalDropSummary
    {
        /// <summary>
        /// 掉落物品列表
        /// </summary>
        public List<TotalDropInfo> DropItems { get; set; } = new();
    }
    
    /// <summary>
    /// 总掉落信息
    /// </summary>
    public class TotalDropInfo
    {
        /// <summary>
        /// 物品名称
        /// </summary>
        public string ItemName { get; set; } = string.Empty;
        
        /// <summary>
        /// 物品基础ID
        /// </summary>
        public string ItemBaseId { get; set; } = string.Empty;
        
        /// <summary>
        /// 总数量
        /// </summary>
        public int TotalQuantity { get; set; }
        
        /// <summary>
        /// 单价
        /// </summary>
        public double UnitPrice { get; set; }
        
        /// <summary>
        /// 总价
        /// </summary>
        public double TotalPrice { get; set; }
        
        /// <summary>
        /// 首次拾取时间
        /// </summary>
        public DateTime FirstPickupTime { get; set; }
        
        /// <summary>
        /// 最后拾取时间
        /// </summary>
        public DateTime LastPickupTime { get; set; }
        
        /// <summary>
        /// 拾取次数
        /// </summary>
        public int PickupCount { get; set; }
    }
}

