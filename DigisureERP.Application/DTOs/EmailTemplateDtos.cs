namespace DigisureERP.Application.DTOs;

public class EmailTemplateDto
{
    public int       Id          { get; set; }
    public string    TemplateKey { get; set; } = string.Empty;
    public string    Name        { get; set; } = string.Empty;
    public string    Category    { get; set; } = string.Empty;
    public string    Subject     { get; set; } = string.Empty;
    public string    BodyHtml    { get; set; } = string.Empty;
    public bool      IsActive    { get; set; }
    public string?   UpdatedBy   { get; set; }
    public DateTime? UpdatedAt   { get; set; }
}

public class UpdateEmailTemplateDto
{
    public string Subject  { get; set; } = string.Empty;
    public string BodyHtml { get; set; } = string.Empty;
}
