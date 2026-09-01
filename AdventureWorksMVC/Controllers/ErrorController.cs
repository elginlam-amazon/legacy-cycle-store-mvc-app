using Microsoft.AspNetCore.Mvc;

namespace AdventureWorks.Controllers
{
    public class ErrorController : Controller
    {
        public ActionResult Default()
        {
            ViewBag.ErrMsg = "An error occurred while processing your request.";
            return View();
        }

        public ActionResult GenericError()
        {
            ViewBag.ErrMsg = "An error occurred while processing your request.";
            return View();
        }
    }
}
