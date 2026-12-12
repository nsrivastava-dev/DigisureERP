using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Domain.Entities.HRMS.Activities
{
    public class OtherAdvance
    {
        public string OaEmployee { get; set; }
        public byte OaType { get; set; }
        public short OaYear { get; set; }
        public string OaHead { get; set; }
        public decimal? OaAmount { get; set; }
        public int OaMonth { get; set; }
    }
}
