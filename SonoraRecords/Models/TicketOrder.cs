using System;
using System.ComponentModel.DataAnnotations;

namespace SonoraRecords.Models
{
    public class TicketOrder
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int EventId { get; set; }

        [Range(1, 6, ErrorMessage = "En az 1, en fazla 6 bilet alabilirsiniz.")]
        public int Quantity { get; set; }

        [StringLength(200)]
        public string Note { get; set; }

        public string Status { get; set; }
        public DateTime OrderDate { get; set; }

        public virtual Customer Customer { get; set; }
        public virtual Event Event { get; set; }
    }
}
