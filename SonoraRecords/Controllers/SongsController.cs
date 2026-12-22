using System.Linq;
using System.Web.Mvc;
using SonoraRecords.Filters;
using SonoraRecords.Models;

namespace SonoraRecords.Controllers
{
    [RoleCheck("AdminID")]
    public class SongsController : Controller
    {
        SonoraEntities db = new SonoraEntities();

        private void LoadAlbums()
        {
            ViewBag.Albums = new SelectList(db.Albums.OrderBy(a => a.Title).ToList(), "Id", "Title");
        }

        public ActionResult Index(int? albumId)
        {
            var list = db.Songs.Include("Album").AsQueryable();
            if (albumId.HasValue)
                list = list.Where(s => s.AlbumId == albumId);

            LoadAlbums();
            return View(list.OrderBy(s => s.AlbumId).ThenBy(s => s.Title).ToList());
        }

        public ActionResult Create()
        {
            LoadAlbums();
            return View("Form", new Song());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Song song)
        {
            if (!ModelState.IsValid)
            {
                LoadAlbums();
                return View("Form", song);
            }

            db.Songs.Add(song);
            db.SaveChanges();
            TempData["Message"] = "Şarkı eklendi.";
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            var song = db.Songs.Find(id);
            if (song == null) return HttpNotFound();
            LoadAlbums();
            return View("Form", song);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Song song)
        {
            if (!ModelState.IsValid)
            {
                LoadAlbums();
                return View("Form", song);
            }

            var current = db.Songs.Find(song.Id);
            if (current == null) return HttpNotFound();

            current.Title = song.Title;
            current.AlbumId = song.AlbumId;
            current.DurationSeconds = song.DurationSeconds;
            current.IsHit = song.IsHit;
            db.SaveChanges();
            TempData["Message"] = "Şarkı güncellendi.";
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            var song = db.Songs.Find(id);
            if (song == null) return HttpNotFound();
            ViewBag.Name = song.Title;
            return View("DeleteRecord");
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var song = db.Songs.Find(id);
            if (song == null) return HttpNotFound();

            db.Songs.Remove(song);
            db.SaveChanges();
            TempData["Message"] = "Şarkı silindi.";
            return RedirectToAction("Index");
        }
    }
}
