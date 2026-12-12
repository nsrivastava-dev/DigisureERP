namespace DigisureERP.Application.DTOs;

public class EmailEventsDto
{
    public int EmailEventID { get; set; }
    public string Event_Code { get; set; } = string.Empty;
    public string Recipients { get; set; } = string.Empty;
    public string CC_Recipients { get; set; } = string.Empty;
    public string BCC_Recipients { get; set; } = string.Empty;
    public string EmailSubject { get; set; } = string.Empty;
    public string? EmailBody { get; set; }
}

public class UpdateEmailEventsDto
{
    public string Event_Code { get; set; } = string.Empty;
    public string Recipients { get; set; } = string.Empty;
    public string CC_Recipients { get; set; } = string.Empty;
    public string BCC_Recipients { get; set; } = string.Empty;
    public string EmailSubject { get; set; } = string.Empty;
    public string? EmailBody { get; set; }
}
