using Dapper;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.Interfaces.Material.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Material.Master;
using DigisureERP.Infrastructure.Persistence;
using Syncfusion.CompoundFile.Net;
using System.Data;
using System.Reflection.Emit;
using System.Security.Cryptography.X509Certificates;

namespace DigisureERP.Infrastructure.Repositories.Material.Master;
// == Added By Nitesh on 27.06.2026
public class EnquiryConfigurationRepository : IEnquiryConfigurationRepository
{
    private readonly DapperContext _ctx;
    public EnquiryConfigurationRepository(DapperContext ctx) => _ctx = ctx;

    public async Task<IEnumerable<EnquiryConfiguration>> GetAllAsync()
    {
        var res = await _ctx.Connection.QueryAsync<EnquiryConfiguration>(
               "[Material].[EnquiryConfiguration_GetAll]", commandType: CommandType.StoredProcedure,
               transaction: _ctx.Transaction);
        return res;
    }
        
    public async Task<EnquiryConfiguration?> GetByIdAsync(int id)
        => await _ctx.Connection.QueryFirstOrDefaultAsync<EnquiryConfiguration>(
               "[Material].[EnquiryConfiguration_Get]", new { Id = id }, commandType: CommandType.StoredProcedure,
               transaction: _ctx.Transaction);

    public async Task<CommonResponse> AddAsync(EnquiryConfiguration entity)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
           "[Material].[EnquiryConfiguration_Create]",
           entity,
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

    public async Task<CommonResponse> UpdateAsync(EnquiryConfiguration entity)
    {
        var res = new CommonResponse();
        var parameter = new
        {
            Id                      = entity.Id,
            ConfigurationName       = entity.ConfigurationName,
            CompanyName             = entity.CompanyName  ,       
            CompanyAddress          = entity.CompanyAddress ,     
            PurchaseEmail           = entity.PurchaseEmail     ,  
            GeneralEmail            = entity.GeneralEmail ,       
            FaxNumber               = entity.FaxNumber  ,         
            GstNumber               = entity.GstNumber ,          
            PanNumber               = entity.PanNumber ,          
            StateName               = entity.StateName ,          
            ContactNumbers          = entity.ContactNumbers ,     
            DocumentTitle           = entity.DocumentTitle  ,     
            QuotationInstruction    = entity.QuotationInstruction,
            EnclosureText           = entity.EnclosureText ,      
            ThankingText            = entity.ThankingText  ,      
            ClosingText             = entity.ClosingText,         
            SignatureCompanyText    = entity.SignatureCompanyText,
            SignatureDesignation      = entity.SignatureDesignation,
            IssueRequestNumber          = entity.IssueRequestNumber,
            CanePurchaseAccountCode     = entity.CanePurchaseAccountCode,
            SocietyAccountCode          = entity.SocietyAccountCode,
            CouncilAccountCode          = entity.CouncilAccountCode,
            IsActive                    = entity.IsActive   ,         
        };
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
               "[Material].[EnquiryConfiguration_Update]", parameter, commandType: CommandType.StoredProcedure,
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
                        ParentTableName = "Material.EnquiryConfiguration",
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
                "[Material].[EnquiryConfiguration_Delete]",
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
                ParentTable = "Material.EnquiryConfiguration",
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