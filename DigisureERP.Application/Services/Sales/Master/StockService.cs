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
public class StockService
{
    #region Initialization
    private readonly IStockRepository _repo;
    public StockService(IStockRepository repo) => _repo = repo;
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<Sales_StockDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<Sales_StockDto?> GetByIdAsync(string stType, byte stProduct, byte stGrade)
    {
        var row = await _repo.GetByIdAsync(stType, stProduct, stGrade);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync

    public async Task<CommonResponse> CreateAsync(Sales_CreateStockDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = new Stock
            {
                StType = dto.StType,
                StProduct = dto.StProduct,
                StGrade = dto.StGrade,
                StName = dto.StName,
                StOpQty = dto.StOpQty,
                StCurQty = dto.StCurQty,
                StBrix = dto.StBrix,
                StPol = dto.StPol,
                StTankType = dto.StTankType,
                StFree = dto.StFree,
                StPrevOrCurrYear = dto.StPrevOrCurrYear,
                StPolicyNo = dto.StPolicyNo,
                StInsuredAmount = dto.StInsuredAmount,
                StSeason = dto.StSeason,
                StGodown = dto.StGodown,
                StOpLevyQty = dto.StOpLevyQty,
                StInside = dto.StInside,
                StRawSugar = dto.StRawSugar,
                StCapacity = dto.StCapacity,
                StHeight = dto.StHeight,
                StDrierHouse = dto.StDrierHouse,
                StLocation = dto.StLocation,
            };
            var resData = await  _repo.AddAsync(entity);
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
    public async Task<CommonResponse> UpdateAsync(string stType, byte stProduct, byte stGrade, Sales_UpdateStockDto dto)
    {
        var response = new CommonResponse();
        try
        {                    
            var entity = await _repo.GetByIdAsync(stType, stProduct, stGrade);
            
            if (entity == null)
            {
                throw new InvalidOperationException("Stock not found.");                    
            }
                    entity.StName = dto.StName;
                    entity.StOpQty = dto.StOpQty;
                    entity.StCurQty = dto.StCurQty;
                    entity.StBrix = dto.StBrix;
                    entity.StPol = dto.StPol;
                    entity.StTankType = dto.StTankType;
                    entity.StFree = dto.StFree;
                    entity.StPrevOrCurrYear = dto.StPrevOrCurrYear;
                    entity.StPolicyNo = dto.StPolicyNo;
                    entity.StInsuredAmount = dto.StInsuredAmount;
                    entity.StSeason = dto.StSeason;
                    entity.StGodown = dto.StGodown;
                    entity.StOpLevyQty = dto.StOpLevyQty;
                    entity.StInside = dto.StInside;
                    entity.StRawSugar = dto.StRawSugar;
                    entity.StCapacity = dto.StCapacity;
                    entity.StHeight = dto.StHeight;
                    entity.StDrierHouse = dto.StDrierHouse;
                    entity.StLocation = dto.StLocation;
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
    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(string stType, byte stProduct, byte stGrade) 
    {
        try
        {
            var resData = await _repo.DeleteAsync(stType, stProduct, stGrade);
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
    private static Sales_StockDto MapToDto(Stock e) => new()
    {
                StType = e.StType,
                StProduct = e.StProduct,
                StGrade = e.StGrade,
                StName = e.StName,
                StOpQty = e.StOpQty,
                StCurQty = e.StCurQty,
                StBrix = e.StBrix,
                StPol = e.StPol,
                StTankType = e.StTankType,
                StFree = e.StFree,
                StPrevOrCurrYear = e.StPrevOrCurrYear,
                StPolicyNo = e.StPolicyNo,
                StInsuredAmount = e.StInsuredAmount,
                StSeason = e.StSeason,
                StGodown = e.StGodown,
                StOpLevyQty = e.StOpLevyQty,
                StInside = e.StInside,
                StRawSugar = e.StRawSugar,
                StCapacity = e.StCapacity,
                StHeight = e.StHeight,
                StDrierHouse = e.StDrierHouse,
                StLocation = e.StLocation,
    };
    #endregion
}