namespace GameLogMonitor
{
    /// <summary>
    /// 掉落物品实现
    /// </summary>
    public class DropItem : IDropItem
    {
        public string ItemName { get; set; } = string.Empty;
        public string ItemBaseId { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public double UnitPrice { get; set; }
        public double TotalPrice { get; set; }
    }
}

