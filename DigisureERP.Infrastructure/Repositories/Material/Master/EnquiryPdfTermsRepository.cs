using Dapper;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.Interfaces.Material.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Material.Master;
using DigisureERP.Infrastructure.Persistence;
using System.Data;
using System.Reflection.Emit;

namespace DigisureERP.Infrastructure.Repositories.Material.Master;
// == Added By Nitesh on 27.06.2026
public class EnquiryPdfTermsRepository : IEnquiryPdfTermsRepository
{
    private readonly DapperContext _ctx;
    public EnquiryPdfTermsRepository(DapperContext ctx) => _ctx = ctx;

    public async Task<IEnumerable<EnquiryPdfTerms>> GetAllAsync()
        => await _ctx.Connection.QueryAsync<EnquiryPdfTerms>(
               "[Material].[EnquiryPdfTerms_GetAll]", commandType: CommandType.StoredProcedure,
               transaction: _ctx.Transaction);

    public async Task<EnquiryPdfTerms?> GetByIdAsync(int id)
        => await _ctx.Connection.QueryFirstOrDefaultAsync<EnquiryPdfTerms>(
               "[Material].[EnquiryPdfTerms_Get]", new { Id = id }, commandType: CommandType.StoredProcedure,
               transaction: _ctx.Transaction);


    public async Task<CommonResponse> AddAsync(EnquiryPdfTerms entity)
    {
        var res = new CommonResponse();
        var parameter = new
        {
            ConfigurationId = entity.ConfigurationId,
            TermNumber = entity.TermNumber,
            TermText = entity.TermText,
            IsActive = entity.IsActive,
        };
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
           "[Material].[EnquiryPdfTerms_Insert]",
           parameter,
           commandType: CommandType.StoredProcedure,
           transaction: _ctx.Transaction);
            if (resData != null)
            {
                res.Success = resData.Success;
                res.Message = resData.Message;
                res.Code = resData.Code;
            }
        }
        catch(Exception ex)
        {
            res.Success = false;
            res.Message = ex.Message;
            res.Code = "999";
        }
       

        return res;
    }

    public async Task<CommonResponse> UpdateAsync(EnquiryPdfTerms entity)
    {
        var res = new CommonResponse();
        var parameter = new
        {
            Id = entity.Id,
            ConfigurationId = entity.ConfigurationId,
            TermNumber = entity.TermNumber,
            TermText = entity.TermText,
            IsActive = entity.IsActive,
        };
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
               "[Material].[EnquiryPdfTerms_Update]", parameter, commandType: CommandType.StoredProcedure,
               transaction: _ctx.Transaction);
            if (resData != null)
            {
                res.Success = resData.Success;
                res.Message = resData.Message;
                res.Code = resData.Code;
            }
        }
        catch (Exception ex)
        {
            res.Success = false;
            res.Message = ex.Message;
            res.Code = "999";
        }
        return res;
    }

    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(int id)
    {
        try
        {
            // 1. Check child records first
            var validationResult = (
                await _ctx.Connection.QueryAsync<CheckChildRecordsResultDto>(
                    "dbo.CheckChildRecords",
                    new
                    {
                        ParentTableName = "Material.EnquiryPdfTerms",
                        PrimaryKeyValue = id
                    },
                    commandType: CommandType.StoredProcedure,
                    transaction: _ctx.Transaction
                )
            ).ToList();

            if (!validationResult.Any())
            {
                return new List<CheckChildRecordsResultDto>
            {
                new CheckChildRecordsResultDto
                {
                    Success = false,
                    Code = "999",
                    Message = "Unable to validate child records.",
                    CanDelete = false
                }
            };
            }

            // 2. If child records exist, return the WHOLE result set
            var validation = validationResult.First();

            if (validation.CanDelete == false)
            {
                return validationResult;
            }

            // 3. No child records -> perform actual delete
            var deleteResult = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Material].[EnquiryPdfTerms_Delete]",
                new
                {
                    Id = id
                },
                commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction
            );

            return new List<CheckChildRecordsResultDto>
        {
            new CheckChildRecordsResultDto
            {
                Success = deleteResult?.Success,
                Message = deleteResult?.Message,
                Code = deleteResult?.Code,
                CanDelete = true,
                ParentTable = "Material.EnquiryPdfTerms",
                PrimaryKeyColumn = "Id",
                PrimaryKeyValue = id.ToString()
            }
        };
        }
        catch (Exception ex)
        {
            return new List<CheckChildRecordsResultDto>
        {
            new CheckChildRecordsResultDto
            {
                Success = false,
                Message = ex.Message,
                Code = "999",
                CanDelete = false
            }
        };
        }
    }
      

}