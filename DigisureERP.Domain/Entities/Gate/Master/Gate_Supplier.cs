using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Domain.Entities.Gate.Master
{
    public class Gate_Supplier
    {
        public string? SupplierCode { get; set; }

        public string? SupplierName { get; set; }

        public string? Address { get; set; }

        public string? City { get; set; }

        public string? State { get; set; }

        public string? Phone { get; set; }

        public byte? SupplierType { get; set; }

        public bool? Lock { get; set; }

        public string? CompanyTinNumber { get; set; }

        public string? SupplierPinCode { get; set; }

        public string? GSTIN { get; set; }
    }
}