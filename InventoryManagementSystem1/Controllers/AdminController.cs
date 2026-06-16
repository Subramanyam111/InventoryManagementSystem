using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagementSystem1.Controllers
{
    public class AdminController : Controller
    {
        private bool IsAuthorized()
        {
            return HttpContext.Session.GetString("Role") == "Admin";
        }

        public IActionResult Dashboard()
        {
            if (!IsAuthorized())
            {
                return RedirectToAction("Index", "Account");
            }
            return View("~/Views/Admin/AdminDashboard.cshtml");
        }

        public IActionResult Products()
        {
            if (!IsAuthorized())
            {
                return RedirectToAction("Index", "Account");
            }
            return View("~/Views/Admin/AdminProducts.cshtml");
        }

        public IActionResult Categories()
        {
            if (!IsAuthorized())
            {
                return RedirectToAction("Index", "Account");
            }
            return View("~/Views/Admin/AdminCategories.cshtml");
        }

        public IActionResult Orders()
        {
            if (!IsAuthorized())
            {
                return RedirectToAction("Index", "Account");
            }
            return View("~/Views/Admin/AdminOrders.cshtml");
        }

        public IActionResult Customers()
        {
            if (!IsAuthorized())
            {
                return RedirectToAction("Index", "Account");
            }
            return View("~/Views/Admin/AdminCustomers.cshtml");
        }
    }
}
