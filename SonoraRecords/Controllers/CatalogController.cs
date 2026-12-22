using System;
using System.Linq;
using System.Web.Mvc;
using SonoraRecords.Models;

namespace SonoraRecords.Controllers
{
    public class CatalogController : Controller
    {
        SonoraEntities db = new SonoraEntities();

        public ActionResult Index(string q, string genre)
        {
            var list = db.Artists.AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
                list = list.Where(a => a.Name.Contains(q.Trim()));
            if (!string.IsNullOrEmpty(genre))
                list = list.Where(a => a.Genre == genre);

            ViewBag.Q = q;
            ViewBag.Genres = new SelectList(db.Artists.Select(a => a.Genre).Distinct().OrderBy(g => g).ToList(), genre);
            return View(list.OrderBy(a => a.Name).ToList());
        }

        public ActionResult Artist(int id)
        {
            var artist = db.Artists.Find(id);
            if (artist == null) return HttpNotFound();

            ViewBag.Albums = db.Albums.Where(a => a.ArtistId == id).OrderByDescending(a => a.ReleaseDate).ToList();
            ViewBag.Events = db.Events.Where(e => e.ArtistId == id).OrderBy(e => e.StartsAt).ToList();
            return View(artist);
        }

        public ActionResult Songs()
        {
            return View(db.Songs.OrderByDescending(s => s.IsHit).ThenBy(s => s.Title).ToList());
        }

        public ActionResult Albums()
        {
            return View(db.Albums.OrderByDescending(a => a.ReleaseDate).ToList());
        }

        public ActionResult Events(string q, string sort)
        {
            var upcoming = db.Events.Include("Artist").Where(e => e.StartsAt >= DateTime.Now);
            if (!string.IsNullOrWhiteSpace(q))
                upcoming = upcoming.Where(e => e.Title.Contains(q) || e.Venue.Contains(q) || e.Artist.Name.Contains(q));

            if (sort == "price")
                upcoming = upcoming.OrderBy(e => e.TicketPrice);
            else if (sort == "price_desc")
                upcoming = upcoming.OrderByDescending(e => e.TicketPrice);
            else
                upcoming = upcoming.OrderBy(e => e.StartsAt);

            ViewBag.Q = q;
            ViewBag.Sort = sort;
            ViewBag.Past = db.Events.Where(e => e.StartsAt < DateTime.Now).OrderByDescending(e => e.StartsAt).ToList();
            return View(upcoming.ToList());
        }
    }
}
