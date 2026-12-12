//==============================Application@DTOs==============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 28 Sep 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.Material.Master;



#region Material_OrderTypeLookupDto
public class Material_OrderTypeLookupDto
{
    public string? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region Material_OrderTypeDto
public class Material_OrderTypeDto
{
    public string? OtCode { get; set; }
    public string? OtName { get; set; }
    public int? OtLNumber { get; set; }
    public string? OtPrefix { get; set; }
    public bool? OtType { get; set; }
}
#endregion

#region Material_CreateOrderTypeDto
public class Material_CreateOrderTypeDto
{
    public string? OtCode { get; set; }
    public string? OtName { get; set; }
    public int? OtLNumber { get; set; }
    public string? OtPrefix { get; set; }
    public bool? OtType { get; set; }
}
#endregion

#region Material_UpdateOrderTypeDto
public class Material_UpdateOrderTypeDto
{
    public string? OtCode { get; set; }
    public string? OtName { get; set; }
    public int? OtLNumber { get; set; }
    public string? OtPrefix { get; set; }
    public bool? OtType { get; set; }
}
#endregion