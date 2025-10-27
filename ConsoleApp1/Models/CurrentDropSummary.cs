using System;

namespace GameLogMonitor
{
    /// <summary>
    /// 当前掉落汇总
    /// </summary>
    public class CurrentDropSummary
    {
        /// <summary>
        /// 有效时间
        /// </summary>
        public TimeSpan ActiveTime { get; set; }
        
        /// <summary>
        /// 总时间
        /// </summary>
        public TimeSpan TotalTime { get; set; }
    }
}

