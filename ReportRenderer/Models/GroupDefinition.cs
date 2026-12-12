namespace DigisureERP.ReportRenderer;

public class GroupDefinition
{
    public string GroupName { get; set; } = "";

    public required Func<object, string> KeySelector { get; set; }

    public bool PrintFullHeaderAfterGroup { get; set; } = false;

    public Func<string, bool>? PageBreakSelector { get; set; }
}
