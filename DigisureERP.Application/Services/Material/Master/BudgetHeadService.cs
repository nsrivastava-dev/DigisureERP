using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Application.Interfaces.Material.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Material.Master;

namespace DigisureERP.Application.Services.Material.Master;

// == Added By Nitesh on 04.07.2026
public class BudgetHeadService
{
    private readonly IBudgetHeadRepository _repo;
    public BudgetHeadService(IBudgetHeadRepository repo) => _repo = repo;

    #region GetAllAsync
    public async Task<IEnumerable<BudgetHeadDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);

    #endregion

    #region GetByIdAsync
    public async Task<BudgetHeadDto?> GetByIdAsync(int id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync
    public async Task<CommonResponse> CreateAsync(CreateBudgetHeadDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = new BudgetHead
            {
                BudgetHeadCode = dto.BudgetHeadCode,
                BudgetHeadName = dto.BudgetHeadName,
                BudgetHeadType = dto.BudgetHeadType
            };
            var result =  await _repo.AddAsync(entity);
            if(result != null)
            {
                res.Code = result.Code; 
                res.Success = result.Success;
                res.Message = result.Message;
            }
        }
        catch(Exception ex)
        {
            res.Code = "999";
            res.Success = false;
            res.Message = ex.Message;
        }
        return res;
    }
    #endregion

    #region UpdateAsync
    public async Task<CommonResponse> UpdateAsync(int id, UpdateBudgetHeadDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = await _repo.GetByIdAsync(id)
           ?? throw new InvalidOperationException("Uom not found.");
            entity.BudgetHeadCode = dto.BudgetHeadCode;
            entity.BudgetHeadName = dto.BudgetHeadName;
            entity.BudgetHeadType = dto.BudgetHeadType;
            var resData =  await _repo.UpdateAsync(entity);
            if (resData != null)
            {
                res.Code = resData.Code;
     
                res.Success = resData.Success;
                res.Message = resData.Message;
            }
        }
        catch (Exception ex)
        {
            res.Code = "999";
            res.Success = false;
            res.Message = ex.Message;
        }
        return res;
    }
    #endregion

    #region DeleteAsync

    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(int id)
    {
        try
        {
            var resData = await _repo.DeleteAsync(id);
            if(resData != null && resData.Any())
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
        catch(Exception ex)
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
    //public Task DeleteAsync(string id) => _repo.DeleteAsync(id);
    #endregion

    #region MapToDto
    private static BudgetHeadDto MapToDto(BudgetHead e) => new()
    {
        BudgetHeadCode = e.BudgetHeadCode,
        BudgetHeadName = e.BudgetHeadName,
        BudgetHeadType = e.BudgetHeadType,
    };
    #endregion
}