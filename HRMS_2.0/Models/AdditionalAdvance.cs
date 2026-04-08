using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS_2._0.Models
{
    [Serializable]
    public class AdditionalAdvance
    {
        public decimal CurrentAdvanceBalance { get; set; }
        public decimal AdditionalAmount { get; set; }
        public decimal TotalAdvanceAmount { get; set; }
        public decimal EMIAmount { get; set; }
        public DateTime? DateofRequest { get; set; }
        public DateTime? DateofDeposit { get; set; }
        public string EMonth { get; set; }
        public string EYear { get; set; }
        public int NoofEMI { get; set; }
        //public bool IsFromDB { get; set; }

    }
}