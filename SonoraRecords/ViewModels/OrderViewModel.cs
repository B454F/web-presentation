using System;

namespace SonoraRecords.ViewModels
{
    public class OrderViewModel
    {
        public int OrderId { get; set; }
        public string CustomerName { get; set; }
        public string EventTitle { get; set; }
        public DateTime EventDate { get; set; }
        public int Quantity { get; set; }
        public decimal Total { get; set; }
        public string Note { get; set; }
        public string Status { get; set; }
        public DateTime OrderDate { get; set; }
    }
}
