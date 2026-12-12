using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Domain.Entities.Gate.Master
{
    public class Gate_Employee
    {
        public string? EmployeeCode { get; set; }

        public string? EmployeeName { get; set; }

        public string? Designation { get; set; }

        public bool? Lock { get; set; }

        public string? WindowsUser { get; set; }
    }
}
