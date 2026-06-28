namespace InsuranceClaimsSystem.Models
{
    public class Policy
    {
        public string PolicyNumber { get; set; } = "";
        public string CustomerName { get; set; } = "";
        public string VehicleType { get; set; } = "";
        public string VehicleModel { get; set; } = "";
        public string LicensePlate { get; set; } = "";
        public string PlanName { get; set; } = "";
        public decimal Premium { get; set; }
        public string StartDate { get; set; } = "";
        public string EndDate { get; set; } = "";
        public string Status { get; set; } = "";
        public decimal CoverageAmount { get; set; }
    }

    public class Claim
    {
        public string ClaimId { get; set; } = "";
        public string PolicyNumber { get; set; } = "";
        public string CustomerName { get; set; } = "";
        public string VehicleModel { get; set; } = "";
        public string IncidentDate { get; set; } = "";
        public string IncidentType { get; set; } = "";
        public string Description { get; set; } = "";
        public string Status { get; set; } = "";
        public string StatusBadge { get; set; } = "";
        public decimal ClaimAmount { get; set; }
        public decimal SettledAmount { get; set; }
        public string SubmittedDate { get; set; } = "";
        public string AssignedOfficer { get; set; } = "";
        public string SurveyOfficer { get; set; } = "";
        public int FraudScore { get; set; }
        public string RiskLevel { get; set; } = "";
    }

    public class Customer
    {
        public string CustomerId { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public string NIC { get; set; } = "";
        public string Address { get; set; } = "";
        public string JoinDate { get; set; } = "";
        public int TotalPolicies { get; set; }
        public int TotalClaims { get; set; }
        public string Status { get; set; } = "";
    }

    public class StaffMember
    {
        public string StaffId { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Role { get; set; } = "";
        public string Department { get; set; } = "";
        public string Phone { get; set; } = "";
        public string JoinDate { get; set; } = "";
        public string Status { get; set; } = "";
    }

    public class Settlement
    {
        public string TransactionId { get; set; } = "";
        public string ClaimId { get; set; } = "";
        public string CustomerName { get; set; } = "";
        public string PolicyNumber { get; set; } = "";
        public decimal ClaimAmount { get; set; }
        public decimal ApprovedAmount { get; set; }
        public decimal Deductible { get; set; }
        public decimal NetPayable { get; set; }
        public string PaymentMethod { get; set; } = "";
        public string BankName { get; set; } = "";
        public string AccountNumber { get; set; } = "";
        public string SettlementDate { get; set; } = "";
        public string Status { get; set; } = "";
    }

    public class SurveyReport
    {
        public string ReportId { get; set; } = "";
        public string ClaimId { get; set; } = "";
        public string SurveyOfficer { get; set; } = "";
        public string InspectionDate { get; set; } = "";
        public string VehicleCondition { get; set; } = "";
        public string DamageLevel { get; set; } = "";
        public string DamageDescription { get; set; } = "";
        public decimal EstimatedRepairCost { get; set; }
        public decimal MarketValue { get; set; }
        public string Recommendation { get; set; } = "";
        public string Status { get; set; } = "";
    }

    public class Notification
    {
        public string Id { get; set; } = "";
        public string Title { get; set; } = "";
        public string Message { get; set; } = "";
        public string Date { get; set; } = "";
        public string Type { get; set; } = "";
        public bool IsRead { get; set; }
        public string Icon { get; set; } = "";
    }

    public static class SampleData
    {
        public static List<Policy> Policies => new()
        {
            new Policy { PolicyNumber="POL-2024-001", CustomerName="Arjun Sharma", VehicleType="Car", VehicleModel="Toyota Corolla 2022", LicensePlate="MH-12-AB-1234", PlanName="Comprehensive Car", Premium=18500, StartDate="01 Jan 2024", EndDate="31 Dec 2024", Status="Active", CoverageAmount=2500000 },
            new Policy { PolicyNumber="POL-2024-002", CustomerName="Arjun Sharma", VehicleType="Motorcycle", VehicleModel="Honda CB150 2023", LicensePlate="MH-12-MBK-5678", PlanName="Comprehensive Motorcycle", Premium=7200, StartDate="15 Feb 2024", EndDate="14 Feb 2025", Status="Active", CoverageAmount=800000 },
            new Policy { PolicyNumber="POL-2023-047", CustomerName="Priya Patel", VehicleType="Car", VehicleModel="Suzuki Swift 2021", LicensePlate="MH-01-XYZ-9012", PlanName="Comprehensive Car", Premium=16000, StartDate="01 Mar 2023", EndDate="28 Feb 2024", Status="Expired", CoverageAmount=2200000 },
            new Policy { PolicyNumber="POL-2024-015", CustomerName="Rahul Verma", VehicleType="Car", VehicleModel="Honda Civic 2023", LicensePlate="DL-01-LMN-3456", PlanName="Comprehensive Car", Premium=22000, StartDate="10 Apr 2024", EndDate="09 Apr 2025", Status="Active", CoverageAmount=3000000 },
        };

        public static List<Claim> Claims => new()
        {
            new Claim { ClaimId="CLM-2024-0089", PolicyNumber="POL-2024-001", CustomerName="Arjun Sharma", VehicleModel="Toyota Corolla 2022", IncidentDate="15 Jun 2024", IncidentType="Collision", Description="Rear-end collision at Marine Drive. Significant damage to rear bumper and trunk.", Status="Settled", StatusBadge="success", ClaimAmount=185000, SettledAmount=162000, SubmittedDate="17 Jun 2024", AssignedOfficer="Rajesh Kumar", SurveyOfficer="Suresh Reddy", FraudScore=18, RiskLevel="Low" },
            new Claim { ClaimId="CLM-2024-0112", PolicyNumber="POL-2024-002", CustomerName="Arjun Sharma", VehicleModel="Honda CB150 2023", IncidentDate="22 Jul 2024", IncidentType="Theft", Description="Motorcycle stolen from parking area near Andheri East Metro Station.", Status="Under Review", StatusBadge="warning", ClaimAmount=420000, SettledAmount=0, SubmittedDate="24 Jul 2024", AssignedOfficer="Rajesh Kumar", SurveyOfficer="Kavya Singh", FraudScore=52, RiskLevel="Medium" },
            new Claim { ClaimId="CLM-2024-0056", PolicyNumber="POL-2024-015", CustomerName="Rahul Verma", VehicleModel="Honda Civic 2023", IncidentDate="03 May 2024", IncidentType="Accident", Description="Side impact collision at Connaught Place intersection. Driver door and side panel damaged.", Status="Approved", StatusBadge="primary", ClaimAmount=320000, SettledAmount=298000, SubmittedDate="05 May 2024", AssignedOfficer="Deepa Mehta", SurveyOfficer="Suresh Reddy", FraudScore=22, RiskLevel="Low" },
            new Claim { ClaimId="CLM-2024-0134", PolicyNumber="POL-2023-047", CustomerName="Priya Patel", VehicleModel="Suzuki Swift 2021", IncidentDate="10 Aug 2024", IncidentType="Flood Damage", Description="Vehicle submerged during heavy rainfall in Dharavi area. Engine and interior damage.", Status="Compliance Review", StatusBadge="info", ClaimAmount=550000, SettledAmount=0, SubmittedDate="12 Aug 2024", AssignedOfficer="Rajesh Kumar", SurveyOfficer="Kavya Singh", FraudScore=89, RiskLevel="High" },
            new Claim { ClaimId="CLM-2024-0078", PolicyNumber="POL-2024-015", CustomerName="Rahul Verma", VehicleModel="Honda Civic 2023", IncidentDate="28 Apr 2024", IncidentType="Windshield Damage", Description="Crack in windshield due to stone hit on Mumbai-Pune Expressway.", Status="Rejected", StatusBadge="danger", ClaimAmount=45000, SettledAmount=0, SubmittedDate="29 Apr 2024", AssignedOfficer="Deepa Mehta", SurveyOfficer="Suresh Reddy", FraudScore=65, RiskLevel="High" },
        };

        public static List<Customer> Customers => new()
        {
            new Customer { CustomerId="CUST-001", FullName="Arjun Sharma", Email="arjun.sharma@email.com", Phone="+91-98201-23456", NIC="MHSH001234A", Address="Flat 45, Bandra West, Mumbai", JoinDate="15 Jan 2023", TotalPolicies=2, TotalClaims=2, Status="Active" },
            new Customer { CustomerId="CUST-002", FullName="Priya Patel", Email="priya.patel@email.com", Phone="+91-98765-43210", NIC="MHPT987654B", Address="Flat 12, Andheri East, Mumbai", JoinDate="03 Mar 2023", TotalPolicies=1, TotalClaims=1, Status="Active" },
            new Customer { CustomerId="CUST-003", FullName="Rahul Verma", Email="rahul.verma@email.com", Phone="+91-98333-55667", NIC="DLVR555667C", Address="Plot 88, Dwarka Phase 4, New Delhi", JoinDate="10 Apr 2024", TotalPolicies=1, TotalClaims=2, Status="Active" },
            new Customer { CustomerId="CUST-004", FullName="Sneha Iyer", Email="sneha.iyer@email.com", Phone="+91-94522-23344", NIC="TNIY222334D", Address="House 22, T. Nagar, Chennai", JoinDate="20 Jun 2023", TotalPolicies=2, TotalClaims=0, Status="Active" },
            new Customer { CustomerId="CUST-005", FullName="Vikram Nair", Email="vikram.nair@email.com", Phone="+91-94188-89900", NIC="KANA888990E", Address="House 7, Koramangala, Bangalore", JoinDate="05 Feb 2024", TotalPolicies=1, TotalClaims=1, Status="Suspended" },
        };

        public static List<StaffMember> Staff => new()
        {
            new StaffMember { StaffId="STF-001", FullName="Rajesh Kumar", Email="rajesh.kumar@shieldinsure.com", Role="Claims Officer", Department="Claims", Phone="+91-98001-11223", JoinDate="01 Jan 2020", Status="Active" },
            new StaffMember { StaffId="STF-002", FullName="Deepa Mehta", Email="deepa.mehta@shieldinsure.com", Role="Claims Officer", Department="Claims", Phone="+91-98144-45566", JoinDate="15 Mar 2021", Status="Active" },
            new StaffMember { StaffId="STF-003", FullName="Suresh Reddy", Email="suresh.reddy@shieldinsure.com", Role="Survey Officer", Department="Survey", Phone="+91-98333-77889", JoinDate="10 Jun 2019", Status="Active" },
            new StaffMember { StaffId="STF-004", FullName="Kavya Singh", Email="kavya.singh@shieldinsure.com", Role="Survey Officer", Department="Survey", Phone="+91-94500-00112", JoinDate="22 Sep 2022", Status="Active" },
            new StaffMember { StaffId="STF-005", FullName="Anil Desai", Email="anil.desai@shieldinsure.com", Role="Compliance Officer", Department="Compliance", Phone="+91-98133-34455", JoinDate="05 Dec 2018", Status="Active" },
            new StaffMember { StaffId="STF-006", FullName="Anita Kapoor", Email="anita.kapoor@shieldinsure.com", Role="Admin", Department="Administration", Phone="+91-98066-67788", JoinDate="01 Jan 2018", Status="Active" },
        };

        public static List<Settlement> Settlements => new()
        {
            new Settlement { TransactionId="TXN-20240617-4521", ClaimId="CLM-2024-0089", CustomerName="Arjun Sharma", PolicyNumber="POL-2024-001", ClaimAmount=185000, ApprovedAmount=180000, Deductible=18000, NetPayable=162000, PaymentMethod="Bank Transfer", BankName="SBI Bank", AccountNumber="****3456", SettlementDate="20 Jun 2024", Status="Completed" },
            new Settlement { TransactionId="TXN-20240507-2198", ClaimId="CLM-2024-0056", CustomerName="Rahul Verma", PolicyNumber="POL-2024-015", ClaimAmount=320000, ApprovedAmount=315000, Deductible=17000, NetPayable=298000, PaymentMethod="Bank Transfer", BankName="HDFC Bank", AccountNumber="****7890", SettlementDate="10 May 2024", Status="Completed" },
        };

        public static List<SurveyReport> SurveyReports => new()
        {
            new SurveyReport { ReportId="SVY-2024-0089", ClaimId="CLM-2024-0089", SurveyOfficer="Suresh Reddy", InspectionDate="18 Jun 2024", VehicleCondition="Repairable", DamageLevel="Moderate", DamageDescription="Rear bumper completely damaged. Trunk lid dented. Tail lights broken. Boot latch misaligned.", EstimatedRepairCost=175000, MarketValue=3200000, Recommendation="Approve — Damage consistent with rear-end collision report.", Status="Submitted" },
            new SurveyReport { ReportId="SVY-2024-0112", ClaimId="CLM-2024-0112", SurveyOfficer="Kavya Singh", InspectionDate="25 Jul 2024", VehicleCondition="Not Found", DamageLevel="Total Loss", DamageDescription="Vehicle not found at reported location. FIR verified but recovery pending.", EstimatedRepairCost=420000, MarketValue=480000, Recommendation="Flag for compliance review — high fraud score.", Status="Submitted" },
            new SurveyReport { ReportId="SVY-2024-0056", ClaimId="CLM-2024-0056", SurveyOfficer="Suresh Reddy", InspectionDate="06 May 2024", VehicleCondition="Repairable", DamageLevel="Moderate", DamageDescription="Driver-side door and quarter panel dented. Side mirror broken. Minor frame damage.", EstimatedRepairCost=310000, MarketValue=3800000, Recommendation="Approve — Damage aligns with reported incident.", Status="Submitted" },
        };

        public static List<Notification> CustomerNotifications => new()
        {
            new Notification { Id="N001", Title="Claim Settled Successfully", Message="Your claim CLM-2024-0089 has been settled. Amount Rs. 162,000 transferred to your account.", Date="20 Jun 2024", Type="success", IsRead=false, Icon="fa-check-circle" },
            new Notification { Id="N002", Title="Survey Report Ready", Message="Vehicle inspection report for claim CLM-2024-0112 has been submitted by the Survey Officer.", Date="25 Jul 2024", Type="info", IsRead=false, Icon="fa-file-alt" },
            new Notification { Id="N003", Title="Document Verification Complete", Message="All documents for claim CLM-2024-0112 have been verified successfully.", Date="24 Jul 2024", Type="info", IsRead=true, Icon="fa-file-check" },
            new Notification { Id="N004", Title="Policy Renewal Reminder", Message="Your policy POL-2024-001 will expire on 31 Dec 2024. Renew now to stay protected.", Date="01 Nov 2024", Type="warning", IsRead=false, Icon="fa-bell" },
            new Notification { Id="N005", Title="Claim Under Compliance Review", Message="Claim CLM-2024-0112 has been referred to the Compliance Officer for further review.", Date="26 Jul 2024", Type="warning", IsRead=true, Icon="fa-shield-alt" },
        };

        public static List<Notification> StaffNotifications => new()
        {
            new Notification { Id="SN001", Title="New Claim Registered", Message="Claim CLM-2024-0134 submitted by Priya Patel requires document verification.", Date="12 Aug 2024", Type="primary", IsRead=false, Icon="fa-file-plus" },
            new Notification { Id="SN002", Title="Survey Report Received", Message="Survey Officer Kavya Singh has submitted assessment for claim CLM-2024-0112.", Date="25 Jul 2024", Type="success", IsRead=false, Icon="fa-clipboard-check" },
            new Notification { Id="SN003", Title="High Fraud Score Alert", Message="Claim CLM-2024-0134 has received a fraud score of 89 (High Risk). Immediate review required.", Date="14 Aug 2024", Type="danger", IsRead=false, Icon="fa-exclamation-triangle" },
            new Notification { Id="SN004", Title="Compliance Approved", Message="Compliance Officer has approved claim CLM-2024-0056. Ready for final settlement.", Date="09 May 2024", Type="success", IsRead=true, Icon="fa-shield-check" },
        };
    }
}
