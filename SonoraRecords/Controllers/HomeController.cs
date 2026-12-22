using System;
using System.Linq;
using System.Web.Mvc;
using SonoraRecords.Models;

namespace SonoraRecords.Controllers
{
    public class HomeController : Controller
    {
        SonoraEntities db = new SonoraEntities();

        public ActionResult Index()
        {
            var published = db.Albums.Where(a => a.Status == "Yayınlandı").OrderByDescending(a => a.ReleaseDate).ToList();

            var model = new HomeModel
            {
                LatestAlbum = published.FirstOrDefault(),
                Artists = db.Artists.Where(a => a.Featured).Take(4).ToList(),
                Albums = published.Take(4).ToList(),
                Songs = db.Songs.Where(s => s.IsHit).Take(5).ToList(),
                Events = db.Events.Where(e => e.StartsAt >= DateTime.Now).OrderBy(e => e.StartsAt).Take(3).ToList()
            };
            return View(model);
        }
    }
}
