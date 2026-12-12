namespace DigisureERP.Application.DTOs;

public class GreetingDto
{
    public int Id { get; set; }
    public string Message { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateGreetingDto
{
    public string Message { get; set; } = string.Empty;
}
