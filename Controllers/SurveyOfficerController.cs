using Microsoft.AspNetCore.Mvc;

namespace InsuranceClaimsSystem.Controllers
{
    public class SurveyOfficerController : Controller
    {
        public IActionResult Dashboard() => View();
        public IActionResult AssignedClaims() => View();
        public IActionResult ClaimDetails() => View();
        public IActionResult VehicleInspection() => View();
        public IActionResult DamageAssessment() => View();
        public IActionResult EstimateRepairCost() => View();
        public IActionResult UploadPhotos() => View();
        public IActionResult AssessmentReport() => View();
        public IActionResult SubmitAssessment() => View();
        public IActionResult Reports() => View();
        public IActionResult Notifications() => View();
        public IActionResult Profile() => View();
    }
}
