using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Domain.Entities.HRMS.Activities
{
    public class LoanRecovery
    {
        public int LrNumber { get; set; }
        public byte LrInstall { get; set; }
        public DateTime LrDate { get; set; }
        public int? LrSheetNo { get; set; }
        public decimal? LrAmount { get; set; }
        public decimal? LrInterest { get; set; }
        public int? LrType { get; set; }
    }
}
