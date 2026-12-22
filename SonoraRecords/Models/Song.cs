using System.ComponentModel.DataAnnotations;

namespace SonoraRecords.Models
{
    public class Song
    {
        public int Id { get; set; }

        [Display(Name = "Şarkı adı")]
        [Required(ErrorMessage = "Şarkı adı zorunludur.")]
        [StringLength(120)]
        public string Title { get; set; }

        [Display(Name = "Albüm")]
        [Range(1, int.MaxValue, ErrorMessage = "Albüm seçimi zorunludur.")]
        public int AlbumId { get; set; }

        [Display(Name = "Süre (saniye)")]
        [Range(1, 3600, ErrorMessage = "Süre 1 ile 3600 saniye arasında olmalıdır.")]
        public int DurationSeconds { get; set; }

        [Display(Name = "Ana sayfada göster")]
        public bool IsHit { get; set; }

        public virtual Album Album { get; set; }

        public string Duration
        {
            get { return DurationSeconds / 60 + ":" + (DurationSeconds % 60).ToString("00"); }
        }
    }
}
