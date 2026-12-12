using System.Text.Json.Serialization;
namespace DigisureERP.Application.DTOs.Finance.Activities;

public class CaneCouncilFetchRequestDto
{
    public string FromDate { get; set; } = "";   
    public string ToDate { get; set; } = "";
    public int Season { get; set; }
}

public class CaneCouncilLineDto
{
    [JsonPropertyName("sap_code")] public string SapCode { get; set; } = "";
    [JsonPropertyName("soc_name")] public string SocName { get; set; } = "";
    [JsonPropertyName("canecouncilSAPcode")] public string ComSapCode { get; set; } = "";
    [JsonPropertyName("canecouncil")] public decimal Rate { get; set; }
    [JsonPropertyName("caneqty")] public decimal CaneQty { get; set; }
    [JsonPropertyName("conc_com_value")] public decimal ComValue { get; set; }
    [JsonPropertyName("TDScanecouncilSAPcode")] public string TdsSapCode { get; set; } = "";
    [JsonPropertyName("TDScanecouncil")] public decimal TdsRate { get; set; }
    [JsonPropertyName("TDS_Conc_Com_value")] public decimal TdsValue { get; set; }
}

public class CaneCouncilFetchResultDto
{
    public bool Success { get; set; }
    public bool Locked { get; set; }
    public string? RefNo { get; set; }
    public string? Message { get; set; }
    public int Count { get; set; }
    public List<CaneCouncilLineDto> Data { get; set; } = [];
    public decimal Total { get; set; }
    public decimal TotalQty { get; set; }
    public decimal TotalTds { get; set; }
}

public class CaneCouncilPostRequestDto
{
    public string FromDate { get; set; } = "";
    public string ToDate { get; set; } = "";
    public int Season { get; set; }
    public DateTime VoucherDate { get; set; }
    public string Narration { get; set; } = "";
    public List<CaneCouncilLineDto> Lines { get; set; } = [];
}