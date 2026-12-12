using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Domain.Entities.HRMS.Activities
{
    public class EmployeeDetails
    {
        public string EdCode { get; set; } = string.Empty;

        public string EdSlHead { get; set; } = string.Empty;

        public decimal? EdPercent { get; set; }

        public decimal? EdAmount { get; set; }

        public decimal? EdOfSeasonAmount { get; set; }

        public bool? EdLock { get; set; }
    }

}
