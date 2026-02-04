using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using webtest.Models;

namespace webtest.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View("Login");
        }

        public IActionResult GoToDashboard()
        {
            // By default, this looks for a file named "GoToDashboard.cshtml"
            // So we tell it explicitly to return the "Dashboard" view
            return View("Dashboard");
        }

        public IActionResult Logout()
        {
            // By default, this looks for a file named "GoToDashboard.cshtml"
            // So we tell it explicitly to return the "Dashboard" view
            return View("Login");
        }

        public IActionResult GoToUsers()
        {
            return View("User");
        }   

        public IActionResult GoToSuppliers()
        {
            return View("Supplier");
        }

        public IActionResult GoToFinance()
        {
            return View("Finance");
        }

        public IActionResult GoToQLab()
        {
            return View("QualityLab");
        }

        public IActionResult GoToProduct()
        {
            return View("Product");
        }

        public IActionResult GoToAuditLog()
        {
            return View("AuditLog");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
