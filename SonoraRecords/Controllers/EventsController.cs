using System.Linq;
using System.Web;
using System.Web.Mvc;
using SonoraRecords.Filters;
using SonoraRecords.Models;

namespace SonoraRecords.Controllers
{
    [RoleCheck("AdminID")]
    public class EventsController : Controller
    {
        SonoraEntities db = new SonoraEntities();

        private void LoadArtists()
        {
            ViewBag.Artists = new SelectList(db.Artists.OrderBy(a => a.Name).ToList(), "Id", "Name");
        }

        public ActionResult Index()
        {
            return View(db.Events.Include("Artist").OrderBy(e => e.StartsAt).ToList());
        }

        public ActionResult Create()
        {
            LoadArtists();
            return View("Form", new Event { Organizer = "Sonora Live", Capacity = 100, TicketPrice = 300 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Event ev, HttpPostedFileBase imageFile)
        {
            if (!ModelState.IsValid)
            {
                LoadArtists();
                return View("Form", ev);
            }

            ev.ImagePath = ImageHelper.Save(imageFile, "~/Content/images/event1.jpg");
            db.Events.Add(ev);
            db.SaveChanges();
            TempData["Message"] = "Etkinlik eklendi.";
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            var ev = db.Events.Find(id);
            if (ev == null) return HttpNotFound();
            LoadArtists();
            return View("Form", ev);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Event ev, HttpPostedFileBase imageFile)
        {
            if (!ModelState.IsValid)
            {
                LoadArtists();
                return View("Form", ev);
            }

            var current = db.Events.Find(ev.Id);
            if (current == null) return HttpNotFound();

            current.Title = ev.Title;
            current.ArtistId = ev.ArtistId;
            current.StartsAt = ev.StartsAt;
            current.Venue = ev.Venue;
            current.Organizer = ev.Organizer;
            current.Capacity = ev.Capacity;
            current.TicketPrice = ev.TicketPrice;
            current.ImagePath = ImageHelper.Save(imageFile, current.ImagePath);
            db.SaveChanges();
            TempData["Message"] = "Etkinlik güncellendi.";
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            var ev = db.Events.Find(id);
            if (ev == null) return HttpNotFound();
            ViewBag.Name = ev.Title;
            return View("DeleteRecord");
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var ev = db.Events.Find(id);
            if (ev == null) return HttpNotFound();

            db.TicketOrders.RemoveRange(db.TicketOrders.Where(o => o.EventId == id));
            db.Events.Remove(ev);
            db.SaveChanges();
            TempData["Message"] = "Etkinlik ve bağlı bilet siparişleri silindi.";
            return RedirectToAction("Index");
        }
    }
}
