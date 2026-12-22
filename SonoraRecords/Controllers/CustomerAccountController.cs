using System;
using System.Linq;
using System.Web.Mvc;
using SonoraRecords.Models;

namespace SonoraRecords.Controllers
{
    public class CustomerAccountController : Controller
    {
        SonoraEntities db = new SonoraEntities();

        public ActionResult SignIn()
        {
            return View(new LoginModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SignIn(LoginModel model)
        {
            if (!ModelState.IsValid) return View(model);

            string hash = PasswordHelper.Hash(model.Password);
            var customer = db.Customers.Where(c => c.Email == model.Email && c.PasswordHash == hash).FirstOrDefault();
            if (customer == null)
            {
                ModelState.AddModelError("", "E-posta veya parola hatalı.");
                return View(model);
            }

            Session.Clear();
            Session["CustomerID"] = customer.Id;
            Session["CustomerName"] = customer.FullName;
            return RedirectToAction("Events", "Catalog");
        }

        public ActionResult SignUp()
        {
            return View(new SignUpModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SignUp(SignUpModel model)
        {
            if (db.Customers.Any(c => c.Email == model.Email))
                ModelState.AddModelError("Email", "Bu e-posta ile kayıtlı bir hesap var.");

            if (!ModelState.IsValid) return View(model);

            var customer = new Customer
            {
                FullName = model.FullName,
                Email = model.Email,
                PasswordHash = PasswordHelper.Hash(model.Password),
                CreatedAt = DateTime.Now
            };
            db.Customers.Add(customer);
            db.SaveChanges();

            TempData["Message"] = "Kaydınız oluşturuldu, giriş yapabilirsiniz.";
            return RedirectToAction("SignIn");
        }
    }
}
