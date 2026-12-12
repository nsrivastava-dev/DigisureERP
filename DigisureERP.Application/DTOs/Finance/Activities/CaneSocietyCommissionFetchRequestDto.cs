using System.Text.Json.Serialization;
namespace DigisureERP.Application.DTOs.Finance.Activities;

public class CaneSocietyCommissionFetchRequestDto
{
    public string FromDate { get; set; } = "";  
    public string ToDate { get; set; } = "";
    public int Season { get; set; }
}

public class CaneSocietyCommissionLineDto
{
    [JsonPropertyName("sap_code")] public string SapCode { get; set; } = "";
    [JsonPropertyName("soc_name")] public string SocName { get; set; } = "";
    [JsonPropertyName("canecommisionSAPcode")] public string ComSapCode { get; set; } = "";
    [JsonPropertyName("canecommision")] public decimal Rate { get; set; }
    [JsonPropertyName("caneQty")] public decimal CaneQty { get; set; }
    [JsonPropertyName("soc_com_value")] public decimal ComValue { get; set; }
    [JsonPropertyName("TDScanecommisionSAPcode")] public string TdsSapCode { get; set; } = "";
    [JsonPropertyName("TDScanecommision")] public decimal TdsRate { get; set; }
    [JsonPropertyName("TDS_Soc_Com_value")] public decimal TdsValue { get; set; }
}

public class CaneSocietyCommissionFetchResultDto
{
    public bool Success { get; set; }
    public bool Locked { get; set; }
    public string? RefNo { get; set; }
    public string? Message { get; set; }
    public int Count { get; set; }
    public List<CaneSocietyCommissionLineDto> Data { get; set; } = [];
    public decimal Total { get; set; }
    public decimal TotalQty { get; set; }
    public decimal TotalTds { get; set; }
}

public class CaneSocietyCommissionPostRequestDto
{
    public string FromDate { get; set; } = "";
    public string ToDate { get; set; } = "";
    public int Season { get; set; }
    public DateTime VoucherDate { get; set; }
    public string Narration { get; set; } = "";
    public List<CaneSocietyCommissionLineDto> Lines { get; set; } = [];
}