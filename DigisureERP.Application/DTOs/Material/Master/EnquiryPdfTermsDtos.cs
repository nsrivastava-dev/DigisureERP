namespace DigisureERP.Application.DTOs.Material.Master;

#region EnquiryPdfTermsDto
// == Added By Nitesh on 27.06.2026
public class EnquiryPdfTermsDto
{
    public int Id { get; set; }

    public int ConfigurationId { get; set; }

    public int TermNumber { get; set; }

    public string? TermText { get; set; }

    public bool IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
#endregion

#region CreateEnquiryPdfTermsDto
// == Added By Nitesh on 27.06.2026
public class CreateEnquiryPdfTermsDto
{
    public int ConfigurationId { get; set; }

    public int TermNumber { get; set; }

    public string? TermText { get; set; }

    public bool IsActive { get; set; }
}
#endregion

#region UpdateEnquiryPdfTermsDto
// == Added By Nitesh on 27.06.2026
public class UpdateEnquiryPdfTermsDto
{
    public int Id { get; set; }

    public int ConfigurationId { get; set; }

    public int TermNumber { get; set; }

    public string? TermText { get; set; }

    public bool IsActive { get; set; }
}
#endregion