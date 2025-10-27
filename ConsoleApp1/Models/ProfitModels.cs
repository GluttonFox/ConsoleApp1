namespace GameLogMonitor
{
    /// <summary>
    /// 总利润信息
    /// </summary>
    public class TotalProfitInfo
    {
        /// <summary>
        /// 总掉落价值
        /// </summary>
        public double TotalDropValue { get; set; }
        
        /// <summary>
        /// 总利润
        /// </summary>
        public double TotalProfit { get; set; }
        
        /// <summary>
        /// 平均每轮利润
        /// </summary>
        public double AverageProfitPerRound { get; set; }
    }
    
    /// <summary>
    /// 轮次利润信息
    /// </summary>
    public class RoundProfitInfo
    {
        /// <summary>
        /// 净利润
        /// </summary>
        public double NetProfit { get; set; }
        
        /// <summary>
        /// 成本价值
        /// </summary>
        public double CostValue { get; set; }
    }
}

