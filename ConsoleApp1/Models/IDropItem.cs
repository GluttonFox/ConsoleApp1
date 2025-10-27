using System;

namespace GameLogMonitor
{
    /// <summary>
    /// 掉落物品信息
    /// </summary>
    public interface IDropItem
    {
        /// <summary>
        /// 物品名称
        /// </summary>
        string ItemName { get; set; }
        
        /// <summary>
        /// 物品基础ID
        /// </summary>
        string ItemBaseId { get; set; }
        
        /// <summary>
        /// 数量
        /// </summary>
        int Quantity { get; set; }
        
        /// <summary>
        /// 单价
        /// </summary>
        double UnitPrice { get; set; }
        
        /// <summary>
        /// 总价
        /// </summary>
        double TotalPrice { get; set; }
    }
}

