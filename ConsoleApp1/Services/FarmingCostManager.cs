using System;
using System.Collections.Generic;

namespace GameLogMonitor
{
    /// <summary>
    /// 刷图成本管理器 - 提供测试数据
    /// </summary>
    public class FarmingCostManager
    {
        public IEnumerable<FarmingRoundData> GetAllFarmingRounds()
        {
            return new List<FarmingRoundData>
            {
                new FarmingRoundData
                {
                    RoundNumber = 1,
                    SceneName = "森林深处",
                    StartTime = DateTime.Now.AddHours(-2),
                    EndTime = DateTime.Now.AddHours(-1.8),
                    Duration = TimeSpan.FromMinutes(12),
                    ItemCosts = new List<ItemFarmingCost>
                    {
                        new ItemFarmingCost { ItemName = "体力药水", ItemBaseId = "potion", Quantity = 2, UnitPrice = 100.0, TotalPrice = 200.0 },
                        new ItemFarmingCost { ItemName = "传送卷轴", ItemBaseId = "scroll", Quantity = 1, UnitPrice = 50.0, TotalPrice = 50.0 }
                    }
                },
                new FarmingRoundData
                {
                    RoundNumber = 2,
                    SceneName = "山洞探索",
                    StartTime = DateTime.Now.AddHours(-1.7),
                    EndTime = DateTime.Now.AddHours(-1.5),
                    Duration = TimeSpan.FromMinutes(12),
                    ItemCosts = new List<ItemFarmingCost>
                    {
                        new ItemFarmingCost { ItemName = "体力药水", ItemBaseId = "potion", Quantity = 3, UnitPrice = 100.0, TotalPrice = 300.0 },
                        new ItemFarmingCost { ItemName = "铁剑", ItemBaseId = "sword", Quantity = 1, UnitPrice = 500.0, TotalPrice = 500.0 }
                    }
                }
            };
        }
    }
}

