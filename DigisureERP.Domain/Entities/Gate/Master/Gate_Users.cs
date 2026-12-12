using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Domain.Entities.Gate.Master
{
    public class Gate_Users
    {
        public string? UserCode { get; set; }

        public string? UserName { get; set; }

        public string? UserPassword { get; set; }

        public short? UserLevel { get; set; }

        public short? UserGroup { get; set; }
    }
}