using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SonoraRecords.Models
{
    public class Artist
    {
        public int Id { get; set; }

        [Display(Name = "Sanatçı adı")]
        [Required(ErrorMessage = "Sanatçı adı zorunludur.")]
        [StringLength(90)]
        public string Name { get; set; }

        [Display(Name = "Müzik türü")]
        [Required(ErrorMessage = "Müzik türü zorunludur.")]
        [StringLength(60)]
        public string Genre { get; set; }

        [Display(Name = "Biyografi")]
        [Required(ErrorMessage = "Biyografi zorunludur.")]
        [StringLength(1200)]
        public string Bio { get; set; }

        [Display(Name = "Öne çıkan sanatçı")]
        public bool Featured { get; set; }

        public string ImagePath { get; set; }

        public virtual ICollection<Album> Albums { get; set; }
        public virtual ICollection<Event> Events { get; set; }
    }
}
