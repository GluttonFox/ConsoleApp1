using System;
using System.Collections.Generic;
using System.Linq;
using UI.Core;
using GameLogMonitor;

namespace UI.ViewModels
{
    /// <summary>
    /// 成本视图模型 - 管理刷图成本相关的显示数据
    /// </summary>
    public class FarmingViewModel : BaseViewModel
    {
        public FarmingViewModel(IUIDataSource dataSource) : base(dataSource) { }

        /// <summary>
        /// 成本显示数据
        /// </summary>
        public FarmingDisplayData Data { get; private set; }

        public override void Refresh()
        {
            // 获取总数据
            var summary = DataSource.GetRevenueSummary();
            var rounds = DataSource.GetFarmingRounds().ToList();
            var currentRound = rounds.LastOrDefault();
            var totalRounds = DataSource.GetTotalRounds();
            var totalCost = DataSource.GetTotalCost();

            // 从模型获取时间信息
            var activeTime = summary?.ActiveTime ?? TimeSpan.Zero;
            var totalTime = summary?.TotalTime ?? TimeSpan.Zero;

            Data = new FarmingDisplayData
            {
                ActiveTime = activeTime,
                TotalTime = totalTime,
                TotalRounds = totalRounds,
                TotalCost = totalCost,
                CurrentRoundNumber = currentRound?.RoundNumber ?? 0,
                CurrentRoundCost = currentRound?.ItemCosts?.Sum(x => x.TotalPrice) ?? 0.0,
                CurrentRoundItems = currentRound?.ItemCosts?.ToList() ?? new List<ItemFarmingCost>()
            };
        }

        /// <summary>
        /// 获取所有轮次
        /// </summary>
        /// <returns>所有刷图轮次的数据列表</returns>
        public List<FarmingRoundData> GetAllFarmingRounds()
        {
            return DataSource.GetFarmingRounds().ToList();
        }
    }

    /// <summary>
    /// 成本显示数据 - 用于UI显示的所有成本相关信息
    /// </summary>
    public class FarmingDisplayData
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
        /// 总轮次
        /// 从开始到现在完成的刷图轮次总数
        /// </summary>
        public int TotalRounds { get; set; }

        /// <summary>
        /// 总成本
        /// 所有轮次中消耗物品的总价值（含税）
        /// </summary>
        public double TotalCost { get; set; }

        /// <summary>
        /// 当前轮次
        /// 正在进行中的轮次编号
        /// </summary>
        public int CurrentRoundNumber { get; set; }

        /// <summary>
        /// 当前轮成本
        /// 当前轮次消耗的物品总价值
        /// </summary>
        public double CurrentRoundCost { get; set; }

        /// <summary>
        /// 当前轮物品成本列表
        /// 当前轮次中每个消耗物品的详细信息，包括物品名称、数量、单价、总价等
        /// </summary>
        public List<ItemFarmingCost> CurrentRoundItems { get; set; } = new();
    }
}
