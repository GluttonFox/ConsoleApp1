using System;
using System.Collections.Generic;

namespace GameLogMonitor
{
    /// <summary>
    /// 当前掉落管理器 - 提供测试数据
    /// </summary>
    public class CurrentDropManager
    {
        public CurrentDropSummary GetCurrentDropSummary()
        {
            return new CurrentDropSummary
            {
                ActiveTime = TimeSpan.FromHours(2.5),
                TotalTime = TimeSpan.FromHours(3.0)
            };
        }

        public IEnumerable<DropRoundData> GetAllDropRounds()
        {
            return new List<DropRoundData>
            {
                new DropRoundData
                {
                    RoundNumber = 1,
                    SceneName = "森林深处",
                    StartTime = DateTime.Now.AddHours(-2),
                    EndTime = DateTime.Now.AddHours(-1.8),
                    Duration = TimeSpan.FromMinutes(12),
                    TotalPrice = 1500.0,
                    TotalItems = 5,
                    DropItems = new List<IDropItem>
                    {
                        new DropItem { ItemName = "金币", ItemBaseId = "gold", Quantity = 100, UnitPrice = 1.0, TotalPrice = 100.0 },
                        new DropItem { ItemName = "草药", ItemBaseId = "herb", Quantity = 10, UnitPrice = 50.0, TotalPrice = 500.0 },
                        new DropItem { ItemName = "宝石", ItemBaseId = "gem", Quantity = 3, UnitPrice = 300.0, TotalPrice = 900.0 }
                    }
                },
                new DropRoundData
                {
                    RoundNumber = 2,
                    SceneName = "山洞探索",
                    StartTime = DateTime.Now.AddHours(-1.7),
                    EndTime = DateTime.Now.AddHours(-1.5),
                    Duration = TimeSpan.FromMinutes(12),
                    TotalPrice = 2000.0,
                    TotalItems = 7,
                    DropItems = new List<IDropItem>
                    {
                        new DropItem { ItemName = "金币", ItemBaseId = "gold", Quantity = 150, UnitPrice = 1.0, TotalPrice = 150.0 },
                        new DropItem { ItemName = "矿石", ItemBaseId = "ore", Quantity = 15, UnitPrice = 80.0, TotalPrice = 1200.0 },
                        new DropItem { ItemName = "稀有宝石", ItemBaseId = "rare_gem", Quantity = 1, UnitPrice = 650.0, TotalPrice = 650.0 }
                    }
                }
            };
        }
    }
}

