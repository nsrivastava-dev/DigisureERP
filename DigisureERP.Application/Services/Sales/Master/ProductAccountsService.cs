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
public class ProductAccountsService
{
    #region Initialization
    private readonly IProductAccountsRepository _repo;
    public ProductAccountsService(IProductAccountsRepository repo) => _repo = repo;
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<Sales_ProductAccountsDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<Sales_ProductAccountsDto?> GetByIdAsync(byte paType, byte paSaleType, bool paFree, string paSeason)
    {
        var row = await _repo.GetByIdAsync(paType, paSaleType, paFree, paSeason);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync

    public async Task<CommonResponse> CreateAsync(Sales_CreateProductAccountsDto dto)
    {
        var response = new CommonResponse();
        try
        {

            var entity = new ProductAccounts
            {
                PaType = dto.PaType,
                PaSaleType = dto.PaSaleType,
                PaFree = dto.PaFree,
                PaAccount = dto.PaAccount,
                PaDetailHead = dto.PaDetailHead,
                PaCostCentre = dto.PaCostCentre,
                PaSeason = dto.PaSeason,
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
    public async Task<CommonResponse> UpdateAsync(byte paType, byte paSaleType, bool paFree, string paSeason, Sales_UpdateProductAccountsDto dto)
    {
        var response = new CommonResponse();
        try
        {                    
            var entity = await _repo.GetByIdAsync(paType, paSaleType, paFree, paSeason);
            
            if (entity == null)
            {
                throw new InvalidOperationException("ProductAccounts not found.");                    
            }
                    entity.PaAccount = dto.PaAccount;
                    entity.PaDetailHead = dto.PaDetailHead;
                    entity.PaCostCentre = dto.PaCostCentre;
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
    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(byte paType, byte paSaleType, bool paFree, string paSeason) 
    {
        try
        {
            var resData = await _repo.DeleteAsync(paType, paSaleType, paFree, paSeason);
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
    private static Sales_ProductAccountsDto MapToDto(ProductAccounts e) => new()
    {
                PaType = e.PaType,
                PaSaleType = e.PaSaleType,
                PaFree = e.PaFree,
                PaAccount = e.PaAccount,
                PaDetailHead = e.PaDetailHead,
                PaCostCentre = e.PaCostCentre,
                PaSeason = e.PaSeason,
    };
    #endregion
}