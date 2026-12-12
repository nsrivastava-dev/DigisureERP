namespace DigisureERP.Application.DTOs.Sales.Activities
{
    #region SaleAdviceDto

    public class SaleAdviceDto
    {
        public int SaleAdviceNumber { get; set; }
        public int? DataPeriod { get; set; }
        public string? DataPeriodName { get; set; }
        public int? AgentCode { get; set; }
        public DateTime ValidFromDate { get; set; }
        public DateTime ValidTillDate { get; set; }
        public string? ReferenceNumber { get; set; }
        public string? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public decimal? TotalQuantity { get; set; }
        public string? CreatedByName { get; set; }
        public string? CreatedOn { get; set; }

        public List<SaleAdviceDetailDto> Details { get; set; } = new();
    }

    #endregion


    #region SaleAdviceDetailDto

    public class SaleAdviceDetailDto
    {
        public byte SerialNumber { get; set; }
        public byte ProductCode { get; set; }
        public byte ProductGradeCode { get; set; }
        public decimal Quantity { get; set; }
        public decimal? Rate { get; set; }
        public string? Season { get; set; }
    }

    #endregion


    #region SaleAdviceListDto

    public class SaleAdviceListDto
    {
        public int SaleAdviceNumber { get; set; }
        public short DataPeriod { get; set; }
        public string DataPeriodName { get; set; }
        public int? AgentCode { get; set; }

        public DateTime ValidFromDate { get; set; }
        public DateTime ValidTillDate { get; set; }

        public string? ReferenceNumber { get; set; }
        public string? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public decimal? TotalQuantity { get; set; }
        public string? CreatedBy { get; set; }
        public string? CreatedOn { get; set; }

        public byte? SerialNumber { get; set; }
        public byte? ProductCode { get; set; }
        public byte? ProductGradeCode { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? Rate { get; set; }
        public string? Season { get; set; }
    }

    #endregion


    #region SaleAdviceCreateDto

    public class SaleAdviceCreateDto
    {
        public int SaleAdviceNumber { get; set; }
        public int? DataPeriod { get; set; }
        public int? AgentCode { get; set; }
        public DateTime ValidFromDate { get; set; }
        public DateTime ValidTillDate { get; set; }
        public string? ReferenceNumber { get; set; }
        public string? ApprovedBy { get; set; }
        //public DateTime? ApprovedDate { get; set; }
        public decimal? TotalQuantity { get; set; }
        public int? CreatedBy { get; set; }

        public List<SaleAdviceDetailDto> Details { get; set; } = new();
    }

    #endregion


    #region SaleAdviceUpdateDto

    public class SaleAdviceUpdateDto
    {
        public DateTime ValidFromDate { get; set; }
        public DateTime ValidTillDate { get; set; }
        public int? AgentCode { get; set; }
        public string? ReferenceNumber { get; set; }
        //public string? ApprovedBy { get; set; }
        //public DateTime? ApprovedDate { get; set; }
        public decimal? TotalQuantity { get; set; }

        public List<SaleAdviceDetailDto> Details { get; set; } = new();
    }

    #endregion
    public class AgentLookupDto
    {
        public int Code { get; set; }
        public string? Name { get; set; }
    }

}