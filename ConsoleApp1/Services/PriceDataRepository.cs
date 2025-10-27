using System;
using System.Collections.Generic;
using System.Linq;

namespace GameLogMonitor
{
    /// <summary>
    /// 物价数据仓库 - 提供测试数据
    /// </summary>
    public class PriceDataRepository
    {
        public PriceDataSummary GetPriceDataSummary()
        {
            var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            
            return new PriceDataSummary
            {
                TotalItems = 10,
                AveragePrice = 500.0,
                MaxPrice = 1000.0,
                MinPrice = 10.0,
                LastUpdateTime = now,
                DataSource = "测试数据",
                TypeCounts = new Dictionary<string, int>
                {
                    { "武器", 3 },
                    { "防具", 3 },
                    { "消耗品", 4 }
                }
            };
        }

        public IEnumerable<ItemPriceInfo> GetAllPriceData()
        {
            var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            
            return new List<ItemPriceInfo>
            {
                new ItemPriceInfo { Name = "铁剑", Type = "武器", Price = 500.0, LastTime = now, From = "交易所" },
                new ItemPriceInfo { Name = "钢剑", Type = "武器", Price = 800.0, LastTime = now, From = "交易所" },
                new ItemPriceInfo { Name = "魔剑", Type = "武器", Price = 1000.0, LastTime = now, From = "交易所" },
                new ItemPriceInfo { Name = "皮甲", Type = "防具", Price = 200.0, LastTime = now, From = "交易所" },
                new ItemPriceInfo { Name = "铁甲", Type = "防具", Price = 450.0, LastTime = now, From = "交易所" },
                new ItemPriceInfo { Name = "金甲", Type = "防具", Price = 900.0, LastTime = now, From = "交易所" },
                new ItemPriceInfo { Name = "体力药水", Type = "消耗品", Price = 100.0, LastTime = now, From = "商店" },
                new ItemPriceInfo { Name = "魔力药水", Type = "消耗品", Price = 150.0, LastTime = now, From = "商店" },
                new ItemPriceInfo { Name = "传送卷轴", Type = "消耗品", Price = 50.0, LastTime = now, From = "商店" },
                new ItemPriceInfo { Name = "复活石", Type = "消耗品", Price = 10.0, LastTime = now, From = "商店" }
            };
        }
    }
}

