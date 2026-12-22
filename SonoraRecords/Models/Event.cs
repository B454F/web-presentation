using System;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel.DataAnnotations;

namespace SonoraRecords.Models
{
    public class Event
    {
        public int Id { get; set; }

        [Display(Name = "Etkinlik adı")]
        [Required(ErrorMessage = "Etkinlik adı zorunludur.")]
        [StringLength(120)]
        public string Title { get; set; }

        [Display(Name = "Sanatçı")]
        [Range(1, int.MaxValue, ErrorMessage = "Sanatçı seçimi zorunludur.")]
        public int ArtistId { get; set; }

        [Display(Name = "Tarih ve saat")]
        [Required(ErrorMessage = "Tarih ve saat zorunludur.")]
        public DateTime? StartsAt { get; set; }

        [Display(Name = "Mekân")]
        [Required(ErrorMessage = "Mekân bilgisi zorunludur.")]
        [StringLength(160)]
        public string Venue { get; set; }

        [Display(Name = "Düzenleyen")]
        [Required(ErrorMessage = "Düzenleyen bilgisi zorunludur.")]
        [StringLength(100)]
        public string Organizer { get; set; }

        [Display(Name = "Kapasite")]
        [Range(1, 50000, ErrorMessage = "Kapasite 1 ile 50000 arasında olmalıdır.")]
        public int Capacity { get; set; }

        [Display(Name = "Bilet fiyatı (TL)")]
        [Range(0, 10000, ErrorMessage = "Fiyat 0 ile 10000 TL arasında olmalıdır.")]
        public decimal TicketPrice { get; set; }

        public string ImagePath { get; set; }

        public virtual Artist Artist { get; set; }
        public virtual ICollection<TicketOrder> TicketOrders { get; set; }

        public int SoldTickets
        {
            get { return TicketOrders == null ? 0 : TicketOrders.Where(o => o.Status == "Beklemede" || o.Status == "Onaylandı").Sum(o => o.Quantity); }
        }
    }
}
