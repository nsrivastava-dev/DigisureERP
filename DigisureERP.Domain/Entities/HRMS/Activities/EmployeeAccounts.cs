using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Domain.Entities.HRMS.Activities
{
    public class EmployeeAccounts
    {
        public string EaCode { get; set; }
        public byte EaSrNo { get; set; }
        public byte EaType { get; set; }
        public string? EaAccountCode { get; set; }
        public decimal? EaAmount { get; set; }
        public DateTime? EaStartDedDate { get; set; }
        public DateTime? EaEndDedDate { get; set; }

    }
}
