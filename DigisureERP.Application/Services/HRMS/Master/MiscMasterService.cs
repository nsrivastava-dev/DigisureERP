using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Master;
using DigisureERP.Application.Interfaces.HRMS.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.HRMS.Master;
//==============================Application@Services==========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 27 Jun 2026
//============================================================================
namespace DigisureERP.Application.Services.HRMS.Master;        
public class MiscMasterService
{
    #region Initialization
    private readonly IMiscMasterRepository _repo;
    public MiscMasterService(IMiscMasterRepository repo) => _repo = repo;
    #endregion

    #region GetExportDataAsync
    public async Task<List<HRMS_MiscMasterExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new HRMS_MiscMasterExportRow
        {
            MiscMasterCode = x.MsCode,
            MiscMasterName = x.MsName,
            MiscMasterType = x.MsType,
            MiscMasterFare = x.MsFare
        }).ToList();
    }
    #endregion

    #region GetLookupAsync
    public async Task<List<HRMS_MiscMasterLookupDto>> GetLookupAsync()
    {
        var miscMaster = await _repo.GetAllAsync();

        return miscMaster
            .OrderBy(x => x.MsCode)
            .Select(x => new HRMS_MiscMasterLookupDto
            {
                id = x.MsCode,
                name = x.MsName
            })
            .ToList();
    }
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<HRMS_MiscMasterDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<HRMS_MiscMasterDto?> GetByIdAsync(string id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync

    public async Task<CommonResponse> CreateAsync(HRMS_CreateMiscMasterDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = new MiscMaster
        {
                    MsCode = dto.MsCode,
                    MsName = dto.MsName,
                    MsType = dto.MsType,
                    MsFare = dto.MsFare,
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
    public async Task<CommonResponse> UpdateAsync(string id, HRMS_UpdateMiscMasterDto dto)
    {
        var response = new CommonResponse();
        try
        {                    
            var entity = await _repo.GetByIdAsync(id);        
            if (entity == null)
            {
                throw new InvalidOperationException("MiscMaster not found.");                    
            }
                    entity.MsName = dto.MsName;
                    entity.MsType = dto.MsType;
                    entity.MsFare = dto.MsFare;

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
    private static HRMS_MiscMasterDto MapToDto(MiscMaster e) => new()
    {
                MsCode = e.MsCode,
                MsName = e.MsName,
                MsType = e.MsType,
                MsFare = e.MsFare,
    };
    #endregion
}