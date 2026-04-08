using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS_2._0.Models
{
    public class Enum
    {
        public enum OnTourModes
        {
            Air = 1,
            Train = 2,
            Bus = 3,
            Car = 4
        }
        public enum TimeModeTT
        {
            AM = 0,
            PM = 1
        }
        public enum LeaveTypes
        {
            Leave = 1,
            OnDuty = 2,
            OnTour = 3,
            NoPunch = 4
        }
        public enum PFDetails
        {
            PF = 1,
            NONPF = 2
        }
        public enum ESICDetails
        {
            ESIC = 1,
            NONESIC = 2
        }
        public enum StructureCheckOn
        {
            GTH = 1,
            NTH = 2,
            GE = 3,
            CTC = 4
        }
        public enum ApplicationStatus
        {
            None = 0,
            Approve = 1,
            Reject = 2
        }
    }
}