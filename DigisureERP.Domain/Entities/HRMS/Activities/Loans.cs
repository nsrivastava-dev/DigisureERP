using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Domain.Entities.HRMS.Activities
{
    public class Loans
    {
        public int LNumber { get; set; }

        public DateTime LDate { get; set; }

        public string LEmployee { get; set; } = string.Empty;

        public string LType { get; set; } = string.Empty;

        public string? LApprover { get; set; }

        public decimal LAmount { get; set; }

        public decimal? LInterest { get; set; }

        public decimal LInstallAmount { get; set; }

        public byte? LNoOfInstall { get; set; }

        public byte? LCycle { get; set; }

        public decimal? LRecAmount { get; set; }

        public string? LVchType { get; set; }

        public int? LVchNumber { get; set; }
    }
}
