using System;
using System.IO;
using System.Web;

namespace SonoraRecords.Models
{
    public static class ImageHelper
    {
        public static string Save(HttpPostedFileBase file, string oldPath)
        {
            if (file == null || file.ContentLength == 0)
                return oldPath;

            string ext = Path.GetExtension(file.FileName).ToLower();
            if (ext != ".jpg" && ext != ".jpeg" && ext != ".png")
                return oldPath;

            string name = Guid.NewGuid().ToString("N") + ext;
            file.SaveAs(HttpContext.Current.Server.MapPath("~/Content/images/uploads/" + name));
            return "~/Content/images/uploads/" + name;
        }
    }
}
