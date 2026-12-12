namespace DigisureERP.Domain.Entities.Material.Master;
// == Added By Nitesh on 27.06.2026
public class EnquiryPdfTerms
{
    public int Id { get; set; }

    public int ConfigurationId { get; set; }

    public int TermNumber { get; set; }

    public string? TermText { get; set; }

    public bool IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}