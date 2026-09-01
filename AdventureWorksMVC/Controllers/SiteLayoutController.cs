using AdventureWorks.Business;
using AdventureWorks.Models;
using Microsoft.AspNetCore.Mvc;

namespace AdventureWorks.Controllers
{
    public class SiteLayoutController : Controller
    {
        public ActionResult HeaderLayout()
        {
            SiteLayoutModel header = new SiteLayoutModel();
            return View(header);
        }

        public ActionResult FooterLayout()
        {
            SiteLayoutModel footer = new SiteLayoutModel();
            footer.ProductCategories = CategoryManager.GetMainCategories();
            return View(footer);
        }

        public ActionResult ContentLayout()
        {
            SiteLayoutModel content = new SiteLayoutModel();
            content.ProductCategories = CategoryManager.GetMainCategories();
            return View(content);
        }
    }
}
