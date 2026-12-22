using System.Linq;
using System.Web.Mvc;
using SonoraRecords.Filters;
using SonoraRecords.Models;
using SonoraRecords.ViewModels;

namespace SonoraRecords.Controllers
{
    [RoleCheck("AdminID")]
    public class OrdersController : Controller
    {
        SonoraEntities db = new SonoraEntities();

        public static readonly string[] Statuses = { "Beklemede", "Onaylandı", "Reddedildi", "İptal edildi" };

        public ActionResult Index(string filter)
        {
            var orders = db.TicketOrders.AsQueryable();
            if (!string.IsNullOrEmpty(filter))
                orders = orders.Where(o => o.Status == filter);

            var model = orders.OrderByDescending(o => o.OrderDate).Select(o => new OrderViewModel
            {
                OrderId = o.Id,
                CustomerName = o.Customer.FullName,
                EventTitle = o.Event.Title,
                EventDate = o.Event.StartsAt.Value,
                Quantity = o.Quantity,
                Total = o.Quantity * o.Event.TicketPrice,
                Note = o.Note,
                Status = o.Status,
                OrderDate = o.OrderDate
            }).ToList();

            ViewBag.Filter = filter;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateStatus(int orderId, string status)
        {
            var order = db.TicketOrders.Find(orderId);
            if (order == null) return HttpNotFound();

            if (Statuses.Contains(status))
            {
                order.Status = status;
                db.SaveChanges();
                TempData["Message"] = "Sipariş #" + orderId + " durumu: " + status;
            }
            return RedirectToAction("Index");
        }

        public ActionResult Dashboard()
        {
            var model = new OrderStatsViewModel
            {
                TotalOrders = db.TicketOrders.Count(),
                Waiting = db.TicketOrders.Count(o => o.Status == "Beklemede"),
                Approved = db.TicketOrders.Count(o => o.Status == "Onaylandı"),
                Rejected = db.TicketOrders.Count(o => o.Status == "Reddedildi"),
                Cancelled = db.TicketOrders.Count(o => o.Status == "İptal edildi"),
                Income = db.TicketOrders.Where(o => o.Status == "Onaylandı").Select(o => o.Quantity * o.Event.TicketPrice).DefaultIfEmpty(0).Sum()
            };

            ViewBag.ArtistCount = db.Artists.Count();
            ViewBag.AlbumCount = db.Albums.Count();
            ViewBag.SongCount = db.Songs.Count();
            ViewBag.EventCount = db.Events.Count();
            ViewBag.UpcomingAlbums = db.Albums.Include("Artist").Where(a => a.Status == "Hazırlanıyor").OrderBy(a => a.ReleaseDate).ToList();
            return View(model);
        }
    }
}
