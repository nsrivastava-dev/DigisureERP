using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Sales.Master;
using DigisureERP.Application.Interfaces.Sales.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Sales.Master;
//==============================Application@Services==========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Application.Services.Sales.Master;        
public class ValidRoAoService
{
    #region Initialization
    private readonly IValidRoAoRepository _repo;
    public ValidRoAoService(IValidRoAoRepository repo) => _repo = repo;
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<Sales_ValidRoAoDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<Sales_ValidRoAoDto?> GetByIdAsync(string id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync

    public async Task<CommonResponse> CreateAsync(Sales_CreateValidRoAoDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = new ValidRoAo
            {
                RoNo = dto.RoNo,
                RoOrAo = dto.RoOrAo,
                RoDtFr = dto.RoDtFr,
                RoDtTl = dto.RoDtTl,
                RoDate = dto.RoDate,
                RoQty = dto.RoQty,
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
    public async Task<CommonResponse> UpdateAsync(string id, Sales_UpdateValidRoAoDto dto)
    {
        var response = new CommonResponse();
        try
        {                    
            var entity = await _repo.GetByIdAsync(id);
            
            if (entity == null)
            {
                throw new InvalidOperationException("ValidRoAo not found.");                    
            }
                    entity.RoOrAo = dto.RoOrAo;
                    entity.RoDtFr = dto.RoDtFr;
                    entity.RoDtTl = dto.RoDtTl;
                    entity.RoDate = dto.RoDate;
                    entity.RoQty = dto.RoQty;
            var resData = await  _repo.UpdateAsync(entity);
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
    private static Sales_ValidRoAoDto MapToDto(ValidRoAo e) => new()
    {
                RoNo = e.RoNo,
                RoOrAo = e.RoOrAo,
                RoDtFr = e.RoDtFr,
                RoDtTl = e.RoDtTl,
                RoDate = e.RoDate,
                RoQty = e.RoQty,
    };
    #endregion
}