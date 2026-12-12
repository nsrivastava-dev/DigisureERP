using DigisureERP.Application.DTOs.MATERIAL.Activity;
using DigisureERP.Application.Interfaces.MATERIAL.Activity;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.MATERIAL.Activity;
//==============================Application@Services==========================
//== AUTHOR NAME : Nitesh Srivastava
//== CREATE DATE : 27 Aug 2026
//============================================================================
namespace DigisureERP.Application.Services.MATERIAL.Activity;        
public class BudgetService
{
    #region Initialization
    private readonly IBudgetRepository _repo;
    public BudgetService(IBudgetRepository repo) => _repo = repo;
    #endregion

    #region GetExportDataAsync
    //public async Task<List<Material_BudgetExportRow>> GetExportDataAsync()
    //{
    //    var data = await _repo.GetAllAsync();

    //    return data.Select(x => new Material_BudgetExportRow
    //    {
    //        BudgetCode = x.BudgetCode,
    //        BudgetName = x.BudgetName,
    //    }).ToList();
    //}
    #endregion

    #region GetLookupAsync
    //public async Task<List<Material_BudgetLookupDto>> GetLookupAsync()
    //{
    //    var _Budget = await _repo.GetAllAsync();

    //    return _Budget
    //        .OrderBy(x => x.BudgetCode)
    //        .Select(x => new Material_BudgetLookupDto
    //        {
    //            id = x.BudgetCode,
    //            name = x.BudgetName
    //        })
    //        .ToList();
    //}
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<Material_BudgetDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<Material_BudgetDto?> GetByIdAsync(short bDataperiod, string bCcentre, int bHead, byte bSeason)
    {
        var row = await _repo.GetByIdAsync(bDataperiod, bCcentre, bHead, bSeason);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync

    public async Task<CommonResponse> CreateAsync(Material_CreateBudgetDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = new Budget
            {
                        BCcentre = dto.BCcentre,
                        BHead = dto.BHead,
                        BSeason = dto.BSeason,
                        BGrant = dto.BGrant,
                        BAGrant = dto.BAGrant,
                        BOpExpInd = dto.BOpExpInd,
                        BOpExpPo = dto.BOpExpPo,
                        BOpExpGi = dto.BOpExpGi,
                        BOpExpIss = dto.BOpExpIss,
                        BExpInd = dto.BExpInd,
                        BExpPo = dto.BExpPo,
                        BExpGi = dto.BExpGi,
                        BExpIss = dto.BExpIss,
                        BApprover = dto.BApprover,
                        BQGrant = dto.BQGrant,
                        BAQGrant = dto.BAQGrant,
                        BOpExpQInd = dto.BOpExpQInd,
                        BOpExpQPo = dto.BOpExpQPo,
                        BOpExpQGi = dto.BOpExpQGi,
                        BOpExpQIss = dto.BOpExpQIss,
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
    public async Task<CommonResponse> UpdateAsync(short bDataperiod, string bCcentre, int bHead, byte bSeason, Material_UpdateBudgetDto dto)
    {
        var response = new CommonResponse();
        try
        {                    
            var entity = await _repo.GetByIdAsync(bDataperiod, bCcentre, bHead, bSeason);
            
            if (entity == null)
            {
                throw new InvalidOperationException("Budget not found.");                    
            }
                    entity.BGrant = dto.BGrant;
                    entity.BAGrant = dto.BAGrant;
                    entity.BOpExpInd = dto.BOpExpInd;
                    entity.BOpExpPo = dto.BOpExpPo;
                    entity.BOpExpGi = dto.BOpExpGi;
                    entity.BOpExpIss = dto.BOpExpIss;
                    entity.BExpInd = dto.BExpInd;
                    entity.BExpPo = dto.BExpPo;
                    entity.BExpGi = dto.BExpGi;
                    entity.BExpIss = dto.BExpIss;
                    entity.BApprover = dto.BApprover;
                    entity.BQGrant = dto.BQGrant;
                    entity.BAQGrant = dto.BAQGrant;
                    entity.BOpExpQInd = dto.BOpExpQInd;
                    entity.BOpExpQPo = dto.BOpExpQPo;
                    entity.BOpExpQGi = dto.BOpExpQGi;
                    entity.BOpExpQIss = dto.BOpExpQIss;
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
    public async Task<CommonResponse> DeleteAsync(short bDataperiod, string bCcentre, int bHead, byte bSeason)
    {
        var response = new CommonResponse();
        try
        {
            var resData = await _repo.DeleteAsync(bDataperiod, bCcentre, bHead, bSeason);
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
    private static Material_BudgetDto MapToDto(Budget e) => new()
    {
                BCcentre = e.BCcentre,
        BDataperiod = e.BDataperiod,
                BHead = e.BHead,
                BSeason = e.BSeason,
                BGrant = e.BGrant,
                BAGrant = e.BAGrant,
                BOpExpInd = e.BOpExpInd,
                BOpExpPo = e.BOpExpPo,
                BOpExpGi = e.BOpExpGi,
                BOpExpIss = e.BOpExpIss,
                BExpInd = e.BExpInd,
                BExpPo = e.BExpPo,
                BExpGi = e.BExpGi,
                BExpIss = e.BExpIss,
                BApprover = e.BApprover,
                BQGrant = e.BQGrant,
                BAQGrant = e.BAQGrant,
                BOpExpQInd = e.BOpExpQInd,
                BOpExpQPo = e.BOpExpQPo,
                BOpExpQGi = e.BOpExpQGi,
                BOpExpQIss = e.BOpExpQIss,
    };
    #endregion
}