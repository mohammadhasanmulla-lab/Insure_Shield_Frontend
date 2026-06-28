using Microsoft.AspNetCore.Mvc;

namespace InsuranceClaimsSystem.Controllers
{
    public class ComplianceOfficerController : Controller
    {
        public IActionResult Dashboard() => View();
        public IActionResult PendingReviews() => View();
        public IActionResult SurveyReportReview() => View();
        public IActionResult FraudCheck() => View();
        public IActionResult RiskAnalysis() => View();
        public IActionResult ComplianceReport() => View();
        public IActionResult ApprovedReviews() => View();
        public IActionResult RejectedReviews() => View();
        public IActionResult Reports() => View();
        public IActionResult Notifications() => View();
        public IActionResult Profile() => View();
    }
}
