using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Application.Interfaces.Material.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Material.Master;
//==============================Application@Services==========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
namespace DigisureERP.Application.Services.Material.Master;        
public class Material_ItemService
{
    #region Initialization
    private readonly IMaterialItemRepository _repo;
    public Material_ItemService(IMaterialItemRepository repo) => _repo = repo;
    #endregion

    #region GetExportDataAsync
    public async Task<List<Material_ItemExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new Material_ItemExportRow
        {
            ICode = x.ICode,
            IName = x.IName,
            IUom = x.IUom,
        }).ToList();
    }
    #endregion

    #region GetLookupAsync
    public async Task<List<Material_ItemLookupDto>> GetLookupAsync()
    {
        var _Item = await _repo.GetAllAsync();

        return _Item
            .OrderBy(x => x.ICode)
            .Select(x => new Material_ItemLookupDto
            {
                id = x.ICode,
                name = x.IName
            })
            .ToList();
    }
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<Material_ItemDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<Material_ItemDto?> GetByIdAsync(string id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync

    public async Task<CommonResponse> CreateAsync(Material_CreateItemDto dto)
    {
        var response = new CommonResponse();

        try
        {
            var entity = new Material_Item
            {
                ICode = dto.ICode,
                IName = dto.IName,
                IUom = dto.IUom,
                IMaxlev = dto.IMaxlev,
                IMinlev = dto.IMinlev,
                IReorder = dto.IReorder,
                IStock = dto.IStock,
                IStockVal = dto.IStockVal,
                IBStock = dto.IBStock,
                IBValue = dto.IBValue,
                ILocation = dto.ILocation,
                IType = dto.IType,
                ICritical = dto.ICritical,
                INarr = dto.INarr,
                ICcnt = dto.ICcnt,
                IPoRt = dto.IPoRt,
                IOpBal = dto.IOpBal,
                IOpVal = dto.IOpVal,
                IBOpBal = dto.IBOpBal,
                IBOpVal = dto.IBOpVal,
                IAvrRt = dto.IAvrRt,
                ISUom = dto.ISUom,
                IFactor = dto.IFactor,
                ISsCode = dto.ISsCode,
                IQcBefore = dto.IQcBefore,
                IQcAfter = dto.IQcAfter,
                ICategory = dto.ICategory,
                ILead = dto.ILead,
                IQOpStock = dto.IQOpStock,
                IQOpValue = dto.IQOpValue,
                IMOpStock = dto.IMOpStock,
                IMOpValue = dto.IMOpValue,
                IQStock = dto.IQStock,
                IQValue = dto.IQValue,
                IMStock = dto.IMStock,
                IMValue = dto.IMValue,
                IClass = dto.IClass,
                IVed = dto.IVed,
                ICetNo = dto.ICetNo,
                ICOrI = dto.ICOrI,
                ILock = dto.ILock,
                IOldCode = dto.IOldCode,
                IPacketSize = dto.IPacketSize,
                ILastReceiptDate = dto.ILastReceiptDate,
                ILastIssueDate = dto.ILastIssueDate,
                IAchead = dto.IAchead,
                IBhead = dto.IBhead,
                ILast1ConsQty = dto.ILast1ConsQty,
                ILast2ConsQty = dto.ILast2ConsQty,
                ILast3ConsQty = dto.ILast3ConsQty,
                ILast4ConsQty = dto.ILast4ConsQty,
                ILast1ConsAmt = dto.ILast1ConsAmt,
                ILast2ConsAmt = dto.ILast2ConsAmt,
                ILast3ConsAmt = dto.ILast3ConsAmt,
                ILast4ConsAmt = dto.ILast4ConsAmt,
                IObselete = dto.IObselete,
                IAddDate = dto.IAddDate,
                IETax = dto.IETax,
                ILabCategory = dto.ILabCategory,
                IPoVarPercent = dto.IPoVarPercent,
                IExempted = dto.IExempted,
                ILongName = dto.ILongName,
                ISerCatCode = dto.ISerCatCode,
                ICatType = dto.ICatType,
                IHsnCode = dto.IHsnCode,
                ISgstRate = dto.ISgstRate,
                ICgstRate = dto.ICgstRate,
                IIgstRate = dto.IIgstRate,
                INonGstinItem = dto.INonGstinItem,
            };
            var resData = await _repo.AddAsync(entity);

            if (resData != null)
            {
                response = resData;
            }

        }
        catch (Exception ex)
        {
            response.Code = "999";
            response.Success = false;
            response.Message = ex.Message;
        }
        return response;
    }

    #endregion

    #region UpdateAsync
    public async Task<CommonResponse> UpdateAsync(string id, Material_UpdateItemDto dto)
    {
        var response = new CommonResponse();

        try
        {
            var entity = await _repo.GetByIdAsync(id);

            if (entity == null)
            {
                throw new InvalidOperationException("Item not found.");
            }
            entity.IName = dto.IName;
            entity.IUom = dto.IUom;
            entity.IMaxlev = dto.IMaxlev;
            entity.IMinlev = dto.IMinlev;
            entity.IReorder = dto.IReorder;
            entity.IStock = dto.IStock;
            entity.IStockVal = dto.IStockVal;
            entity.IBStock = dto.IBStock;
            entity.IBValue = dto.IBValue;
            entity.ILocation = dto.ILocation;
            entity.IType = dto.IType;
            entity.ICritical = dto.ICritical;
            entity.INarr = dto.INarr;
            entity.ICcnt = dto.ICcnt;
            entity.IPoRt = dto.IPoRt;
            entity.IOpBal = dto.IOpBal;
            entity.IOpVal = dto.IOpVal;
            entity.IBOpBal = dto.IBOpBal;
            entity.IBOpVal = dto.IBOpVal;
            entity.IAvrRt = dto.IAvrRt;
            entity.ISUom = dto.ISUom;
            entity.IFactor = dto.IFactor;
            entity.ISsCode = dto.ISsCode;
            entity.IQcBefore = dto.IQcBefore;
            entity.IQcAfter = dto.IQcAfter;
            entity.ICategory = dto.ICategory;
            entity.ILead = dto.ILead;
            entity.IQOpStock = dto.IQOpStock;
            entity.IQOpValue = dto.IQOpValue;
            entity.IMOpStock = dto.IMOpStock;
            entity.IMOpValue = dto.IMOpValue;
            entity.IQStock = dto.IQStock;
            entity.IQValue = dto.IQValue;
            entity.IMStock = dto.IMStock;
            entity.IMValue = dto.IMValue;
            entity.IClass = dto.IClass;
            entity.IVed = dto.IVed;
            entity.ICetNo = dto.ICetNo;
            entity.ICOrI = dto.ICOrI;
            entity.ILock = dto.ILock;
            entity.IOldCode = dto.IOldCode;
            entity.IPacketSize = dto.IPacketSize;
            entity.ILastReceiptDate = dto.ILastReceiptDate;
            entity.ILastIssueDate = dto.ILastIssueDate;
            entity.IAchead = dto.IAchead;
            entity.IBhead = dto.IBhead;
            entity.ILast1ConsQty = dto.ILast1ConsQty;
            entity.ILast2ConsQty = dto.ILast2ConsQty;
            entity.ILast3ConsQty = dto.ILast3ConsQty;
            entity.ILast4ConsQty = dto.ILast4ConsQty;
            entity.ILast1ConsAmt = dto.ILast1ConsAmt;
            entity.ILast2ConsAmt = dto.ILast2ConsAmt;
            entity.ILast3ConsAmt = dto.ILast3ConsAmt;
            entity.ILast4ConsAmt = dto.ILast4ConsAmt;
            entity.IObselete = dto.IObselete;
            entity.IAddDate = dto.IAddDate;
            entity.IETax = dto.IETax;
            entity.ILabCategory = dto.ILabCategory;
            entity.IPoVarPercent = dto.IPoVarPercent;
            entity.IExempted = dto.IExempted;
            entity.ILongName = dto.ILongName;
            entity.ISerCatCode = dto.ISerCatCode;
            entity.ICatType = dto.ICatType;
            entity.IHsnCode = dto.IHsnCode;
            entity.ISgstRate = dto.ISgstRate;
            entity.ICgstRate = dto.ICgstRate;
            entity.IIgstRate = dto.IIgstRate;
            entity.INonGstinItem = dto.INonGstinItem;
            var resData = await _repo.UpdateAsync(entity);

            if (resData != null)
            {
                response = resData;
            }
        }
        catch (Exception ex)
        {
            response.Code = "999";
            response.Success = false;
            response.Message = ex.Message;
        }
        return response;

    }
    #endregion

    #region DeleteAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id)
    {
        try
        {
            var resData = await _repo.DeleteAsync(id);
            if (resData != null && resData.Any())
            {
                return resData;
            }

            return new List<CheckChildRecordsResultDto>
        {
            new CheckChildRecordsResultDto
            {
                Code = "999",
                Success = false,
                Message = "No response received from repository.",
                CanDelete = false
            }
        };
        }
        catch (Exception ex)
        {
            return new List<CheckChildRecordsResultDto>
        {
            new CheckChildRecordsResultDto
            {
                Code = "999",
                Success = false,
                Message = ex.Message,
                CanDelete = false
            }
        };
        }
    }

    #endregion

    #region MapToDto
    private static Material_ItemDto MapToDto(Material_Item e) => new()
    {
                ICode = e.ICode,
                IName = e.IName,
                IUom = e.IUom,
                IMaxlev = e.IMaxlev,
                IMinlev = e.IMinlev,
                IReorder = e.IReorder,
                IStock = e.IStock,
                IStockVal = e.IStockVal,
                IBStock = e.IBStock,
                IBValue = e.IBValue,
                ILocation = e.ILocation,
                IType = e.IType,
                ICritical = e.ICritical,
                INarr = e.INarr,
                ICcnt = e.ICcnt,
                IPoRt = e.IPoRt,
                IOpBal = e.IOpBal,
                IOpVal = e.IOpVal,
                IBOpBal = e.IBOpBal,
                IBOpVal = e.IBOpVal,
                IAvrRt = e.IAvrRt,
                ISUom = e.ISUom,
                IFactor = e.IFactor,
                ISsCode = e.ISsCode,
                IQcBefore = e.IQcBefore,
                IQcAfter = e.IQcAfter,
                ICategory = e.ICategory,
                ILead = e.ILead,
                IQOpStock = e.IQOpStock,
                IQOpValue = e.IQOpValue,
                IMOpStock = e.IMOpStock,
                IMOpValue = e.IMOpValue,
                IQStock = e.IQStock,
                IQValue = e.IQValue,
                IMStock = e.IMStock,
                IMValue = e.IMValue,
                IClass = e.IClass,
                IVed = e.IVed,
                ICetNo = e.ICetNo,
                ICOrI = e.ICOrI,
                ILock = e.ILock,
                IOldCode = e.IOldCode,
                IPacketSize = e.IPacketSize,
                ILastReceiptDate = e.ILastReceiptDate,
                ILastIssueDate = e.ILastIssueDate,
                IAchead = e.IAchead,
                IBhead = e.IBhead,
                ILast1ConsQty = e.ILast1ConsQty,
                ILast2ConsQty = e.ILast2ConsQty,
                ILast3ConsQty = e.ILast3ConsQty,
                ILast4ConsQty = e.ILast4ConsQty,
                ILast1ConsAmt = e.ILast1ConsAmt,
                ILast2ConsAmt = e.ILast2ConsAmt,
                ILast3ConsAmt = e.ILast3ConsAmt,
                ILast4ConsAmt = e.ILast4ConsAmt,
                IObselete = e.IObselete,
                IAddDate = e.IAddDate,
                IETax = e.IETax,
                ILabCategory = e.ILabCategory,
                IPoVarPercent = e.IPoVarPercent,
                IExempted = e.IExempted,
                ILongName = e.ILongName,
                ISerCatCode = e.ISerCatCode,
                ICatType = e.ICatType,
                IHsnCode = e.IHsnCode,
                ISgstRate = e.ISgstRate,
                ICgstRate = e.ICgstRate,
                IIgstRate = e.IIgstRate,
                INonGstinItem = e.INonGstinItem,
    };
    #endregion
}