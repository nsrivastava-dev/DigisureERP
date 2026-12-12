using AutoMapper.Configuration.Conventions;
using DigisureERP.Application.DTOs.Sales.Activities;
using DigisureERP.Application.Interfaces.Sales.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Sales.Activities;

//==============================Application@Services==========================
//== AUTHOR NAME : GAURAV SHUKLA
//== CREATE DATE : 06 Oct 2026
//============================================================================
namespace DigisureERP.Application.Services.Sales.Activities;

public class SaleAdviceService
{
    #region Initialization

    private readonly ISaleAdviceRepository _repo;

    public SaleAdviceService(ISaleAdviceRepository repo) => _repo = repo;

    #endregion




    #region GetAllAsync

    public async Task<IEnumerable<SaleAdviceListDto>> GetAllAsync(int FinancialYearID)
        => await _repo.GetAllAsync(FinancialYearID);

    #endregion




    #region GetByIdAsync

    public async Task<SaleAdviceDto?> GetByIdAsync(int id, int DataPeriod)
    {
        var row = await _repo.GetByIdAsync(id, DataPeriod);
        return row is null ? null : MapToDto(row);
    }

    #endregion


    #region CreateAsync

    public async Task<CommonResponse> CreateAsync(SaleAdviceCreateDto dto)
    {
        var response = new CommonResponse();

        try
        {
            var details = MapDetails(dto.Details);

            var entity = new SaleAdvice
            {
                SaleAdviceNumber = dto.SaleAdviceNumber,
                DataPeriod = dto.DataPeriod,
                AgentCode = dto.AgentCode,
                ValidFromDate = dto.ValidFromDate,
                ValidTillDate = dto.ValidTillDate,
                ReferenceNumber = dto.ReferenceNumber,
                CreatedBy = dto.CreatedBy,
                //ApprovedBy = dto.ApprovedBy,
                //ApprovedDate = dto.ApprovedDate,

                // Browser ka total nahi, details ka sum server par nikalo
                TotalQuantity = dto.TotalQuantity,

                Details = details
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

    public async Task<CommonResponse> UpdateAsync(
        int id,
        int DataPeriod,
        SaleAdviceUpdateDto dto)
    {
        var response = new CommonResponse();

        try
        {
            var entity = await _repo.GetByIdAsync(id, DataPeriod);

            if (entity == null)
            {
                throw new InvalidOperationException("Sale Advice not found.");
            }

            var details = MapDetails(dto.Details);

            entity.ValidFromDate = dto.ValidFromDate;
            entity.ValidTillDate = dto.ValidTillDate;
            entity.AgentCode = dto.AgentCode;
            entity.ReferenceNumber = dto.ReferenceNumber;
            entity.DataPeriod = DataPeriod;
            //entity.ApprovedBy = dto.ApprovedBy;
            //entity.ApprovedDate = dto.ApprovedDate;

            // Browser ka total nahi, details ka sum server par nikalo
            entity.TotalQuantity = dto.TotalQuantity;

            entity.Details = details;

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

    public async Task<CommonResponse> DeleteAsync(int id)
    {
        var res = new CommonResponse();

        try
        {
            var resData = await _repo.DeleteAsync(id);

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


    #region GetNextNumberAsync

    public async Task<int> GetNextNumberAsync(int DataPeriod)
        => await _repo.GetNextNumberAsync(DataPeriod);

    #endregion


    #region GetAgentsAsync

    // Sirf Party Type 'A'
    public async Task<IEnumerable<AgentLookupDto>> GetAgentsAsync()
        => await _repo.GetAgentsAsync();

    #endregion


    #region Helpers

    private static List<SaleAdviceDetail> MapDetails(IEnumerable<SaleAdviceDetailDto>? details)
        => (details ?? Enumerable.Empty<SaleAdviceDetailDto>())
            .Select(detail => new SaleAdviceDetail
            {
                SerialNumber = detail.SerialNumber,
                ProductCode = detail.ProductCode,
                ProductGradeCode = detail.ProductGradeCode,
                Quantity = detail.Quantity,
                Rate = detail.Rate,
                Season = detail.Season
            }).ToList();

    private static decimal SumQuantity(IEnumerable<SaleAdviceDetail> details)
        => Math.Round(details.Sum(d => d.Quantity), 2);

    #endregion


    #region MapToDto

    private static SaleAdviceDto MapToDto(SaleAdvice e) => new()
    {
        SaleAdviceNumber = e.SaleAdviceNumber,
        DataPeriodName = e.DataPeriodName,
        DataPeriod = e.DataPeriod,
        AgentCode = e.AgentCode,
        ValidFromDate = e.ValidFromDate,
        ValidTillDate = e.ValidTillDate,
        ReferenceNumber = e.ReferenceNumber,
        ApprovedBy = e.ApprovedBy,
        ApprovedDate = e.ApprovedDate,
        TotalQuantity = e.TotalQuantity,
        CreatedByName = e.CreatedByName,
        CreatedOn = e.CreatedOn,

        Details = e.Details?.Select(detail => new SaleAdviceDetailDto
        {
            SerialNumber = detail.SerialNumber,
            ProductCode = detail.ProductCode,
            ProductGradeCode = detail.ProductGradeCode,
            Quantity = detail.Quantity,
            Rate = detail.Rate,
            Season = detail.Season
        }).ToList() ?? new List<SaleAdviceDetailDto>()
    };

    #endregion

    #region  Send Advice For Approval
    public async Task<CommonResponse> SendAdviceForApproval(
      int id,int DataPeriod)
    {
        var response = new CommonResponse();

        try
        {

            var resData = await _repo.SendAdviceForApproval(id, DataPeriod);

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
}
