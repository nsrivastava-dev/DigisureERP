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
public class BsheetService
{
    #region Initialization
    private readonly IBsheetRepository _repo;
    public BsheetService(IBsheetRepository repo) => _repo = repo;
    #endregion

    #region GetExportDataAsync
    public async Task<List<Finance_BsheetExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new Finance_BsheetExportRow
        {
            BhCode = x.BhCode,
            BhName = x.BhName,
        }).ToList();
    }
    #endregion

    #region GetLookupAsync
    public async Task<List<Finance_BsheetLookupDto>> GetLookupAsync()
    {
        var _Bsheet = await _repo.GetAllAsync();

        return _Bsheet
            .OrderBy(x => x.BhCode)
            .Select(x => new Finance_BsheetLookupDto
            {
                id = x.BhCode,
                name = x.BhName
            })
            .ToList();
    }
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<Finance_BsheetDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<Finance_BsheetDto?> GetByIdAsync(int id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync

    public async Task<CommonResponse> CreateAsync(Finance_CreateBsheetDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = new Bsheet
            {
                        BhCode = dto.BhCode,
                        BhName = dto.BhName,
                        BhSDate = dto.BhSDate,
                        BhEDate = dto.BhEDate,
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
    public async Task<CommonResponse> UpdateAsync(int id, Finance_UpdateBsheetDto dto)
    {
        var response = new CommonResponse();
        try
        {                    
            var entity = await _repo.GetByIdAsync(id);
            
            if (entity == null)
            {
                throw new InvalidOperationException("Bsheet not found.");                    
            }
                    entity.BhName = dto.BhName;
                    entity.BhSDate = dto.BhSDate;
                    entity.BhEDate = dto.BhEDate;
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
    private static Finance_BsheetDto MapToDto(Bsheet e) => new()
    {
                BhCode = e.BhCode,
                BhName = e.BhName,
                BhSDate = e.BhSDate,
                BhEDate = e.BhEDate,
    };
    #endregion
}