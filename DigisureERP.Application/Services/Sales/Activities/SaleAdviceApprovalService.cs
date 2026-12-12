using DigisureERP.Application.DTOs.Sales.Activities;
using DigisureERP.Application.Interfaces.Sales.Activities;
using DigisureERP.Domain.Entities;

//==============================Application@Services==========================
//== AUTHOR NAME : GAURAV SHUKLA
//== CREATE DATE : 12 Nov 2026
//============================================================================
namespace DigisureERP.Application.Services.Sales.Activities;

public class SaleAdviceApprovalService
{
    #region Initialization

    private readonly ISaleAdviceApprovalRepository _repo;

    public SaleAdviceApprovalService(ISaleAdviceApprovalRepository repo) => _repo = repo;

    #endregion


    #region GetAllAsync

    public async Task<IEnumerable<SaleAdviceApprovalListDto>> GetAllAsync(int? DataPeriod, int UserID)
        => await _repo.GetAllAsync(DataPeriod,UserID);

    #endregion


    #region GetByIdAsync

    public async Task<SaleAdviceApprovalDto?> GetByIdAsync(int id)
    {
        var e = await _repo.GetByIdAsync(id);
        return e is null ? null : new SaleAdviceApprovalDto
        {
            SaleAdviceNumber = e.SaleAdviceNumber,
            DataPeriod = e.DataPeriod,
            AgentCode = e.AgentCode,
            ValidFromDate = e.ValidFromDate,
            ValidTillDate = e.ValidTillDate,
            ReferenceNumber = e.ReferenceNumber,
            TotalQuantity = e.TotalQuantity,
            ApprovedBy = e.ApprovedBy,
            ApprovedDate = e.ApprovedDate
        };
    }

    #endregion


    #region ApproveAsync

    public async Task<CommonResponse> ApproveAsync(SaleAdviceApproveDto dto)
    {
        var res = new CommonResponse();

        try
        {
            if (string.IsNullOrWhiteSpace(dto.ApprovedBy))
                return new CommonResponse { Success = false, Code = "400", Message = "Approved By is required." };

            var resData = await _repo.ApproveAsync(dto);
            if (resData != null) res = resData;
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
}