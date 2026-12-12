using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Domain.Entities.HRMS.Activities
{
    public class OutDuty
    {
        public int OdNumber { get; set; }
        public string OdEmployee { get; set; }
        public DateTime OdStastDate { get; set; }
        public decimal? OdDuration { get; set; }
        public string? OdAppRover { get; set; }
        public bool? OdCancle { get; set; }
        public bool? OdFsHalf { get; set; }
    }
}
