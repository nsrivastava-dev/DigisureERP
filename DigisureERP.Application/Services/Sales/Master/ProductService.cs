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
public class ProductService
{
    #region Initialization
    private readonly IProductRepository _repo;
    public ProductService(IProductRepository repo) => _repo = repo;
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<Sales_ProductDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<Sales_ProductDto?> GetByIdAsync(byte id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync

    public async Task<CommonResponse> CreateAsync(Sales_CreateProductDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = new Product
            {
                PdCode = dto.PdCode,
                PdName = dto.PdName,
                PdAvgRate = dto.PdAvgRate,
                PdType = dto.PdType,
                PdInternalChallanNo = dto.PdInternalChallanNo,
                PdExternalChallanNo = dto.PdExternalChallanNo,
                PdSaleAcCode = dto.PdSaleAcCode,
                PdTransferAcCode = dto.PdTransferAcCode,
                PdQuantity = dto.PdQuantity,
                PdDefaultStockCode = dto.PdDefaultStockCode,
                PdDefaultGrade = dto.PdDefaultGrade,
                PdHsnNo = dto.PdHsnNo,
                PdTaxRate = dto.PdTaxRate,
                PdUom = dto.PdUom,
                PdIsServiceType = dto.PdIsServiceType,
                PdEInvoiceApplicable = dto.PdEInvoiceApplicable,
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
    public async Task<CommonResponse> UpdateAsync(byte id, Sales_UpdateProductDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = await _repo.GetByIdAsync(id);

            if (entity == null)
            {
                throw new InvalidOperationException("Product not found.");
            }
            entity.PdName = dto.PdName;
            entity.PdAvgRate = dto.PdAvgRate;
            entity.PdType = dto.PdType;
            entity.PdInternalChallanNo = dto.PdInternalChallanNo;
            entity.PdExternalChallanNo = dto.PdExternalChallanNo;
            entity.PdSaleAcCode = dto.PdSaleAcCode;
            entity.PdTransferAcCode = dto.PdTransferAcCode;
            entity.PdQuantity = dto.PdQuantity;
            entity.PdDefaultStockCode = dto.PdDefaultStockCode;
            entity.PdDefaultGrade = dto.PdDefaultGrade;
            entity.PdHsnNo = dto.PdHsnNo;
            entity.PdTaxRate = dto.PdTaxRate;
            entity.PdUom = dto.PdUom;
            entity.PdIsServiceType = dto.PdIsServiceType;
            entity.PdEInvoiceApplicable = dto.PdEInvoiceApplicable;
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
    private static Sales_ProductDto MapToDto(Product e) => new()
    {
        PdCode = e.PdCode,
        PdName = e.PdName,
        PdAvgRate = e.PdAvgRate,
        PdType = e.PdType,
        PdInternalChallanNo = e.PdInternalChallanNo,
        PdExternalChallanNo = e.PdExternalChallanNo,
        PdSaleAcCode = e.PdSaleAcCode,
        PdTransferAcCode = e.PdTransferAcCode,
        PdQuantity = e.PdQuantity,
        PdDefaultStockCode = e.PdDefaultStockCode,
        PdDefaultGrade = e.PdDefaultGrade,
        PdHsnNo = e.PdHsnNo,
        PdTaxRate = e.PdTaxRate,
        PdUom = e.PdUom,
        PdIsServiceType = e.PdIsServiceType,
        PdEInvoiceApplicable = e.PdEInvoiceApplicable,
        PDSTANDARDREMARK = e.PDSTANDARDREMARK,
    };
    #endregion
}