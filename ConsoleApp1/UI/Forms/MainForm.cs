using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using UI.ViewModels;
using GameLogMonitor;

namespace UI.Forms
{
    /// <summary>
    /// 主窗体 - 展示游戏监控数据
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly RevenueViewModel _revenueViewModel;
        private readonly FarmingViewModel _farmingViewModel;
        private readonly TradingViewModel _tradingViewModel;
        private readonly PriceViewModel _priceViewModel;
        
        private readonly TabControl _tabControl;
        private readonly System.Windows.Forms.Timer _refreshTimer;
        
        // SplitContainer引用
        private SplitContainer _revenueSplit;
        private SplitContainer _farmingSplit;
        private SplitContainer _tradingSplit;
        private SplitContainer _priceSplit;
        
        // 详情RichTextBox引用
        private RichTextBox _revenueDetailBox;
        private RichTextBox _farmingDetailBox;
        private RichTextBox _tradingDetailBox;
        private RichTextBox _priceDetailBox;
        
        // 统计RichTextBox引用
        private RichTextBox _revenueStatsBox;
        private RichTextBox _farmingStatsBox;
        private RichTextBox _tradingStatsBox;
        private RichTextBox _priceStatsBox;

        public MainForm(
            RevenueViewModel revenueViewModel,
            FarmingViewModel farmingViewModel,
            TradingViewModel tradingViewModel,
            PriceViewModel priceViewModel)
        {
            _revenueViewModel = revenueViewModel;
            _farmingViewModel = farmingViewModel;
            _tradingViewModel = tradingViewModel;
            _priceViewModel = priceViewModel;
            
            // 初始化窗体
            InitializeForm();
            
            // 创建TabControl
            _tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Microsoft YaHei UI", 9F)
            };
            Controls.Add(_tabControl);
            
            // 创建各个Tab页面
            CreateRevenueTab();
            CreateFarmingTab();
            CreateTradingTab();
            CreatePriceTab();
            
            // 创建刷新定时器
            _refreshTimer = new System.Windows.Forms.Timer
            {
                Interval = 1000, // 每秒刷新一次
                Enabled = true
            };
            _refreshTimer.Tick += RefreshTimer_Tick;
            
            // 立即刷新一次
            RefreshData();
        }

        /// <summary>
        /// 初始化窗体属性
        /// </summary>
        private void InitializeForm()
        {
            Text = "游戏数据监控 - 模型测试界面";
            Size = new Size(1400, 900);
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
        }

        #region 创建各个Tab页面

        private void CreateRevenueTab()
        {
            var tab = new TabPage("收益数据测试");
            
            // 创建分割容器
            var split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterDistance = 300
            };
            
            // 左侧统计区
            var statsPanel = new Panel
            {
                Dock = DockStyle.Fill
            };
            var statsLabel = new Label
            {
                Text = "【收益统计】",
                Dock = DockStyle.Top,
                Height = 30,
                Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };
            var statsTextBox = new RichTextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 9F),
                ReadOnly = true,
                BackColor = Color.FromArgb(245, 245, 245)
            };
            statsPanel.Controls.Add(statsTextBox);
            statsPanel.Controls.Add(statsLabel);
            
            // 保存引用
            _revenueStatsBox = statsTextBox;
            
            // 右侧详情区
            var detailPanel = new Panel
            {
                Dock = DockStyle.Fill
            };
            var detailLabel = new Label
            {
                Text = "【详细信息 - 每个字段的数据】",
                Dock = DockStyle.Top,
                Height = 30,
                Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold),
                ForeColor = Color.DarkGreen
            };
            var detailTextBox = new RichTextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 9F),
                ReadOnly = true,
                ScrollBars = RichTextBoxScrollBars.Vertical,
                BackColor = Color.FromArgb(250, 255, 250)
            };
            detailPanel.Controls.Add(detailTextBox);
            detailPanel.Controls.Add(detailLabel);
            
            split.Panel1.Controls.Add(statsPanel);
            split.Panel2.Controls.Add(detailPanel);
            tab.Controls.Add(split);
            
            // 保存引用
            _revenueSplit = split;
            _revenueDetailBox = detailTextBox;
            _tabControl.TabPages.Add(tab);
        }

        private void CreateFarmingTab()
        {
            var tab = new TabPage("成本数据测试");
            
            var split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterDistance = 300
            };
            
            var statsPanel = new Panel { Dock = DockStyle.Fill };
            var statsLabel = new Label
            {
                Text = "【成本统计】",
                Dock = DockStyle.Top,
                Height = 30,
                Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };
            var statsTextBox = new RichTextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 9F),
                ReadOnly = true,
                BackColor = Color.FromArgb(245, 245, 245)
            };
            statsPanel.Controls.Add(statsTextBox);
            statsPanel.Controls.Add(statsLabel);
            
            // 保存引用
            _farmingStatsBox = statsTextBox;
            
            var detailPanel = new Panel { Dock = DockStyle.Fill };
            var detailLabel = new Label
            {
                Text = "【详细信息 - 每个字段的数据】",
                Dock = DockStyle.Top,
                Height = 30,
                Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold),
                ForeColor = Color.DarkGreen
            };
            var detailTextBox = new RichTextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 9F),
                ReadOnly = true,
                ScrollBars = RichTextBoxScrollBars.Vertical,
                BackColor = Color.FromArgb(255, 250, 245)
            };
            detailPanel.Controls.Add(detailTextBox);
            detailPanel.Controls.Add(detailLabel);
            
            split.Panel1.Controls.Add(statsPanel);
            split.Panel2.Controls.Add(detailPanel);
            tab.Controls.Add(split);
            
            _farmingSplit = split;
            _farmingDetailBox = detailTextBox;
            _tabControl.TabPages.Add(tab);
        }

        private void CreateTradingTab()
        {
            var tab = new TabPage("交易数据测试");
            
            var split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterDistance = 300
            };
            
            var statsPanel = new Panel { Dock = DockStyle.Fill };
            var statsLabel = new Label
            {
                Text = "【交易统计】",
                Dock = DockStyle.Top,
                Height = 30,
                Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };
            var statsTextBox = new RichTextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 9F),
                ReadOnly = true,
                BackColor = Color.FromArgb(245, 245, 245)
            };
            statsPanel.Controls.Add(statsTextBox);
            statsPanel.Controls.Add(statsLabel);
            
            // 保存引用
            _tradingStatsBox = statsTextBox;
            
            var detailPanel = new Panel { Dock = DockStyle.Fill };
            var detailLabel = new Label
            {
                Text = "【详细信息 - 每个字段的数据】",
                Dock = DockStyle.Top,
                Height = 30,
                Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold),
                ForeColor = Color.DarkGreen
            };
            var detailTextBox = new RichTextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 9F),
                ReadOnly = true,
                ScrollBars = RichTextBoxScrollBars.Vertical,
                BackColor = Color.FromArgb(250, 245, 255)
            };
            detailPanel.Controls.Add(detailTextBox);
            detailPanel.Controls.Add(detailLabel);
            
            split.Panel1.Controls.Add(statsPanel);
            split.Panel2.Controls.Add(detailPanel);
            tab.Controls.Add(split);
            
            _tradingSplit = split;
            _tradingDetailBox = detailTextBox;
            _tabControl.TabPages.Add(tab);
        }

        private void CreatePriceTab()
        {
            var tab = new TabPage("物价数据测试");
            
            var split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterDistance = 300
            };
            
            var statsPanel = new Panel { Dock = DockStyle.Fill };
            var statsLabel = new Label
            {
                Text = "【物价统计】",
                Dock = DockStyle.Top,
                Height = 30,
                Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };
            var statsTextBox = new RichTextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 9F),
                ReadOnly = true,
                BackColor = Color.FromArgb(245, 245, 245)
            };
            statsPanel.Controls.Add(statsTextBox);
            statsPanel.Controls.Add(statsLabel);
            
            // 保存引用
            _priceStatsBox = statsTextBox;
            
            var detailPanel = new Panel { Dock = DockStyle.Fill };
            var detailLabel = new Label
            {
                Text = "【详细信息 - 每个字段的数据】",
                Dock = DockStyle.Top,
                Height = 30,
                Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold),
                ForeColor = Color.DarkGreen
            };
            var detailTextBox = new RichTextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 9F),
                ReadOnly = true,
                ScrollBars = RichTextBoxScrollBars.Vertical,
                BackColor = Color.FromArgb(255, 255, 245)
            };
            detailPanel.Controls.Add(detailTextBox);
            detailPanel.Controls.Add(detailLabel);
            
            split.Panel1.Controls.Add(statsPanel);
            split.Panel2.Controls.Add(detailPanel);
            tab.Controls.Add(split);
            
            _priceSplit = split;
            _priceDetailBox = detailTextBox;
            _tabControl.TabPages.Add(tab);
        }

        #endregion

        #region 数据刷新

        private void RefreshTimer_Tick(object sender, EventArgs e)
        {
            RefreshData();
        }

        private void RefreshData()
        {
            try
            {
                // 刷新ViewModel
                _revenueViewModel.Refresh();
                _farmingViewModel.Refresh();
                _tradingViewModel.Refresh();
                _priceViewModel.Refresh();
                
                // 更新UI
                if (this.InvokeRequired)
                {
                    this.Invoke(new Action(UpdateUI));
                }
                else
                {
                    UpdateUI();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"刷新数据失败: {ex.Message}");
            }
        }

        private void UpdateUI()
        {
            UpdateRevenueUI();
            UpdateFarmingUI();
            UpdateTradingUI();
            UpdatePriceUI();
        }

        private void UpdateRevenueUI()
        {
            var data = _revenueViewModel.Data;
            if (data == null) return;
            
            if (_revenueStatsBox == null) return;
            
            var sb = new StringBuilder();
            sb.AppendLine("═══════════════════════════════════════════════════");
            sb.AppendLine("收益数据统计");
            sb.AppendLine("═══════════════════════════════════════════════════");
            sb.AppendLine($"有效时间: {data.ActiveTime:hh\\:mm\\:ss}");
            sb.AppendLine($"总时间: {data.TotalTime:hh\\:mm\\:ss}");
            sb.AppendLine($"总掉落价值: {data.TotalDrop}");
            sb.AppendLine($"总利润: {data.TotalProfit}");
            sb.AppendLine($"当前轮利润: {data.NetProfit}");
            sb.AppendLine($"总收入: {data.TotalIncome}");
            sb.AppendLine($"总轮次: {data.TotalRounds}");
            sb.AppendLine($"平均每轮利润: {data.AveragePerRound}");
            sb.AppendLine($"平均每小时利润: {data.AveragePerHour}");
            sb.AppendLine($"当前轮成本: {data.CurrentRoundCost}");
            sb.AppendLine($"轮次数量: {data.Rounds?.Count ?? 0}");
            sb.AppendLine($"总掉落物品数: {data.TotalDropItems?.Count ?? 0}");
            
            _revenueStatsBox.Text = sb.ToString();
            
            // 右侧显示详细信息
            if (_revenueDetailBox != null)
            {
                _revenueDetailBox.Text = FormatRevenueDetails(data);
            }
        }

        private void UpdateFarmingUI()
        {
            var data = _farmingViewModel.Data;
            if (data == null) return;
            
            if (_farmingStatsBox == null) return;
            
            var sb = new StringBuilder();
            sb.AppendLine("═══════════════════════════════════════════════════");
            sb.AppendLine("成本数据统计");
            sb.AppendLine("═══════════════════════════════════════════════════");
            sb.AppendLine($"有效时间: {data.ActiveTime:hh\\:mm\\:ss}");
            sb.AppendLine($"总时间: {data.TotalTime:hh\\:mm\\:ss}");
            sb.AppendLine($"总轮次: {data.TotalRounds}");
            sb.AppendLine($"总成本: {data.TotalCost}");
            sb.AppendLine($"当前轮次: {data.CurrentRoundNumber}");
            sb.AppendLine($"当前轮成本: {data.CurrentRoundCost}");
            sb.AppendLine($"当前轮物品数: {data.CurrentRoundItems?.Count ?? 0}");
            
            _farmingStatsBox.Text = sb.ToString();
            
            // 右侧显示详细信息
            if (_farmingDetailBox != null)
            {
                _farmingDetailBox.Text = FormatFarmingDetails(data);
            }
        }

        private void UpdateTradingUI()
        {
            var data = _tradingViewModel.Data;
            if (data == null) return;
            
            if (_tradingStatsBox == null) return;
            
            var sb = new StringBuilder();
            sb.AppendLine("═══════════════════════════════════════════════════");
            sb.AppendLine("交易数据统计");
            sb.AppendLine("═══════════════════════════════════════════════════");
            sb.AppendLine($"购买消耗总数: {data.TotalBuyConsumeQuantity}");
            sb.AppendLine($"购买消耗总值: {data.TotalBuyConsumeValue}");
            sb.AppendLine($"接收获得总数: {data.TotalReceiveQuantity}");
            sb.AppendLine($"接收获得总值: {data.TotalReceiveValue}");
            sb.AppendLine($"交易净利润: {data.NetTradingProfit}");
            sb.AppendLine($"交易记录数: {data.TradingRecords?.Count ?? 0}");
            sb.AppendLine($"交易物品数: {data.TradingItems?.Count ?? 0}");
            
            _tradingStatsBox.Text = sb.ToString();
            
            // 右侧显示详细信息
            if (_tradingDetailBox != null)
            {
                _tradingDetailBox.Text = FormatTradingDetails(data);
            }
        }

        private void UpdatePriceUI()
        {
            var data = _priceViewModel.Data;
            if (data == null) return;
            
            if (_priceStatsBox == null) return;
            
            var sb = new StringBuilder();
            sb.AppendLine("═══════════════════════════════════════════════════");
            sb.AppendLine("物价数据统计");
            sb.AppendLine("═══════════════════════════════════════════════════");
            sb.AppendLine($"物品总数: {data.TotalItems}");
            sb.AppendLine($"平均价格: {data.AveragePrice}");
            sb.AppendLine($"最高价格: {data.MaxPrice}");
            sb.AppendLine($"最低价格: {data.MinPrice}");
            
            if (data.LastUpdateTime > 0)
            {
                var updateTime = DateTimeOffset.FromUnixTimeSeconds(data.LastUpdateTime);
                sb.AppendLine($"更新时间: {updateTime:yyyy-MM-dd HH:mm:ss}");
            }
            else
            {
                sb.AppendLine("更新时间: 未知");
            }
            
            sb.AppendLine($"数据来源: {data.DataSource ?? "未知"}");
            sb.AppendLine($"物价记录数: {data.Prices?.Count ?? 0}");
            sb.AppendLine($"类型统计: {string.Join(", ", data.TypeCounts.Select(kvp => $"{kvp.Key}:{kvp.Value}"))}");
            
            _priceStatsBox.Text = sb.ToString();
            
            // 右侧显示详细信息
            if (_priceDetailBox != null)
            {
                _priceDetailBox.Text = FormatPriceDetails(data);
            }
        }

        #endregion

        #region 详情格式化方法

        private string FormatRevenueDetails(RevenueDisplayData data)
        {
            if (data == null) return "暂无数据";
            
            var sb = new StringBuilder();
            
            // 基础信息
            sb.AppendLine("═══════════════════════════════════════════════════");
            sb.AppendLine("【基础信息】");
            sb.AppendLine("═══════════════════════════════════════════════════");
            sb.AppendLine($"有效时间: {data.ActiveTime:hh\\:mm\\:ss}");
            sb.AppendLine($"总时间: {data.TotalTime:hh\\:mm\\:ss}");
            sb.AppendLine($"总轮次: {data.TotalRounds}");
            sb.AppendLine($"总掉落价值: {data.TotalDrop}");
            sb.AppendLine($"总利润: {data.TotalProfit}");
            sb.AppendLine($"当前轮利润: {data.NetProfit}");
            sb.AppendLine($"总收入: {data.TotalIncome}");
            sb.AppendLine($"平均每轮利润: {data.AveragePerRound}");
            sb.AppendLine($"平均每小时利润: {data.AveragePerHour}");
            sb.AppendLine($"当前轮成本: {data.CurrentRoundCost}");
            sb.AppendLine();
            
            // 轮次详情
            if (data.Rounds?.Any() == true)
            {
                sb.AppendLine("═══════════════════════════════════════════════════");
                sb.AppendLine("【轮次详情】");
                sb.AppendLine("═══════════════════════════════════════════════════");
                foreach (var round in data.Rounds.Take(10)) // 只显示最近10轮
                {
                    sb.AppendLine($"\n[轮次 {round.RoundNumber}]");
                    sb.AppendLine($"  场景: {round.SceneName}");
                    sb.AppendLine($"  开始: {round.StartTime:yyyy-MM-dd HH:mm:ss}");
                    sb.AppendLine($"  结束: {round.EndTime:yyyy-MM-dd HH:mm:ss}");
                    sb.AppendLine($"  时长: {round.Duration:hh\\:mm\\:ss}");
                    sb.AppendLine($"  总价值: {round.TotalPrice}");
                    sb.AppendLine($"  物品数: {round.TotalItems}");
                    
                    if (round.DropItems?.Any() == true)
                    {
                        sb.AppendLine("  掉落物品:");
                        foreach (var item in round.DropItems)
                        {
                            sb.AppendLine($"    - {item.ItemName}: {item.Quantity} x {item.UnitPrice} = {item.TotalPrice}");
                        }
                    }
                }
                if (data.Rounds.Count > 10)
                {
                    sb.AppendLine($"\n... 还有 {data.Rounds.Count - 10} 轮未显示");
                }
                sb.AppendLine();
            }
            
            // 总掉落物品详情
            if (data.TotalDropItems?.Any() == true)
            {
                sb.AppendLine("═══════════════════════════════════════════════════");
                sb.AppendLine("【总掉落物品详情】");
                sb.AppendLine("═══════════════════════════════════════════════════");
                foreach (var item in data.TotalDropItems.Take(20)) // 只显示前20个
                {
                    sb.AppendLine($"{item.ItemName}");
                    sb.AppendLine($"  ID: {item.ItemBaseId}");
                    sb.AppendLine($"  数量: {item.TotalQuantity}");
                    sb.AppendLine($"  单价: {item.UnitPrice}");
                    sb.AppendLine($"  总价: {item.TotalPrice}");
                    sb.AppendLine($"  首次: {item.FirstPickupTime:yyyy-MM-dd HH:mm:ss}");
                    sb.AppendLine($"  最后: {item.LastPickupTime:yyyy-MM-dd HH:mm:ss}");
                    sb.AppendLine($"  拾取次数: {item.PickupCount}");
                    sb.AppendLine();
                }
                if (data.TotalDropItems.Count > 20)
                {
                    sb.AppendLine($"... 还有 {data.TotalDropItems.Count - 20} 个物品未显示");
                }
            }
            
            return sb.ToString();
        }

        private string FormatFarmingDetails(FarmingDisplayData data)
        {
            if (data == null) return "暂无数据";
            
            var sb = new StringBuilder();
            
            // 基础信息
            sb.AppendLine("═══════════════════════════════════════════════════");
            sb.AppendLine("【基础信息】");
            sb.AppendLine("═══════════════════════════════════════════════════");
            sb.AppendLine($"有效时间: {data.ActiveTime:hh\\:mm\\:ss}");
            sb.AppendLine($"总时间: {data.TotalTime:hh\\:mm\\:ss}");
            sb.AppendLine($"总轮次: {data.TotalRounds}");
            sb.AppendLine($"总成本: {data.TotalCost}");
            sb.AppendLine($"当前轮次: {data.CurrentRoundNumber}");
            sb.AppendLine($"当前轮成本: {data.CurrentRoundCost}");
            sb.AppendLine();
            
            // 当前轮物品详情
            if (data.CurrentRoundItems?.Any() == true)
            {
                sb.AppendLine("═══════════════════════════════════════════════════");
                sb.AppendLine("【当前轮物品详情】");
                sb.AppendLine("═══════════════════════════════════════════════════");
                foreach (var item in data.CurrentRoundItems)
                {
                    sb.AppendLine($"{item.ItemName}");
                    sb.AppendLine($"  基础ID: {item.ItemBaseId}");
                    sb.AppendLine($"  数量: {item.Quantity}");
                    sb.AppendLine($"  单价: {item.UnitPrice}");
                    sb.AppendLine($"  总价: {item.TotalPrice}");
                    sb.AppendLine();
                }
            }
            
            // 从FarmingViewModel获取所有轮次
            try
            {
                var allRounds = _farmingViewModel.GetAllFarmingRounds();
                if (allRounds?.Any() == true)
                {
                    sb.AppendLine("═══════════════════════════════════════════════════");
                    sb.AppendLine("【所有轮次详情】");
                    sb.AppendLine("═══════════════════════════════════════════════════");
                    foreach (var round in allRounds.Take(10)) // 只显示最近10轮
                    {
                        sb.AppendLine($"\n[轮次 {round.RoundNumber}]");
                        sb.AppendLine($"  场景: {round.SceneName}");
                        sb.AppendLine($"  开始: {round.StartTime:yyyy-MM-dd HH:mm:ss}");
                        sb.AppendLine($"  结束: {round.EndTime:yyyy-MM-dd HH:mm:ss}");
                        sb.AppendLine($"  时长: {round.Duration:hh\\:mm\\:ss}");
                        
                        if (round.ItemCosts?.Any() == true)
                        {
                            sb.AppendLine("  消耗物品:");
                            foreach (var item in round.ItemCosts)
                            {
                                sb.AppendLine($"    - {item.ItemName}: {item.Quantity} x {item.UnitPrice} = {item.TotalPrice}");
                            }
                        }
                    }
                    if (allRounds.Count > 10)
                    {
                        sb.AppendLine($"\n... 还有 {allRounds.Count - 10} 轮未显示");
                    }
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine($"获取轮次详情失败: {ex.Message}");
            }
            
            return sb.ToString();
        }

        private string FormatTradingDetails(TradingDisplayData data)
        {
            if (data == null) return "暂无数据";
            
            var sb = new StringBuilder();
            
            // 基础信息
            sb.AppendLine("═══════════════════════════════════════════════════");
            sb.AppendLine("【基础信息】");
            sb.AppendLine("═══════════════════════════════════════════════════");
            sb.AppendLine($"购买消耗总数: {data.TotalBuyConsumeQuantity}");
            sb.AppendLine($"购买消耗总值: {data.TotalBuyConsumeValue}");
            sb.AppendLine($"接收获得总数: {data.TotalReceiveQuantity}");
            sb.AppendLine($"接收获得总值: {data.TotalReceiveValue}");
            sb.AppendLine($"交易净利润: {data.NetTradingProfit}");
            sb.AppendLine();
            
            // 交易物品汇总
            if (data.TradingItems?.Any() == true)
            {
                sb.AppendLine("═══════════════════════════════════════════════════");
                sb.AppendLine("【交易物品汇总】");
                sb.AppendLine("═══════════════════════════════════════════════════");
                foreach (var item in data.TradingItems.Take(20))
                {
                    sb.AppendLine($"{item.ItemName}");
                    sb.AppendLine($"  接收数量: {item.ReceiveQuantity}");
                    sb.AppendLine($"  接收价值: {item.ReceiveValue}");
                    sb.AppendLine($"  消耗数量: {item.BuyConsumeQuantity}");
                    sb.AppendLine($"  消耗价值: {item.BuyConsumeValue}");
                    sb.AppendLine();
                }
                if (data.TradingItems.Count > 20)
                {
                    sb.AppendLine($"... 还有 {data.TradingItems.Count - 20} 个物品未显示");
                }
            }
            
            // 交易记录
            if (data.TradingRecords?.Any() == true)
            {
                sb.AppendLine("═══════════════════════════════════════════════════");
                sb.AppendLine("【交易记录详情】");
                sb.AppendLine("═══════════════════════════════════════════════════");
                foreach (var record in data.TradingRecords.Take(10)) // 只显示最近10条
                {
                    sb.AppendLine($"\n[交易ID: {record.SaleId}]");
                    sb.AppendLine($"创建时间: {record.CreateTime:yyyy-MM-dd HH:mm:ss}");
                    
                    if (record.BuyRecords?.Any() == true)
                    {
                        sb.AppendLine("购买消耗:");
                        foreach (var buy in record.BuyRecords)
                        {
                            sb.AppendLine($"  - {buy.ItemName}: {buy.Quantity}");
                        }
                    }
                    
                    if (record.ReceiveRecords?.Any() == true)
                    {
                        sb.AppendLine("接收获得:");
                        foreach (var receive in record.ReceiveRecords)
                        {
                            sb.AppendLine($"  + {receive.ItemName}: {receive.Quantity}");
                        }
                    }
                }
                if (data.TradingRecords.Count > 10)
                {
                    sb.AppendLine($"\n... 还有 {data.TradingRecords.Count - 10} 条记录未显示");
                }
            }
            
            return sb.ToString();
        }

        private string FormatPriceDetails(PriceDisplayData data)
        {
            if (data == null) return "暂无数据";
            
            var sb = new StringBuilder();
            
            // 基础信息
            sb.AppendLine("═══════════════════════════════════════════════════");
            sb.AppendLine("【基础信息】");
            sb.AppendLine("═══════════════════════════════════════════════════");
            sb.AppendLine($"物品总数: {data.TotalItems}");
            sb.AppendLine($"平均价格: {data.AveragePrice}");
            sb.AppendLine($"最高价格: {data.MaxPrice}");
            sb.AppendLine($"最低价格: {data.MinPrice}");
            if (data.LastUpdateTime > 0)
            {
                var updateTime = DateTimeOffset.FromUnixTimeSeconds(data.LastUpdateTime);
                sb.AppendLine($"更新时间: {updateTime:yyyy-MM-dd HH:mm:ss}");
            }
            else
            {
                sb.AppendLine("更新时间: 未知");
            }
            sb.AppendLine($"数据来源: {data.DataSource ?? "未知"}");
            sb.AppendLine();
            
            // 类型统计
            if (data.TypeCounts?.Any() == true)
            {
                sb.AppendLine("═══════════════════════════════════════════════════");
                sb.AppendLine("【类型统计】");
                sb.AppendLine("═══════════════════════════════════════════════════");
                foreach (var kvp in data.TypeCounts.OrderByDescending(x => x.Value))
                {
                    sb.AppendLine($"{kvp.Key}: {kvp.Value} 个物品");
                }
                sb.AppendLine();
            }
            
            // 物品详情
            if (data.Prices?.Any() == true)
            {
                sb.AppendLine("═══════════════════════════════════════════════════");
                sb.AppendLine("【物品价格详情】");
                sb.AppendLine("═══════════════════════════════════════════════════");
                foreach (var price in data.Prices.OrderByDescending(x => x.Price).Take(50)) // 显示价格最高的50个
                {
                    sb.AppendLine($"{price.Name}");
                    sb.AppendLine($"  类型: {price.Type}");
                    sb.AppendLine($"  价格: {price.Price}");
                    if (price.LastTime > 0)
                    {
                        var time = DateTimeOffset.FromUnixTimeSeconds(price.LastTime);
                        sb.AppendLine($"  更新时间: {time:yyyy-MM-dd HH:mm:ss}");
                    }
                    sb.AppendLine($"  来源: {price.From}");
                    sb.AppendLine();
                }
                if (data.Prices.Count > 50)
                {
                    sb.AppendLine($"... 还有 {data.Prices.Count - 50} 个物品未显示");
                }
            }
            
            return sb.ToString();
        }

        #endregion

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _refreshTimer?.Stop();
            _refreshTimer?.Dispose();
            base.OnFormClosed(e);
        }
    }
}
