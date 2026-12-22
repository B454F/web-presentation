namespace SonoraRecords.ViewModels
{
    public class OrderStatsViewModel
    {
        public int TotalOrders { get; set; }
        public int Waiting { get; set; }
        public int Approved { get; set; }
        public int Rejected { get; set; }
        public int Cancelled { get; set; }
        public decimal Income { get; set; }
    }
}
