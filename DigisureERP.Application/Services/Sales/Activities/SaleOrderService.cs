using DigisureERP.Application.DTOs.Sales.Activities;
using DigisureERP.Application.Interfaces.Sales.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Sales.Activities;

//==============================Application@Services==========================
namespace DigisureERP.Application.Services.Sales.Activities;

public class SaleOrderService
{
    #region Initialization
    private readonly ISaleOrderRepository _repo;
    public SaleOrderService(ISaleOrderRepository repo) => _repo = repo;
    #endregion

    #region Reads
    public async Task<IEnumerable<SaleOrderListDto>> GetAllAsync(int FinancialYearID)
        => await _repo.GetAllAsync(FinancialYearID);

    public async Task<SaleOrderDto?> GetByIdAsync(int id, int DataPeriod)
    {
        var row = await _repo.GetByIdAsync(id, DataPeriod);
        return row is null ? null : MapToDto(row);
    }

    public async Task<int> GetNextNumberAsync(int DataPeriod) => await _repo.GetNextNumberAsync(DataPeriod);

    public async Task<IEnumerable<AgentLookupDto>> GetPartiesAsync() => await _repo.GetPartiesAsync();
    #endregion

    #region CreateAsync
    public async Task<CommonResponse> CreateAsync(SaleOrderCreateDto dto)
    {
        try
        {
            var details = MapDetails(dto.Details);

            var entity = new SaleOrder
            {
                SaleOrderNumber = dto.SaleOrderNumber,
                DataPeriod = dto.DataPeriod,
                PartyCode = dto.PartyCode,
                OrderDate = dto.OrderDate,
                ValidFromDate = dto.ValidFromDate,
                ValidTillDate = dto.ValidTillDate,
                PartyOrderNumber = dto.PartyOrderNumber,
                Remarks = dto.Remarks,
                CreatedBy = dto.CreatedBy.ToString(),
                TotalQuantity = dto.TotalQuantity,
                Details = details
            };

            return await _repo.AddAsync(entity);
        }
        catch (Exception ex) { return Fail(ex); }
    }
    #endregion

    #region UpdateAsync
    public async Task<CommonResponse> UpdateAsync(int id, int DataPeriod, SaleOrderUpdateDto dto)
    {
        try
        {
            var entity = await _repo.GetByIdAsync(id, DataPeriod)
                         ?? throw new InvalidOperationException("Sale Order not found.");

            var details = MapDetails(dto.Details);

            entity.PartyCode = dto.PartyCode;
            entity.OrderDate = dto.OrderDate;
            entity.ValidFromDate = dto.ValidFromDate;
            entity.ValidTillDate = dto.ValidTillDate;
            entity.PartyOrderNumber = dto.PartyOrderNumber;
            entity.Remarks = dto.Remarks;
            entity.DataPeriod = DataPeriod;
            entity.TotalQuantity = dto.TotalQuantity;
            entity.Details = details;

            return await _repo.UpdateAsync(entity);
        }
        catch (Exception ex) { return Fail(ex); }
    }
    #endregion

    #region Delete / SendForApproval
    public async Task<CommonResponse> DeleteAsync(int id)
    {
        try { return await _repo.DeleteAsync(id); }
        catch (Exception ex) { return Fail(ex); }
    }

    public async Task<CommonResponse> SendForApproval(int id, int DataPeriod)
    {
        try { return await _repo.SendForApproval(id, DataPeriod); }
        catch (Exception ex) { return Fail(ex); }
    }
    #endregion

    #region Helpers
    private static CommonResponse Fail(Exception ex)
        => new CommonResponse { Code = "999", Success = false, Message = ex.Message };

    private static List<SaleOrderDetail> MapDetails(IEnumerable<SaleOrderDetailDto>? details)
        => (details ?? Enumerable.Empty<SaleOrderDetailDto>())
            .Select(d => new SaleOrderDetail
            {
                SerialNumber = d.SerialNumber,
                ProductCode = d.ProductCode,
                ProductGradeCode = d.ProductGradeCode,
                Quantity = d.Quantity,
                Rate = d.Rate,
                Season = d.Season
            }).ToList();

    private static SaleOrderDto MapToDto(SaleOrder e) => new()
    {
        SaleOrderNumber = e.SaleOrderNumber,
        DataPeriod = e.DataPeriod,
        DataPeriodName = e.DataPeriodName,
        PartyCode = e.PartyCode,
        PartyName = e.PartyName,
        OrderDate = e.OrderDate,
        ValidFromDate = e.ValidFromDate,
        ValidTillDate = e.ValidTillDate,
        PartyOrderNumber = e.PartyOrderNumber,
        Remarks = e.Remarks,
        TotalQuantity = e.TotalQuantity,
        ApprovedBy = e.ApprovedBy,
        ApprovedDate = e.ApprovedDate,
        CreatedBy = e.CreatedBy,
        CreatedOn = e.CreatedOn,
        Details = e.Details?.Select(d => new SaleOrderDetailDto
        {
            SerialNumber = d.SerialNumber,
            ProductCode = d.ProductCode,
            ProductGradeCode = d.ProductGradeCode,
            Quantity = d.Quantity,
            Rate = d.Rate,
            Season = d.Season
        }).ToList() ?? new List<SaleOrderDetailDto>()
    };
    #endregion
}
