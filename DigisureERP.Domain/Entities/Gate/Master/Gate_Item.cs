using System;

namespace DigisureERP.Domain.Entities.Gate.Master
{
    public class Gate_Item
    {
        public string? ItemCode { get; set; }

        public string? ItemName { get; set; }

        public string? UOM { get; set; }

        public decimal? Stock { get; set; }

        public decimal? StockValue { get; set; }

        public decimal? OpeningBalance { get; set; }

        public decimal? OpeningValue { get; set; }

        public decimal? AverageRate { get; set; }

        public string? Class { get; set; }

        public byte? ItemType { get; set; }

        public bool? Lock { get; set; }

        public bool? Weightment { get; set; }

        public string? Narration { get; set; }
    }
}