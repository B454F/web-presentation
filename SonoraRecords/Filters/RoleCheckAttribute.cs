using System.Web.Mvc;

namespace SonoraRecords.Filters
{
    public class RoleCheckAttribute : ActionFilterAttribute
    {
        private readonly string key;

        public RoleCheckAttribute(string key)
        {
            this.key = key;
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (filterContext.HttpContext.Session[key] == null)
            {
                filterContext.Controller.TempData["Error"] = "Bu sayfa için önce giriş yapmalısınız.";
                filterContext.Result = new RedirectResult(key == "AdminID" ? "~/Account/Login" : "~/CustomerAccount/SignIn");
            }
        }
    }
}
