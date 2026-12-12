using DigisureERP.Application.DTOs.MATERIAL.Activity;
using DigisureERP.Application.Interfaces.MATERIAL.Activity;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.MATERIAL.Activity;
//==============================Application@Services==========================
//== AUTHOR NAME : Nitesh Srivastava
//== CREATE DATE : 10 Aug 2026
//============================================================================
namespace DigisureERP.Application.Services.MATERIAL.Activity;        
public class SupItemService
{
    #region Initialization
    private readonly ISupItemRepository _repo;
    public SupItemService(ISupItemRepository repo) => _repo = repo;
    #endregion

    #region GetExportDataAsync
    //public async Task<List<Material_SupItemExportRow>> GetExportDataAsync()
    //{
    //    var data = await _repo.GetAllAsync();

    //    return data.Select(x => new Material_SupItemExportRow
    //    {
    //        SupItemCode = x.SiItem,
    //        SupItemName = x.SupItemName,
    //    }).ToList();
    //}
    #endregion

    #region GetLookupAsync
    //public async Task<List<Material_SupItemLookupDto>> GetLookupAsync()
    //{
    //    var _SupItem = await _repo.GetAllAsync();

    //    return _SupItem
    //        .OrderBy(x => x.SupItemCode)
    //        .Select(x => new Material_SupItemLookupDto
    //        {
    //            id = x.SupItemCode,
    //            name = x.SupItemName
    //        })
    //        .ToList();
    //}
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<Material_SupItemDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<Material_SupItemDto?> GetByIdAsync(string siSupp, string siItem)
    {
        var row = await _repo.GetByIdAsync(siSupp, siItem);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync

    public async Task<CommonResponse> CreateAsync(Material_CreateSupItemDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = new SupItem
            {
                        SiSupp = dto.SiSupp,
                        SiItem = dto.SiItem,
                        SiRate = dto.SiRate,
                        SiSpQty = dto.SiSpQty,
                        SiRjQty = dto.SiRjQty,
                        SiValue = dto.SiValue,
                        SiCatg = dto.SiCatg,
                        SiQuality = dto.SiQuality,
                        SiComRt = dto.SiComRt,
                        SiComDl = dto.SiComDl,
                        SiBlist = dto.SiBlist,
                        SiDelay = dto.SiDelay,
                        SiType = dto.SiType,
                        SiPacketSize = dto.SiPacketSize,
                        SiContractRate = dto.SiContractRate,
                        SiPrefferedVendor = dto.SiPrefferedVendor,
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
    public async Task<CommonResponse> UpdateAsync(string siSupp, string siItem, Material_UpdateSupItemDto dto)
    {
        var response = new CommonResponse();
        try
        {                    
            var entity = await _repo.GetByIdAsync(siSupp, siItem);
            
            if (entity == null)
            {
                throw new InvalidOperationException("SupItem not found.");                    
            }
                    entity.SiRate = dto.SiRate;
                    entity.SiSpQty = dto.SiSpQty;
                    entity.SiRjQty = dto.SiRjQty;
                    entity.SiValue = dto.SiValue;
                    entity.SiCatg = dto.SiCatg;
                    entity.SiQuality = dto.SiQuality;
                    entity.SiComRt = dto.SiComRt;
                    entity.SiComDl = dto.SiComDl;
                    entity.SiBlist = dto.SiBlist;
                    entity.SiDelay = dto.SiDelay;
                    entity.SiType = dto.SiType;
                    entity.SiPacketSize = dto.SiPacketSize;
                    entity.SiContractRate = dto.SiContractRate;
                    entity.SiPrefferedVendor = dto.SiPrefferedVendor;
            var resData = await _repo.UpdateAsync(entity);
            if (resData != null)
            {
                response.Code = resData.Code;
                response.Success = resData.Success;
                response.Message = resData.Message;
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
    public async Task<CommonResponse> DeleteAsync(string siSupp, string siItem)
    {
        var response = new CommonResponse();
        try
        {
            var resData = await _repo.DeleteAsync(siSupp, siItem);
            if (resData != null)
            {
                response.Code = resData.Code;
                response.Success = resData.Success;
                response.Message = resData.Message;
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

    #region MapToDto
    private static Material_SupItemDto MapToDto(SupItem e) => new()
    {
                SiSupp = e.SiSupp,
                SiItem = e.SiItem,
                SiRate = e.SiRate,
                SiSpQty = e.SiSpQty,
                SiRjQty = e.SiRjQty,
                SiValue = e.SiValue,
                SiCatg = e.SiCatg,
                SiQuality = e.SiQuality,
                SiComRt = e.SiComRt,
                SiComDl = e.SiComDl,
                SiBlist = e.SiBlist,
                SiDelay = e.SiDelay,
                SiType = e.SiType,
                SiPacketSize = e.SiPacketSize,
                SiContractRate = e.SiContractRate,
                SiPrefferedVendor = e.SiPrefferedVendor,
    };
    #endregion
}