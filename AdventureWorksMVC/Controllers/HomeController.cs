using AdventureWorks.Business;
using AdventureWorks.Models;
using Microsoft.AspNetCore.Mvc;

namespace AdventureWorks.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Default()
        {
            ViewBag.BodyClass = "homepage";
            var model = new SiteLayoutModel
            {
                ProductCategories = CategoryManager.GetMainCategories()
            };
            return View(model);
        }
    }
}
