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
public class ScrapService
{
    #region Initialization
    private readonly IScrapRepository _repo;
    public ScrapService(IScrapRepository repo) => _repo = repo;
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<Sales_ScrapDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<Sales_ScrapDto?> GetByIdAsync(string id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync

    public async Task<CommonResponse> CreateAsync(Sales_CreateScrapDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = new Scrap
            {
                ScCode = dto.ScCode,
                ScName = dto.ScName,
                ScNormalOpeningQty = dto.ScNormalOpeningQty,
                ScModvatOpeningQty = dto.ScModvatOpeningQty,
                ScNormalOpeningAmt = dto.ScNormalOpeningAmt,
                ScModvatOpeningAmt = dto.ScModvatOpeningAmt,
                ScUom = dto.ScUom,
                ScTcsApply = dto.ScTcsApply,
                ScAcCode = dto.ScAcCode,
                ScDtlCode = dto.ScDtlCode,
                ScCcCode = dto.ScCcCode,
                ScStockItem = dto.ScStockItem,
                ScHsnNo = dto.ScHsnNo,
                ScSgstPercent = dto.ScSgstPercent,
                ScCgstPercent = dto.ScCgstPercent,
                ScIgstPercent = dto.ScIgstPercent,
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
    public async Task<CommonResponse> UpdateAsync(string id, Sales_UpdateScrapDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = await _repo.GetByIdAsync(id);

            if (entity == null)
            {
                throw new InvalidOperationException("Scrap not found.");
            }
            entity.ScName = dto.ScName;
            entity.ScNormalOpeningQty = dto.ScNormalOpeningQty;
            entity.ScModvatOpeningQty = dto.ScModvatOpeningQty;
            entity.ScNormalOpeningAmt = dto.ScNormalOpeningAmt;
            entity.ScModvatOpeningAmt = dto.ScModvatOpeningAmt;
            entity.ScUom = dto.ScUom;
            entity.ScTcsApply = dto.ScTcsApply;
            entity.ScAcCode = dto.ScAcCode;
            entity.ScDtlCode = dto.ScDtlCode;
            entity.ScCcCode = dto.ScCcCode;
            entity.ScStockItem = dto.ScStockItem;
            entity.ScHsnNo = dto.ScHsnNo;
            entity.ScSgstPercent = dto.ScSgstPercent;
            entity.ScCgstPercent = dto.ScCgstPercent;
            entity.ScIgstPercent = dto.ScIgstPercent;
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
    private static Sales_ScrapDto MapToDto(Scrap e) => new()
    {
        ScCode = e.ScCode,
        ScName = e.ScName,
        ScNormalOpeningQty = e.ScNormalOpeningQty,
        ScModvatOpeningQty = e.ScModvatOpeningQty,
        ScNormalOpeningAmt = e.ScNormalOpeningAmt,
        ScModvatOpeningAmt = e.ScModvatOpeningAmt,
        ScUom = e.ScUom,
        ScTcsApply = e.ScTcsApply,
        ScAcCode = e.ScAcCode,
        ScDtlCode = e.ScDtlCode,
        ScCcCode = e.ScCcCode,
        ScStockItem = e.ScStockItem,
        ScHsnNo = e.ScHsnNo,
        ScSgstPercent = e.ScSgstPercent,
        ScCgstPercent = e.ScCgstPercent,
        ScIgstPercent = e.ScIgstPercent,
    };
    #endregion
}