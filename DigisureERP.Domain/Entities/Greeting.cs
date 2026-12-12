namespace DigisureERP.Domain.Entities;

public class Greeting
{
    public int Id { get; set; }
    public string Message { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
}
