using System;

namespace DigisureERP.Domain.Entities.Gate.Master
{
    public class Gate_TransactionType
    {
        public string? TranTypeCode { get; set; }

        public string? TranTypeName { get; set; }

        public int? InNumber { get; set; }

        public int? OutNumber { get; set; }

        public byte? TranType { get; set; }

        public bool? CheckInNumber { get; set; }

        public bool? CheckOutNumber { get; set; }

        public int? DataPeriod { get; set; }
    }
}