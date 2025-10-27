using System;
using System.Diagnostics;
using NewUI;
using GameLogMonitor;
using UI.Forms;

namespace ConsoleApp1
{
    /// <summary>
    /// 主程序入口点
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            // 创建所有管理器和服务
            var currentDropManager = new CurrentDropManager();
            var farmingCostManager = new FarmingCostManager();
            var farmingCostTotalManager = new FarmingCostTotalManager();
            var tradingManager = new TradingManager();
            var priceDataRepository = new PriceDataRepository();
            var profitCalculationService = new ProfitCalculationService();
            var totalDropManager = new TotalDropManager();

            // 创建UI启动器
            var uiStarter = new UIStarter(
                currentDropManager,
                farmingCostManager,
                farmingCostTotalManager,
                tradingManager,
                priceDataRepository,
                profitCalculationService,
                totalDropManager);

            // 启动UI
            uiStarter.StartUI();

            Console.WriteLine("游戏数据监控应用已启动...");
            Console.WriteLine("按任意键退出...");
            Console.ReadKey();
        }
    }
}
