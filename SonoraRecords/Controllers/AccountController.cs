using System.Linq;
using System.Web.Mvc;
using SonoraRecords.Models;

namespace SonoraRecords.Controllers
{
    public class AccountController : Controller
    {
        SonoraEntities db = new SonoraEntities();

        public ActionResult Login()
        {
            return View(new AdminLoginModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(AdminLoginModel model)
        {
            if (!ModelState.IsValid) return View(model);

            string hash = PasswordHelper.Hash(model.Password);
            var admin = db.Admins.Where(a => a.Username == model.Username && a.PasswordHash == hash).FirstOrDefault();
            if (admin == null)
            {
                ModelState.AddModelError("", "Kullanıcı adı veya parola hatalı.");
                return View(model);
            }

            Session.Clear();
            Session["AdminID"] = admin.Id;
            Session["AdminName"] = admin.Username;
            return RedirectToAction("Dashboard", "Orders");
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}
