using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Application.Interfaces.Material.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Material.Master;
//==============================Application@Services==========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
namespace DigisureERP.Application.Services.Material.Master;        
public class DepartmentBudgetService
{
    #region Initialization
    private readonly IDepartmentBudgetRepository _repo;
    public DepartmentBudgetService(IDepartmentBudgetRepository repo) => _repo = repo;
    #endregion

    #region GetExportDataAsync
    public async Task<List<DepartmentBudgetExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new DepartmentBudgetExportRow
        {
            BDataperiod = x.BDataperiod.ToString(),
            BDepartment = x.BDepartment,
            BBudgetCode = x.BBudgetCode.ToString(),
        }).ToList();
    }
    #endregion

    #region GetLookupAsync
    public async Task<List<DepartmentBudgetLookupDto>> GetLookupAsync()
    {
        var _DepartmentBudget = await _repo.GetAllAsync();

        return _DepartmentBudget
            .OrderBy(x => x.BDataperiod)
            .Select(x => new DepartmentBudgetLookupDto
            {
                id = x.BDataperiod.ToString(),
                name = x.BDepartment
            })
            .ToList();
    }
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<DepartmentBudgetDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<DepartmentBudgetDto?> GetByIdAsync(short bDataperiod, string bDepartment, int bBudgetCode)
    {
        var row = await _repo.GetByIdAsync(bDataperiod, bDepartment, bBudgetCode);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync

    public async Task<CommonResponse> CreateAsync(CreateDepartmentBudgetDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = new DepartmentBudget
            {
                BDataperiod = dto.BDataperiod,
                BDepartment = dto.BDepartment,
                BBudgetCode = dto.BBudgetCode,
                BAmount = dto.BAmount,
                BExpLpr = dto.BExpLpr,
                BExpPo = dto.BExpPo,
                BExpGi = dto.BExpGi,
                BExpIss = dto.BExpIss,
            };
           var resData =  await _repo.AddAsync(entity);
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
    public async Task<CommonResponse> UpdateAsync(short bDataperiod, string bDepartment, int bBudgetCode, UpdateDepartmentBudgetDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = await _repo.GetByIdAsync(bDataperiod, bDepartment, bBudgetCode);

            if (entity == null)
            {
                throw new InvalidOperationException("DepartmentBudget not found.");
            }
            entity.BAmount = dto.BAmount;
            entity.BExpLpr = dto.BExpLpr;
            entity.BExpPo = dto.BExpPo;
            entity.BExpGi = dto.BExpGi;
            entity.BExpIss = dto.BExpIss;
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
    public async Task<CommonResponse> DeleteAsync(short bDataperiod, string bDepartment, int bBudgetCode)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _repo.DeleteAsync(bDataperiod, bDepartment, bBudgetCode);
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

    #region MapToDto
    private static DepartmentBudgetDto MapToDto(DepartmentBudget e) => new()
    {
                BDataperiod = e.BDataperiod,
                BDepartment = e.BDepartment,
                BBudgetCode = e.BBudgetCode,
                BAmount = e.BAmount,
                BExpLpr = e.BExpLpr,
                BExpPo = e.BExpPo,
                BExpGi = e.BExpGi,
                BExpIss = e.BExpIss,
    };
    #endregion
}