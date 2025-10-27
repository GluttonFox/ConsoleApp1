using System;
using System.Collections.Generic;

namespace GameLogMonitor
{
    /// <summary>
    /// 交易管理器 - 提供测试数据
    /// </summary>
    public class TradingManager
    {
        public TradingSummary GetTradingSummary()
        {
            return new TradingSummary
            {
                TotalBuyConsumeQuantity = 1000,
                TotalBuyConsumeValue = 5000.0,
                TotalReceiveQuantity = 2000,
                TotalReceiveValue = 8000.0,
                NetTradingProfit = 3000.0,
                TradingItems = new List<TradingItemInfo>
                {
                    new TradingItemInfo
                    {
                        ItemName = "武器强化石",
                        ReceiveQuantity = 50,
                        ReceiveValue = 2500.0,
                        BuyConsumeQuantity = 100,
                        BuyConsumeValue = 1500.0
                    },
                    new TradingItemInfo
                    {
                        ItemName = "装备碎片",
                        ReceiveQuantity = 100,
                        ReceiveValue = 5500.0,
                        BuyConsumeQuantity = 900,
                        BuyConsumeValue = 3500.0
                    }
                },
                TradingRecords = new List<TradingRecord>
                {
                    new TradingRecord
                    {
                        SaleId = "T001",
                        CreateTime = DateTime.Now.AddHours(-1),
                        BuyRecords = new List<TradingBuyRecord>
                        {
                            new TradingBuyRecord { ItemName = "金币", Quantity = 500 }
                        },
                        ReceiveRecords = new List<TradingReceiveRecord>
                        {
                            new TradingReceiveRecord { ItemName = "武器强化石", Quantity = 10 }
                        }
                    }
                }
            };
        }
    }
}

