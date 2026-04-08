using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace HRMS_2._0.Models
{
    [Serializable]
    public class AdvanceEMIRecord
    {
        public int EMonth { get; set; }
        public int EYear { get; set; }
        public double EMIAmt { get; set; }
        public string AdvAppId { get; set; }
        public int EmpId { get; set; }
        public int AdvMasterId { get; set; }
        public double OPBal { get; set; }
        public double ClgBal { get; set; }
        public int SrNo { get; set; }

        public AdvanceEMIRecord() { }

        public AdvanceEMIRecord(DataRow row, string advAppId, int empId)
        {
            EMonth = Convert.ToInt32(row["EMonth"]);
            EYear = Convert.ToInt32(row["EYear"]);
            EMIAmt = Convert.ToDouble(row["EMIAmt"]);
            AdvAppId = advAppId;
            EmpId = empId;
            AdvMasterId = Convert.ToInt32(row["AdvMasterRowId"]);
            OPBal = Convert.ToDouble(row["OPBAL"]);
            ClgBal = Convert.ToDouble(row["CLBAL"]);
            SrNo = Convert.ToInt32(row["SrNo"]);
        }

    }
}