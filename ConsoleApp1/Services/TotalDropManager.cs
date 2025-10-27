using System;

namespace GameLogMonitor
{
    /// <summary>
    /// 总掉落管理器 - 提供测试数据
    /// </summary>
    public class TotalDropManager
    {
        public TotalDropSummary GetTotalDropSummary()
        {
            return new TotalDropSummary
            {
                DropItems = new List<TotalDropInfo>
                {
                    new TotalDropInfo
                    {
                        ItemName = "金币",
                        ItemBaseId = "gold",
                        TotalQuantity = 250,
                        UnitPrice = 1.0,
                        TotalPrice = 250.0,
                        FirstPickupTime = DateTime.Now.AddHours(-2),
                        LastPickupTime = DateTime.Now.AddHours(-1.5),
                        PickupCount = 10
                    },
                    new TotalDropInfo
                    {
                        ItemName = "草药",
                        ItemBaseId = "herb",
                        TotalQuantity = 10,
                        UnitPrice = 50.0,
                        TotalPrice = 500.0,
                        FirstPickupTime = DateTime.Now.AddHours(-2),
                        LastPickupTime = DateTime.Now.AddHours(-2),
                        PickupCount = 1
                    },
                    new TotalDropInfo
                    {
                        ItemName = "宝石",
                        ItemBaseId = "gem",
                        TotalQuantity = 3,
                        UnitPrice = 300.0,
                        TotalPrice = 900.0,
                        FirstPickupTime = DateTime.Now.AddHours(-2),
                        LastPickupTime = DateTime.Now.AddHours(-2),
                        PickupCount = 3
                    },
                    new TotalDropInfo
                    {
                        ItemName = "矿石",
                        ItemBaseId = "ore",
                        TotalQuantity = 15,
                        UnitPrice = 80.0,
                        TotalPrice = 1200.0,
                        FirstPickupTime = DateTime.Now.AddHours(-1.7),
                        LastPickupTime = DateTime.Now.AddHours(-1.7),
                        PickupCount = 1
                    },
                    new TotalDropInfo
                    {
                        ItemName = "稀有宝石",
                        ItemBaseId = "rare_gem",
                        TotalQuantity = 1,
                        UnitPrice = 650.0,
                        TotalPrice = 650.0,
                        FirstPickupTime = DateTime.Now.AddHours(-1.7),
                        LastPickupTime = DateTime.Now.AddHours(-1.7),
                        PickupCount = 1
                    }
                }
            };
        }
    }
}

