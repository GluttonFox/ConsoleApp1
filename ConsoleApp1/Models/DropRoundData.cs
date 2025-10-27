using System;
using System.Collections.Generic;

namespace GameLogMonitor
{
    /// <summary>
    /// 掉落轮次数据
    /// </summary>
    public class DropRoundData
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
        /// 总价值
        /// </summary>
        public double TotalPrice { get; set; }
        
        /// <summary>
        /// 物品总数
        /// </summary>
        public int TotalItems { get; set; }
        
        /// <summary>
        /// 掉落物品列表
        /// </summary>
        public List<IDropItem> DropItems { get; set; } = new();
    }
}

