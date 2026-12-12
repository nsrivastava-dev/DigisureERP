namespace DigisureERP.Application.DTOs.Sales.Activities
{
    #region SaleAdviceApprovalListDto

    // Approval grid ki row (GetAll SP se). Detail columns nahi, sirf header + approval info.
    public class SaleAdviceApprovalListDto
    {
        public int SaleAdviceNumber { get; set; }
        public short DataPeriod { get; set; }
        public string DataPeriodName { get; set; }
        public int? AgentCode { get; set; }
        public DateTime ValidFromDate { get; set; }
        public DateTime ValidTillDate { get; set; }
        public string? ReferenceNumber { get; set; }
        public decimal? TotalQuantity { get; set; }
        public string? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string? CreatedByName { get; set; }
        public string? CreatedOn { get; set; }
        public bool? IsSentForApproval { get; set; }
    }

    #endregion


    #region SaleAdviceApprovalDto

    // Single record (GetById)
    public class SaleAdviceApprovalDto
    {
        public int SaleAdviceNumber { get; set; }
        public short DataPeriod { get; set; }
        public int? AgentCode { get; set; }
        public DateTime ValidFromDate { get; set; }
        public DateTime ValidTillDate { get; set; }
        public string? ReferenceNumber { get; set; }
        public decimal? TotalQuantity { get; set; }
        public string? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
    }

    #endregion


    #region SaleAdviceApproveDto

    public class SaleAdviceApproveDto
    {
        public string ApprovedBy { get; set; } = default!;
        public DateTime ApprovedDate { get; set; }
        public short DataPeriod { get; set; }
        public int SaleAdviceNumber { get; set; }

    }


    #endregion
}