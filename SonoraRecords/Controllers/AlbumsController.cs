using System.Linq;
using System.Web;
using System.Web.Mvc;
using SonoraRecords.Filters;
using SonoraRecords.Models;

namespace SonoraRecords.Controllers
{
    [RoleCheck("AdminID")]
    public class AlbumsController : Controller
    {
        SonoraEntities db = new SonoraEntities();

        private void LoadArtists()
        {
            ViewBag.Artists = new SelectList(db.Artists.OrderBy(a => a.Name).ToList(), "Id", "Name");
        }

        public ActionResult Index(string status)
        {
            var list = db.Albums.Include("Artist").AsQueryable();
            if (!string.IsNullOrEmpty(status))
                list = list.Where(a => a.Status == status);

            ViewBag.Status = status;
            return View(list.OrderByDescending(a => a.ReleaseDate).ToList());
        }

        public ActionResult Create()
        {
            LoadArtists();
            return View("Form", new Album { Publisher = "Sonora Records", Status = "Hazırlanıyor" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Album album, HttpPostedFileBase imageFile)
        {
            if (!ModelState.IsValid)
            {
                LoadArtists();
                return View("Form", album);
            }

            album.ImagePath = ImageHelper.Save(imageFile, "~/Content/images/kayit.jpg");
            db.Albums.Add(album);
            db.SaveChanges();
            TempData["Message"] = "Albüm eklendi.";
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            var album = db.Albums.Find(id);
            if (album == null) return HttpNotFound();
            LoadArtists();
            return View("Form", album);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Album album, HttpPostedFileBase imageFile)
        {
            if (!ModelState.IsValid)
            {
                LoadArtists();
                return View("Form", album);
            }

            var current = db.Albums.Find(album.Id);
            if (current == null) return HttpNotFound();

            current.Title = album.Title;
            current.ArtistId = album.ArtistId;
            current.ReleaseDate = album.ReleaseDate;
            current.Publisher = album.Publisher;
            current.Status = album.Status;
            current.ImagePath = ImageHelper.Save(imageFile, current.ImagePath);
            db.SaveChanges();
            TempData["Message"] = "Albüm güncellendi.";
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            var album = db.Albums.Find(id);
            if (album == null) return HttpNotFound();
            ViewBag.Name = album.Title;
            return View("DeleteRecord");
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var album = db.Albums.Find(id);
            if (album == null) return HttpNotFound();

            if (db.Songs.Any(s => s.AlbumId == id))
            {
                TempData["Error"] = "Bu albümde şarkılar var. Önce şarkıları silin.";
                return RedirectToAction("Index");
            }

            db.Albums.Remove(album);
            db.SaveChanges();
            TempData["Message"] = "Albüm silindi.";
            return RedirectToAction("Index");
        }
    }
}
