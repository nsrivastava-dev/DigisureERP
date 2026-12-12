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
public class ProductGradeService
{
    #region Initialization
    private readonly IProductGradeRepository _repo;
    public ProductGradeService(IProductGradeRepository repo) => _repo = repo;
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<Sales_ProductGradeDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<Sales_ProductGradeDto?> GetByIdAsync(byte pgCode, byte pgGrade)
    {
        var row = await _repo.GetByIdAsync(pgCode, pgGrade);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync

    public async Task<CommonResponse> CreateAsync(Sales_CreateProductGradeDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = new ProductGrade
            {
                PgCode = dto.PgCode,
                PgGrade = dto.PgGrade,
                PgName = dto.PgName,
                PgPacketSize = dto.PgPacketSize,
                PgAdviceDiff = dto.PgAdviceDiff,
                PgPenaltyDays = dto.PgPenaltyDays,
                PgUom = dto.PgUom,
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
    public async Task<CommonResponse> UpdateAsync(byte pgCode, byte pgGrade, Sales_UpdateProductGradeDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = await _repo.GetByIdAsync(pgCode, pgGrade);

            if (entity == null)
            {
                throw new InvalidOperationException("ProductGrade not found.");
            }
            entity.PgName = dto.PgName;
            entity.PgPacketSize = dto.PgPacketSize;
            entity.PgAdviceDiff = dto.PgAdviceDiff;
            entity.PgPenaltyDays = dto.PgPenaltyDays;
            entity.PgUom = dto.PgUom;
            var resData =  await _repo.UpdateAsync(entity);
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
    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(byte pgCode, byte pgGrade)
    {
        try
        {
            var resData = await _repo.DeleteAsync(pgCode, pgGrade);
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
    private static Sales_ProductGradeDto MapToDto(ProductGrade e) => new()
    {
        PgCode = e.PgCode,
        PgGrade = e.PgGrade,
        PgName = e.PgName,
        PgPacketSize = e.PgPacketSize,
        PgAdviceDiff = e.PgAdviceDiff,
        PgPenaltyDays = e.PgPenaltyDays,
        PgUom = e.PgUom,
    };
    #endregion
}