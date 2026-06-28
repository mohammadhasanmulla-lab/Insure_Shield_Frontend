using Microsoft.AspNetCore.Mvc;

namespace InsuranceClaimsSystem.Controllers
{
    public class CustomerController : Controller
    {
        public IActionResult Dashboard() => View();
        public IActionResult Policies() => View();
        public IActionResult BuyCarInsurance() => View();
        public IActionResult BuyMotorcycleInsurance() => View();
        public IActionResult Claims() => View();
        public IActionResult RegisterClaim() => View();
        public IActionResult UploadDocuments() => View();
        public IActionResult TrackClaim() => View();
        public IActionResult ClaimDetails() => View();
        public IActionResult SurveyReport() => View();
        public IActionResult FraudReview() => View();
        public IActionResult Settlement() => View();
        public IActionResult PaymentHistory() => View();
        public IActionResult Notifications() => View();
        public IActionResult Profile() => View();
    }
}
