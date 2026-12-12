using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Domain.Entities.HRMS.Activities
{
    public class EmployeeLeave
    {
        public string ElCode { get; set; } = string.Empty;

        public string ElLhHead { get; set; } = string.Empty;

        public short ElDataperiod { get; set; }

        public decimal? ElUsed { get; set; }

        public decimal? ElEncashed { get; set; }

        public decimal? ElLapsed { get; set; }

        public decimal? ElOpening { get; set; }

    }
}
