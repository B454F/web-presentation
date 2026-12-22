using System.Linq;
using System.Web;
using System.Web.Mvc;
using SonoraRecords.Filters;
using SonoraRecords.Models;

namespace SonoraRecords.Controllers
{
    [RoleCheck("AdminID")]
    public class ArtistsController : Controller
    {
        SonoraEntities db = new SonoraEntities();

        public ActionResult Index()
        {
            return View(db.Artists.OrderBy(a => a.Name).ToList());
        }

        public ActionResult Create()
        {
            return View("Form", new Artist());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Artist artist, HttpPostedFileBase imageFile)
        {
            if (!ModelState.IsValid) return View("Form", artist);

            artist.ImagePath = ImageHelper.Save(imageFile, "~/Content/images/kayit.jpg");
            db.Artists.Add(artist);
            db.SaveChanges();
            TempData["Message"] = "Sanatçı eklendi.";
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            var artist = db.Artists.Find(id);
            if (artist == null) return HttpNotFound();
            return View("Form", artist);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Artist artist, HttpPostedFileBase imageFile)
        {
            if (!ModelState.IsValid) return View("Form", artist);

            var current = db.Artists.Find(artist.Id);
            if (current == null) return HttpNotFound();

            current.Name = artist.Name;
            current.Genre = artist.Genre;
            current.Bio = artist.Bio;
            current.Featured = artist.Featured;
            current.ImagePath = ImageHelper.Save(imageFile, current.ImagePath);
            db.SaveChanges();
            TempData["Message"] = "Sanatçı güncellendi.";
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            var artist = db.Artists.Find(id);
            if (artist == null) return HttpNotFound();
            ViewBag.Name = artist.Name;
            return View("DeleteRecord");
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var artist = db.Artists.Find(id);
            if (artist == null) return HttpNotFound();

            if (db.Albums.Any(a => a.ArtistId == id) || db.Events.Any(e => e.ArtistId == id))
            {
                TempData["Error"] = "Bu sanatçıya bağlı albüm veya etkinlik var. Önce onları silin.";
                return RedirectToAction("Index");
            }

            db.Artists.Remove(artist);
            db.SaveChanges();
            TempData["Message"] = "Sanatçı silindi.";
            return RedirectToAction("Index");
        }
    }
}
