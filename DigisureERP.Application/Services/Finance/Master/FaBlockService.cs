using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Application.Interfaces.Finance.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Master;

//==============================Application@Services==========================
//== AUTHOR NAME : Jaya Srivastava
//== CREATE DATE : 10 Jul 2026
//============================================================================
namespace DigisureERP.Application.Services.Finance.Master;        
public class FaBlockService
{
    #region Initialization
    private readonly IFaBlockRepository _repo;
    public FaBlockService(IFaBlockRepository repo) => _repo = repo;
    #endregion

    #region GetExportDataAsync
    public async Task<List<Finance_FaBlockExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new Finance_FaBlockExportRow
        {
            FbCode = x.FbCode,
            FbName = x.FbName,
        }).ToList();
    }
    #endregion

    #region GetLookupAsync
    public async Task<List<Finance_FaBlockLookupDto>> GetLookupAsync()
    {
        var _FaBlock = await _repo.GetAllAsync();

        return _FaBlock
            .OrderBy(x => x.FbCode)
            .Select(x => new Finance_FaBlockLookupDto
            {
                id = x.FbCode,
                name = x.FbName
            })
            .ToList();
    }
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<Finance_FaBlockDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<Finance_FaBlockDto?> GetByIdAsync(byte id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync

    public async Task<CommonResponse> CreateAsync(Finance_CreateFaBlockDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = new FaBlock
            {
                        FbCode = dto.FbCode,
                        FbName = dto.FbName,
                        FbRate1 = dto.FbRate1,
                        FbRate2 = dto.FbRate2,
                        FbRate3 = dto.FbRate3,
                        FbRate4 = dto.FbRate4,
                        FbRate5 = dto.FbRate5,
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
    public async Task<CommonResponse> UpdateAsync(byte id, Finance_UpdateFaBlockDto dto)
    {
        var response = new CommonResponse();
        try
        {                    
            var entity = await _repo.GetByIdAsync(id);
            
            if (entity == null)
            {
                throw new InvalidOperationException("FaBlock not found.");                    
            }
                    entity.FbName = dto.FbName;
                    entity.FbRate1 = dto.FbRate1;
                    entity.FbRate2 = dto.FbRate2;
                    entity.FbRate3 = dto.FbRate3;
                    entity.FbRate4 = dto.FbRate4;
                    entity.FbRate5 = dto.FbRate5;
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
    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(byte id)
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
    private static Finance_FaBlockDto MapToDto(FaBlock e) => new()
    {
                FbCode = e.FbCode,
                FbName = e.FbName,
                FbRate1 = e.FbRate1,
                FbRate2 = e.FbRate2,
                FbRate3 = e.FbRate3,
                FbRate4 = e.FbRate4,
                FbRate5 = e.FbRate5,
    };
    #endregion
}