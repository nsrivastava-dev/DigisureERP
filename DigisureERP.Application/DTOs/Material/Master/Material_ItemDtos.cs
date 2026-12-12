//==============================Application@DTOs==============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.Material.Master;

#region Material_ItemExportRow
public class Material_ItemExportRow
{
    
    [Display(Name = "Item Code")]
    [ExportColumn(1)]
    public string? ICode { get; set; }

    [Display(Name = "Item Name")]
    [ExportColumn(2)]
    public string? IName { get; set; }

    [Display(Name = "UOM")]
    [ExportColumn(3)]
    public string? IUom { get; set; }
    
}
#endregion

#region Material_ItemLookupDto
public class Material_ItemLookupDto
{
    public string? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region Material_ItemDto        
public class Material_ItemDto
{
        public string ICode { get; set; } = string.Empty;
        public string? IName { get; set; }
        public string IUom { get; set; } = string.Empty;
        public decimal? IMaxlev { get; set; }
        public decimal? IMinlev { get; set; }
        public decimal? IReorder { get; set; }
        public decimal? IStock { get; set; }
        public decimal? IStockVal { get; set; }
        public decimal? IBStock { get; set; }
        public decimal? IBValue { get; set; }
        public int? ILocation { get; set; }
        public short? IType { get; set; }
        public bool? ICritical { get; set; }
        public string? INarr { get; set; }
        public string? ICcnt { get; set; }
        public decimal? IPoRt { get; set; }
        public decimal? IOpBal { get; set; }
        public decimal? IOpVal { get; set; }
        public decimal? IBOpBal { get; set; }
        public decimal? IBOpVal { get; set; }
        public decimal? IAvrRt { get; set; }
        public string? ISUom { get; set; }
        public decimal? IFactor { get; set; }
        public short? ISsCode { get; set; }
        public bool? IQcBefore { get; set; }
        public bool? IQcAfter { get; set; }
        public string? ICategory { get; set; }
        public int? ILead { get; set; }
        public decimal? IQOpStock { get; set; }
        public decimal? IQOpValue { get; set; }
        public decimal? IMOpStock { get; set; }
        public decimal? IMOpValue { get; set; }
        public decimal? IQStock { get; set; }
        public decimal? IQValue { get; set; }
        public decimal? IMStock { get; set; }
        public decimal? IMValue { get; set; }
        public string? IClass { get; set; }
        public string? IVed { get; set; }
        public string? ICetNo { get; set; }
        public bool? ICOrI { get; set; }
        public bool? ILock { get; set; }
        public string? IOldCode { get; set; }
        public decimal? IPacketSize { get; set; }
        public DateTime? ILastReceiptDate { get; set; }
        public DateTime? ILastIssueDate { get; set; }
        public string? IAchead { get; set; }
        public int? IBhead { get; set; }
        public decimal? ILast1ConsQty { get; set; }
        public decimal? ILast2ConsQty { get; set; }
        public decimal? ILast3ConsQty { get; set; }
        public decimal? ILast4ConsQty { get; set; }
        public decimal? ILast1ConsAmt { get; set; }
        public decimal? ILast2ConsAmt { get; set; }
        public decimal? ILast3ConsAmt { get; set; }
        public decimal? ILast4ConsAmt { get; set; }
        public bool? IObselete { get; set; }
        public DateTime? IAddDate { get; set; }
        public decimal? IETax { get; set; }
        public byte? ILabCategory { get; set; }
        public decimal? IPoVarPercent { get; set; }
        public bool? IExempted { get; set; }
        public string? ILongName { get; set; }
        public short? ISerCatCode { get; set; }
        public short? ICatType { get; set; }
        public string? IHsnCode { get; set; }
        public decimal? ISgstRate { get; set; }
        public decimal? ICgstRate { get; set; }
        public decimal? IIgstRate { get; set; }
        public bool? INonGstinItem { get; set; }
}
#endregion

#region Material_CreateItemDto
public class Material_CreateItemDto
{
        public string ICode { get; set; } = string.Empty;
        public string? IName { get; set; }
        public string IUom { get; set; } = string.Empty;
        public decimal? IMaxlev { get; set; }
        public decimal? IMinlev { get; set; }
        public decimal? IReorder { get; set; }
        public decimal? IStock { get; set; }
        public decimal? IStockVal { get; set; }
        public decimal? IBStock { get; set; }
        public decimal? IBValue { get; set; }
        public int? ILocation { get; set; }
        public short? IType { get; set; }
        public bool? ICritical { get; set; }
        public string? INarr { get; set; }
        public string? ICcnt { get; set; }
        public decimal? IPoRt { get; set; }
        public decimal? IOpBal { get; set; }
        public decimal? IOpVal { get; set; }
        public decimal? IBOpBal { get; set; }
        public decimal? IBOpVal { get; set; }
        public decimal? IAvrRt { get; set; }
        public string? ISUom { get; set; }
        public decimal? IFactor { get; set; }
        public short? ISsCode { get; set; }
        public bool? IQcBefore { get; set; }
        public bool? IQcAfter { get; set; }
        public string? ICategory { get; set; }
        public int? ILead { get; set; }
        public decimal? IQOpStock { get; set; }
        public decimal? IQOpValue { get; set; }
        public decimal? IMOpStock { get; set; }
        public decimal? IMOpValue { get; set; }
        public decimal? IQStock { get; set; }
        public decimal? IQValue { get; set; }
        public decimal? IMStock { get; set; }
        public decimal? IMValue { get; set; }
        public string? IClass { get; set; }
        public string? IVed { get; set; }
        public string? ICetNo { get; set; }
        public bool? ICOrI { get; set; }
        public bool? ILock { get; set; }
        public string? IOldCode { get; set; }
        public decimal? IPacketSize { get; set; }
        public DateTime? ILastReceiptDate { get; set; }
        public DateTime? ILastIssueDate { get; set; }
        public string? IAchead { get; set; }
        public int? IBhead { get; set; }
        public decimal? ILast1ConsQty { get; set; }
        public decimal? ILast2ConsQty { get; set; }
        public decimal? ILast3ConsQty { get; set; }
        public decimal? ILast4ConsQty { get; set; }
        public decimal? ILast1ConsAmt { get; set; }
        public decimal? ILast2ConsAmt { get; set; }
        public decimal? ILast3ConsAmt { get; set; }
        public decimal? ILast4ConsAmt { get; set; }
        public bool? IObselete { get; set; }
        public DateTime? IAddDate { get; set; }
        public decimal? IETax { get; set; }
        public byte? ILabCategory { get; set; }
        public decimal? IPoVarPercent { get; set; }
        public bool? IExempted { get; set; }
        public string? ILongName { get; set; }
        public short? ISerCatCode { get; set; }
        public short? ICatType { get; set; }
        public string? IHsnCode { get; set; }
        public decimal? ISgstRate { get; set; }
        public decimal? ICgstRate { get; set; }
        public decimal? IIgstRate { get; set; }
        public bool? INonGstinItem { get; set; }
}
#endregion

#region Material_UpdateItemDto
public class Material_UpdateItemDto
{
        public string? IName { get; set; }
        public string IUom { get; set; } = string.Empty;
        public decimal? IMaxlev { get; set; }
        public decimal? IMinlev { get; set; }
        public decimal? IReorder { get; set; }
        public decimal? IStock { get; set; }
        public decimal? IStockVal { get; set; }
        public decimal? IBStock { get; set; }
        public decimal? IBValue { get; set; }
        public int? ILocation { get; set; }
        public short? IType { get; set; }
        public bool? ICritical { get; set; }
        public string? INarr { get; set; }
        public string? ICcnt { get; set; }
        public decimal? IPoRt { get; set; }
        public decimal? IOpBal { get; set; }
        public decimal? IOpVal { get; set; }
        public decimal? IBOpBal { get; set; }
        public decimal? IBOpVal { get; set; }
        public decimal? IAvrRt { get; set; }
        public string? ISUom { get; set; }
        public decimal? IFactor { get; set; }
        public short? ISsCode { get; set; }
        public bool? IQcBefore { get; set; }
        public bool? IQcAfter { get; set; }
        public string? ICategory { get; set; }
        public int? ILead { get; set; }
        public decimal? IQOpStock { get; set; }
        public decimal? IQOpValue { get; set; }
        public decimal? IMOpStock { get; set; }
        public decimal? IMOpValue { get; set; }
        public decimal? IQStock { get; set; }
        public decimal? IQValue { get; set; }
        public decimal? IMStock { get; set; }
        public decimal? IMValue { get; set; }
        public string? IClass { get; set; }
        public string? IVed { get; set; }
        public string? ICetNo { get; set; }
        public bool? ICOrI { get; set; }
        public bool? ILock { get; set; }
        public string? IOldCode { get; set; }
        public decimal? IPacketSize { get; set; }
        public DateTime? ILastReceiptDate { get; set; }
        public DateTime? ILastIssueDate { get; set; }
        public string? IAchead { get; set; }
        public int? IBhead { get; set; }
        public decimal? ILast1ConsQty { get; set; }
        public decimal? ILast2ConsQty { get; set; }
        public decimal? ILast3ConsQty { get; set; }
        public decimal? ILast4ConsQty { get; set; }
        public decimal? ILast1ConsAmt { get; set; }
        public decimal? ILast2ConsAmt { get; set; }
        public decimal? ILast3ConsAmt { get; set; }
        public decimal? ILast4ConsAmt { get; set; }
        public bool? IObselete { get; set; }
        public DateTime? IAddDate { get; set; }
        public decimal? IETax { get; set; }
        public byte? ILabCategory { get; set; }
        public decimal? IPoVarPercent { get; set; }
        public bool? IExempted { get; set; }
        public string? ILongName { get; set; }
        public short? ISerCatCode { get; set; }
        public short? ICatType { get; set; }
        public string? IHsnCode { get; set; }
        public decimal? ISgstRate { get; set; }
        public decimal? ICgstRate { get; set; }
        public decimal? IIgstRate { get; set; }
        public bool? INonGstinItem { get; set; }
}
#endregion        