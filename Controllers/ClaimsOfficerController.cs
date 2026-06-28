using Microsoft.AspNetCore.Mvc;

namespace InsuranceClaimsSystem.Controllers
{
    public class ClaimsOfficerController : Controller
    {
        public IActionResult Dashboard() => View();
        public IActionResult NewClaims() => View();
        public IActionResult RegisteredClaims() => View();
        public IActionResult UnderReview() => View();
        public IActionResult AssignSurveyOfficer() => View();
        public IActionResult SurveyReports() => View();
        public IActionResult ComplianceReports() => View();
        public IActionResult FinalReview() => View();
        public IActionResult ApprovedClaims() => View();
        public IActionResult RejectedClaims() => View();
        public IActionResult VerifyDocuments() => View();
        public IActionResult Reports() => View();
        public IActionResult Notifications() => View();
        public IActionResult Profile() => View();
    }
}
