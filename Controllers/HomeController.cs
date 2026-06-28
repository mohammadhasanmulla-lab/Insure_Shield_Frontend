using Microsoft.AspNetCore.Mvc;

namespace InsuranceClaimsSystem.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();
        public IActionResult LoginSelection() => View();
        public IActionResult CustomerLogin() => View();
        public IActionResult StaffLogin() => View();
        public IActionResult Register() => View();
    }
}
