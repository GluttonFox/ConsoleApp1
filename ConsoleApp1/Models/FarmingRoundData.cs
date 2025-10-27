using System;
using System.Collections.Generic;

namespace GameLogMonitor
{
    /// <summary>
    /// 刷图轮次数据
    /// </summary>
    public class FarmingRoundData
    {
        /// <summary>
        /// 轮次编号
        /// </summary>
        public int RoundNumber { get; set; }
        
        /// <summary>
        /// 场景名称
        /// </summary>
        public string SceneName { get; set; } = string.Empty;
        
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime StartTime { get; set; }
        
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime EndTime { get; set; }
        
        /// <summary>
        /// 持续时间
        /// </summary>
        public TimeSpan Duration { get; set; }
        
        /// <summary>
        /// 物品成本列表
        /// </summary>
        public List<ItemFarmingCost> ItemCosts { get; set; } = new();
    }
    
    /// <summary>
    /// 刷图物品成本
    /// </summary>
    public class ItemFarmingCost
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
        /// 数量
        /// </summary>
        public int Quantity { get; set; }
        
        /// <summary>
        /// 单价
        /// </summary>
        public double UnitPrice { get; set; }
        
        /// <summary>
        /// 总价
        /// </summary>
        public double TotalPrice { get; set; }
    }
}

