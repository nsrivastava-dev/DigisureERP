using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Domain.Entities.HRMS.Activities
{
    public class LeaveSlip
    {
        public int LsNumber { get; set; }

        public string LsLhCode { get; set; } = string.Empty;

        public string LsEmployee { get; set; } = string.Empty;

        public DateTime LsStartDate { get; set; }

        public decimal? LsDuration { get; set; }

        public string? LsApprover { get; set; }

        public bool? LsExcess { get; set; }

        public bool? LsFsHalf { get; set; }

        public bool? LsCancel { get; set; }

        public bool? LsLeaveAsAbsent { get; set; }
    }
}
