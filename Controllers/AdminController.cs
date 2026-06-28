using Microsoft.AspNetCore.Mvc;

namespace InsuranceClaimsSystem.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Dashboard() => View();
        public IActionResult Users() => View();
        public IActionResult Customers() => View();
        public IActionResult Staff() => View();
        public IActionResult Policies() => View();
        public IActionResult Claims() => View();
        public IActionResult Reports() => View();
        public IActionResult Settings() => View();
        public IActionResult Profile() => View();
        public IActionResult Notifications() => View();
    }
}
