using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS_2._0.Models
{
    public class TMSDynamicsLeaveApplicationDetails
    {
        public long EmployeeRowID { get; set; }
        public string EmpName { get; set; }
        public long ReportingTo { get; set; }
        public string MailIDOffice { get; set; }
        public long DivisionRowID { get; set; }
        public string DivisionName { get; set; }
        public long MasterDivisionID { get; set; }
        public string MainDivisionName { get; set; }
        public long DesignationRowID { get; set; }
        public string Designation { get; set; }
        public long DepartmentRowID { get; set; }
        public string DeptName { get; set; }
        public string AppNumber { get; set; }
        public DateTime AppLogDate { get; set; }
        public DateTime AppDate { get; set; }
        public long AppTypeRowID { get; set; }
        public string LateComing { get; set; }
        public string EarlyOut { get; set; }
        public string OnDutyPlace { get; set; }
        public string OnDutyETD { get; set; }
        public string OnDutyETR { get; set; }
        public DateTime? OnTourFrom { get; set; } // Nullable for optional fields
        public DateTime? OnTourTo { get; set; } // Nullable for optional fields
        public int OnTourDepartureMode { get; set; }
        public string OnTourDepartureTiming { get; set; }
        public string OnTourDeparturePlaceofVisit { get; set; }
        public int OnTourArrivalMode { get; set; }
        public string OnTourArrivalTiming { get; set; }
        public int NoPunchReason { get; set; }
        public int NoPunchForInTimeOutTime { get; set; }
        public string NoPunchTime { get; set; }
        public string Remarks { get; set; }
        public int ApprovedByHeadRowID { get; set; }
        public string HODApplicationApproval { get; set; }
        public DateTime? HODApprovalDate { get; set; } // Nullable for optional fields
        public string HODRemarks { get; set; }
        public string HRDApplicationApproval { get; set; }
        public DateTime? HRDApprovalDate { get; set; } // Nullable for optional fields
        public string HRDRemarks { get; set; }
        public int SubHODMailSendRowID { get; set; }
        public int MainHODMailSendRowID { get; set; }
        public DateTime? LogDateTime { get; set; } // Nullable for optional fields
    }
    public class TMSLeaveApplicationDetails
    {
        public long EmployeeRowID { get; set; }
        public string EmpName { get; set; }
        public long ReportingTo { get; set; }
        public long DivisionRowID { get; set; }
        public string DivisionName { get; set; }
        public long MasterDivisionID { get; set; }
        public string MainDivisionName { get; set; }
        public long DesignationRowID { get; set; }
        public string Designation { get; set; }
        public long DepartmentRowID { get; set; }
        public string DeptName { get; set; }
        public string AppNumber { get; set; }
        public int LeaveOption { get; set; }
        public DateTime LeaveFrom { get; set; }
        public DateTime LeaveTo { get; set; }
        public string ReasonDetails { get; set; }
        public string AddressDuringLeave { get; set; }
        public int TotalDays { get; set; }
        public float TotalLeaveDays { get; set; }
        public DateTime LeaveApplicationDate { get; set; }
        public string LWPLOP { get; set; }
        public long LeaveRowID { get; set; }
        public string LeaveCode { get; set; }
    }
}