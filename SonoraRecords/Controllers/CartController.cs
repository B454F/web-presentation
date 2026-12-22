using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using SonoraRecords.Filters;
using SonoraRecords.Models;

namespace SonoraRecords.Controllers
{
    [RoleCheck("CustomerID")]
    public class CartController : Controller
    {
        SonoraEntities db = new SonoraEntities();

        private List<int> Cart
        {
            get
            {
                if (Session["Cart"] == null) Session["Cart"] = new List<int>();
                return (List<int>)Session["Cart"];
            }
        }

        private int CustomerId
        {
            get { return (int)Session["CustomerID"]; }
        }

        public ActionResult Index()
        {
            var ids = Cart.Distinct().ToList();
            var events = db.Events.Include("Artist").Where(e => ids.Contains(e.Id)).ToList();
            var quantities = Cart.GroupBy(x => x).ToDictionary(g => g.Key, g => g.Count());

            ViewBag.Quantities = quantities;
            ViewBag.Total = events.Sum(e => e.TicketPrice * quantities[e.Id]);
            return View(events);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Add(int eventId)
        {
            var ev = db.Events.Find(eventId);
            if (ev == null || ev.StartsAt < DateTime.Now) return HttpNotFound();

            if (Cart.Count(x => x == eventId) >= 6)
                TempData["Error"] = "Bir etkinlik için en fazla 6 bilet alabilirsiniz.";
            else if (Cart.Count(x => x == eventId) >= ev.Capacity - ev.SoldTickets)
                TempData["Error"] = "Bu etkinlik için yeterli bilet kalmadı.";
            else
            {
                Cart.Add(eventId);
                TempData["Message"] = ev.Title + " için 1 bilet sepete eklendi.";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Remove(int eventId)
        {
            Cart.RemoveAll(x => x == eventId);
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Checkout(string note)
        {
            if (Cart.Count == 0) return RedirectToAction("Index");

            foreach (var group in Cart.GroupBy(x => x))
            {
                var ev = db.Events.Find(group.Key);
                if (ev.Capacity - ev.SoldTickets < group.Count())
                {
                    TempData["Error"] = ev.Title + " için yeterli bilet kalmadı.";
                    return RedirectToAction("Index");
                }

                db.TicketOrders.Add(new TicketOrder
                {
                    CustomerId = CustomerId,
                    EventId = group.Key,
                    Quantity = group.Count(),
                    Note = note,
                    Status = "Beklemede",
                    OrderDate = DateTime.Now
                });
            }

            db.SaveChanges();
            Session.Remove("Cart");
            return RedirectToAction("Success");
        }

        public ActionResult Success()
        {
            return View();
        }

        public ActionResult MyOrders()
        {
            int id = CustomerId;
            return View(db.TicketOrders.Include("Event").Where(o => o.CustomerId == id).OrderByDescending(o => o.OrderDate).ToList());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Cancel(int id)
        {
            int customerId = CustomerId;
            var order = db.TicketOrders.FirstOrDefault(o => o.Id == id && o.CustomerId == customerId);
            if (order == null) return HttpNotFound();

            if (order.Status != "Beklemede")
                TempData["Error"] = "Sadece beklemedeki siparişler iptal edilebilir.";
            else
            {
                order.Status = "İptal edildi";
                db.SaveChanges();
                TempData["Message"] = "Sipariş iptal edildi.";
            }
            return RedirectToAction("MyOrders");
        }
    }
}
