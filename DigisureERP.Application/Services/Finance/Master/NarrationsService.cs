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
public class NarrationsService
{
    #region Initialization
    private readonly INarrationsRepository _repo;
    public NarrationsService(INarrationsRepository repo) => _repo = repo;
    #endregion

    #region GetExportDataAsync
    public async Task<List<Finance_NarrationsExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new Finance_NarrationsExportRow
        {
            NCode = x.NCode,
            NText1 = x.NText1,
        }).ToList();
    }
    #endregion

    #region GetLookupAsync
    public async Task<List<Finance_NarrationsLookupDto>> GetLookupAsync()
    {
        var _Narrations = await _repo.GetAllAsync();

        return _Narrations
            .OrderBy(x => x.NCode)
            .Select(x => new Finance_NarrationsLookupDto
            {
                id = x.NCode,
                name = x.NText1
            })
            .ToList();
    }
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<Finance_NarrationsDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<Finance_NarrationsDto?> GetByIdAsync(int id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync

    public async Task<CommonResponse> CreateAsync(Finance_CreateNarrationsDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = new Narrations
            {
                        NCode = dto.NCode,
                        NAcCode = dto.NAcCode,
                        NCDetail = dto.NCDetail,
                        NCCode = dto.NCCode,
                        NText1 = dto.NText1,
                        NText2 = dto.NText2,
                        NText3 = dto.NText3,
                        NDbCr = dto.NDbCr,
                        NOpBal = dto.NOpBal,
                        NOpQty = dto.NOpQty,
                        NEstimate = dto.NEstimate,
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
    public async Task<CommonResponse> UpdateAsync(int id, Finance_UpdateNarrationsDto dto)
    {
        var response = new CommonResponse();
        try
        {                    
            var entity = await _repo.GetByIdAsync(id);
            
            if (entity == null)
            {
                throw new InvalidOperationException("Narrations not found.");                    
            }
                    entity.NAcCode = dto.NAcCode;
                    entity.NCDetail = dto.NCDetail;
                    entity.NCCode = dto.NCCode;
                    entity.NText1 = dto.NText1;
                    entity.NText2 = dto.NText2;
                    entity.NText3 = dto.NText3;
                    entity.NDbCr = dto.NDbCr;
                    entity.NOpBal = dto.NOpBal;
                    entity.NOpQty = dto.NOpQty;
                    entity.NEstimate = dto.NEstimate;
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
    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(int id)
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
    private static Finance_NarrationsDto MapToDto(Narrations e) => new()
    {
                NCode = e.NCode,
                NAcCode = e.NAcCode,
                NCDetail = e.NCDetail,
                NCCode = e.NCCode,
                NText1 = e.NText1,
                NText2 = e.NText2,
                NText3 = e.NText3,
                NDbCr = e.NDbCr,
                NOpBal = e.NOpBal,
                NOpQty = e.NOpQty,
                NEstimate = e.NEstimate,
    };
    #endregion
}