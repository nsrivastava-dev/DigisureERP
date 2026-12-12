namespace DigisureERP.Application.DTOs.Material.Master;

#region EnquiryConfigurationDto
// == Added By Nitesh on 27.06.2026
public class EnquiryConfigurationDto
{
    public string? ConfigurationName { get; set; }
    public int Id { get; set; }
    public string? CompanyName { get; set; }
    public string? CompanyAddress { get; set; }
    public string? PurchaseEmail { get; set; }
    public string? GeneralEmail { get; set; }
    public string? FaxNumber { get; set; }
    public string? GstNumber { get; set; }
    public string? PanNumber { get; set; }
    public string? StateName { get; set; }
    public string? ContactNumbers { get; set; }
    public string? DocumentTitle { get; set; }
    public string? QuotationInstruction { get; set; }
    public string? EnclosureText { get; set; }
    public string? ThankingText { get; set; }
    public string? ClosingText { get; set; }
    public string? SignatureCompanyText { get; set; }
    public string? SignatureDesignation { get; set; }
    public bool IsActive { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int? IssueRequestNumber { get; set; }
    public string? CanePurchaseAccountCode { get; set; }
    public string? SocietyAccountCode { get; set; }
    public string? CouncilAccountCode { get; set; }
    public string? TransporterAccountCode { get; set; }
    public string? LoaderAccountCode      { get; set; }
}
#endregion

#region CreateEnquiryConfigurationDto
// == Added By Nitesh on 27.06.2026
public class CreateEnquiryConfigurationDto
{
    public string? ConfigurationName { get; set; }
    public string? CompanyName { get; set; }
    public string? CompanyAddress { get; set; }
    public string? PurchaseEmail { get; set; }
    public string? GeneralEmail { get; set; }
    public string? FaxNumber { get; set; }
    public string? GstNumber { get; set; }
    public string? PanNumber { get; set; }
    public string? StateName { get; set; }
    public string? ContactNumbers { get; set; }
    public string? DocumentTitle { get; set; }
    public string? QuotationInstruction { get; set; }
    public string? EnclosureText { get; set; }
    public string? ThankingText { get; set; }
    public string? ClosingText { get; set; }
    public string? SignatureCompanyText { get; set; }
    public string? SignatureDesignation { get; set; }
    public int? IssueRequestNumber { get; set; }
    public string? CanePurchaseAccountCode { get; set; }
    public string? SocietyAccountCode { get; set; }
    public string?  CouncilAccountCode { get; set; }
    public bool IsActive { get; set; }
}
#endregion

#region UpdateEnquiryConfigurationDto
// == Added By Nitesh on 27.06.2026
public class UpdateEnquiryConfigurationDto
{
    public string? ConfigurationName { get; set; }
    public int Id { get; set; }
    public string? CompanyName { get; set; }
    public string? CompanyAddress { get; set; }
    public string? PurchaseEmail { get; set; }
    public string? GeneralEmail { get; set; }
    public string? FaxNumber { get; set; }
    public string? GstNumber { get; set; }
    public string? PanNumber { get; set; }
    public string? StateName { get; set; }
    public string? ContactNumbers { get; set; }
    public string? DocumentTitle { get; set; }
    public string? QuotationInstruction { get; set; }
    public string? EnclosureText { get; set; }
    public string? ThankingText { get; set; }
    public string? ClosingText { get; set; }
    public string? SignatureCompanyText { get; set; }
    public string? SignatureDesignation { get; set; }
    public int? IssueRequestNumber { get; set; }
    public string? CanePurchaseAccountCode { get; set; }
    public string? SocietyAccountCode { get; set; }
    public string? CouncilAccountCode { get; set; }
    public bool IsActive { get; set; }
}
#endregion