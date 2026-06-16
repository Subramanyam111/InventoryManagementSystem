using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagementSystem1.Controllers
{
    public class CustomerController : Controller
    {
        private bool IsAuthorized()
        {
            return HttpContext.Session.GetString("Role") == "Customer";
        }

        public IActionResult Index()
        {
            if (!IsAuthorized())
            {
                return RedirectToAction("Index", "Account");
            }
            return RedirectToAction("Dashboard");
        }

        public IActionResult Dashboard()
        {
            if (!IsAuthorized())
            {
                return RedirectToAction("Index", "Account");
            }
            return View("~/Views/Customers/Dashboard.cshtml");
        }

        public IActionResult PlaceOrder()
        {
            if (!IsAuthorized())
            {
                return RedirectToAction("Index", "Account");
            }
            return View("~/Views/Customers/PlaceOrder.cshtml");
        }
    }
}
