using System;
using System.Collections.Generic;
using System.Linq;
using UI.Core;
using GameLogMonitor;

namespace UI.ViewModels
{
    /// <summary>
    /// 收益视图模型 - 数据完全来自后端计算，无需UI层计算
    /// </summary>
    public class RevenueViewModel : BaseViewModel
    {
        public RevenueViewModel(IUIDataSource dataSource) : base(dataSource) { }

        /// <summary>
        /// 收益显示数据
        /// </summary>
        public RevenueDisplayData Data { get; private set; }

        public override void Refresh()
        {
            // 总利润
            var totalProfitInfo = DataSource.GetTotalProfit();

            // 当前轮利润
            var currentRoundProfit = DataSource.GetCurrentRoundProfit();

            // 获取统计
            var summary = DataSource.GetRevenueSummary();
            // 获取轮次数据
            var rounds = DataSource.GetRevenueRounds().OrderBy(x => x.RoundNumber);
            //  获取总轮次
            var totalRounds = DataSource.GetTotalRounds();

            // 获取总掉落数据
            var totalDropSummary = DataSource.GetTotalDropSummary();

            // 从活动时间
            var activeTime = summary?.ActiveTime ?? TimeSpan.Zero;
            // 获取总时间
            var totalTime = summary?.TotalTime ?? TimeSpan.Zero;

            Data = new RevenueDisplayData
            {
                ActiveTime = activeTime,
                TotalTime = totalTime,
                TotalDrop = totalProfitInfo?.TotalDropValue ?? 0.0,
                TotalProfit = totalProfitInfo?.TotalProfit ?? 0.0,
                NetProfit = currentRoundProfit?.NetProfit ?? 0.0,
                TotalIncome = totalProfitInfo?.TotalDropValue ?? 0.0,
                TotalRounds = totalRounds,
                Rounds = rounds.ToList(),
                AveragePerRound = totalProfitInfo?.AverageProfitPerRound ?? 0.0,
                AveragePerHour = CalculateAveragePerHour(activeTime, totalProfitInfo?.TotalDropValue ?? 0.0),
                CurrentRoundCost = currentRoundProfit?.CostValue ?? 0.0,
                TotalDropItems = totalDropSummary?.DropItems?.ToList() ?? new List<TotalDropInfo>(),
            };
        }

        private static double CalculateAveragePerHour(TimeSpan totalTime, double totalIncome)
        {
            double hours = Math.Max(1.0, totalTime.TotalHours);
            return hours > 0 ? totalIncome / hours : 0.0;
        }
    }

    /// <summary>
    /// 收益显示数据 - 用于UI显示的所有收益相关信息
    /// </summary>
    public class RevenueDisplayData
    {
        /// <summary>
        /// 有效时间（不包括安全区时间）
        /// 从场景变化中计算得出，排除在安全区的时间
        /// </summary>
        public TimeSpan ActiveTime { get; set; }

        /// <summary>
        /// 总时间（包括安全区时间）
        /// 从开始到现在的总游戏时间
        /// </summary>
        public TimeSpan TotalTime { get; set; }

        /// <summary>
        /// 总掉落价值
        /// 所有轮次掉落物品的总价值（含税）
        /// </summary>
        public double TotalDrop { get; set; }

        /// <summary>
        /// 总利润（总掉落 + 总成本）
        /// 总收入减去总成本，正数表示盈利，负数表示亏损
        /// </summary>
        public double TotalProfit { get; set; }

        /// <summary>
        /// 当前轮利润
        /// 当前正在进行的一轮次的净利润（掉落价值 - 成本）
        /// </summary>
        public double NetProfit { get; set; }

        /// <summary>
        /// 总收入（总掉落 + 税）
        /// 与 TotalDrop 相同，表示实际获得的总价值
        /// </summary>
        public double TotalIncome { get; set; }

        /// <summary>
        /// 总轮次
        /// 从开始到现在完成的刷图轮次总数
        /// </summary>
        public int TotalRounds { get; set; }

        /// <summary>
        /// 轮次数据列表
        /// 每一轮次的详细信息，包括开始时间、结束时间、掉落物品等
        /// </summary>
        public List<DropRoundData> Rounds { get; set; } = new();

        /// <summary>
        /// 平均每轮利润
        /// 总利润除以总轮次，表示平均每轮的盈利水平
        /// </summary>
        public double AveragePerRound { get; set; }

        /// <summary>
        /// 平均每小时利润
        /// 总掉落价值除以有效时间，表示每小时的平均收益
        /// </summary>
        public double AveragePerHour { get; set; }

        /// <summary>
        /// 当前轮成本
        /// 当前轮次消耗的物品总价值
        /// </summary>
        public double CurrentRoundCost { get; set; }

        /// <summary>
        /// 总掉落物品列表
        /// 所有轮次中掉落的物品汇总，包括物品名称、数量、总价值、首次/最后拾取时间等
        /// </summary>
        public List<TotalDropInfo> TotalDropItems { get; set; } = new();
    }
}
