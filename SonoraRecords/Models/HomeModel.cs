using System.Collections.Generic;

namespace SonoraRecords.Models
{
    public class HomeModel
    {
        public Album LatestAlbum { get; set; }
        public List<Artist> Artists { get; set; }
        public List<Album> Albums { get; set; }
        public List<Song> Songs { get; set; }
        public List<Event> Events { get; set; }
    }
}
