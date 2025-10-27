using System;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using GameLogMonitor;
using UI.Core;
using UI.ViewModels;
using UI.Forms;

namespace NewUI
{
    /// <summary>
    /// UI启动器
    /// </summary>
    public class UIStarter
    {
        private readonly IUIDataSource _dataSource;
        private readonly RevenueViewModel _revenueViewModel;
        private readonly FarmingViewModel _farmingViewModel;
        private readonly TradingViewModel _tradingViewModel;
        private readonly PriceViewModel _priceViewModel;
        
        private MainForm _mainForm;
        private Thread _uiThread;
        private static UIStarter _instance;

        public static UIStarter Instance => _instance;

        public UIStarter(
            CurrentDropManager currentDropManager,
            FarmingCostManager farmingCostManager,
            FarmingCostTotalManager farmingCostTotalManager,
            TradingManager tradingManager,
            PriceDataRepository priceDataRepository,
            ProfitCalculationService profitCalculationService,
            TotalDropManager totalDropManager)
        {
            // 创建数据源
            _dataSource = new UIServiceLayer(
                currentDropManager,
                farmingCostManager,
                farmingCostTotalManager,
                tradingManager,
                priceDataRepository,
                profitCalculationService,
                totalDropManager);

            // 创建视图模型
            _revenueViewModel = new RevenueViewModel(_dataSource);
            _farmingViewModel = new FarmingViewModel(_dataSource);
            _tradingViewModel = new TradingViewModel(_dataSource);
            _priceViewModel = new PriceViewModel(_dataSource);
        }

        /// <summary>
        /// 启动Windows Forms UI
        /// </summary>
        public void StartUI()
        {
            _instance = this;

            // 启动UI线程
            _uiThread = new Thread(RunUI)
            {
                IsBackground = false,
                Name = "UI Thread"
            };
            _uiThread.SetApartmentState(ApartmentState.STA);
            _uiThread.Start();
        }

        /// <summary>
        /// 运行UI
        /// </summary>
        private void RunUI()
        {
            try
            {
                // 创建并显示主窗体
                _mainForm = new MainForm(
                    _revenueViewModel,
                    _farmingViewModel,
                    _tradingViewModel,
                    _priceViewModel);
                
                Application.Run(_mainForm);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"UI启动失败: {ex.Message}");
                Console.WriteLine($"堆栈跟踪: {ex.StackTrace}");
            }
        }



        /// <summary>
        /// 清理资源
        /// </summary>
        public void Dispose()
        {
            try
            {
                // 关闭主窗体
                if (_mainForm != null && !_mainForm.IsDisposed)
                {
                    if (_mainForm.InvokeRequired)
                    {
                        _mainForm.Invoke(new Action(() => _mainForm.Close()));
                    }
                    else
                    {
                        _mainForm.Close();
                    }
                }
                
                _uiThread?.Join(2000); // 等待UI线程结束，最多2秒
            }
            catch (Exception ex)
            {
                Console.WriteLine($"UI资源清理失败: {ex.Message}");
            }
        }

    }
}