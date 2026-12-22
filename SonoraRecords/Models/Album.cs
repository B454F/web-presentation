using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SonoraRecords.Models
{
    public class Album
    {
        public int Id { get; set; }

        [Display(Name = "Albüm adı")]
        [Required(ErrorMessage = "Albüm adı zorunludur.")]
        [StringLength(120)]
        public string Title { get; set; }

        [Display(Name = "Sanatçı")]
        [Range(1, int.MaxValue, ErrorMessage = "Sanatçı seçimi zorunludur.")]
        public int ArtistId { get; set; }

        [Display(Name = "Yayın tarihi")]
        [Required(ErrorMessage = "Yayın tarihi zorunludur.")]
        [DataType(DataType.Date)]
        public DateTime? ReleaseDate { get; set; }

        [Display(Name = "Yayıncı")]
        [Required(ErrorMessage = "Yayıncı bilgisi zorunludur.")]
        [StringLength(100)]
        public string Publisher { get; set; }

        [Display(Name = "Yayın durumu")]
        [Required(ErrorMessage = "Yayın durumu seçiniz.")]
        public string Status { get; set; }

        public string ImagePath { get; set; }

        public virtual Artist Artist { get; set; }
        public virtual ICollection<Song> Songs { get; set; }
    }
}
