namespace DigisureERP.ReportRenderer;

public class PageSettings
{
    public int  PageLength  { get; set; } = 60;
    public int  PageWidth   { get; set; } = 100;
    public int  TopMargin   { get; set; } = 2;
    public int  BottomMargin { get; set; } = 2;

    public bool ShowGrandTotal          { get; set; } = true;
    public bool ShowGroupTotal          { get; set; } = true;
    public bool ShowPageTotal           { get; set; } = true;
    public bool ShowRecordCount         { get; set; } = true;
    public bool ShowColumnSeparator     { get; set; } = false;
    public bool ShowRowSeparator        { get; set; } = false;
    public bool ShowColumnHeaderSeparator { get; set; } = false;

    public CaptionSetting PageCaption      { get; set; } = new();
    public CaptionSetting AsOnCaption      { get; set; } = new();
    public CaptionSetting PageTotalCaption { get; set; } = new();
    public CaptionSetting RecordCaption    { get; set; } = new();
}

public class CaptionSetting
{
    public string    Text  { get; set; } = "";
    public TextAlign Align { get; set; } = TextAlign.Left;
}
