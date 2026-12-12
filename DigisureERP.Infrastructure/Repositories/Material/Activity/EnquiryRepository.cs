using System.Data;
using Dapper;
using DigisureERP.Application.DTOs.MATERIAL.Activity;
using DigisureERP.Application.Interfaces.MATERIAL.Activity;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.MATERIAL.Activity;
using DigisureERP.Infrastructure.Persistence;        
//==============================Infrastructure@Repositories===================
//== AUTHOR NAME : Nitesh Srivastava
//== CREATE DATE : 27 Aug 2026
//============================================================================
namespace DigisureERP.Infrastructure.Repositories.MATERIAL.Activity;
public class EnquiryRepository : IEnquiryRepository
{
    private readonly DapperContext _ctx;
    public EnquiryRepository(DapperContext ctx) => _ctx = ctx;

    #region GetAllAsync
    public async Task<IEnumerable<Material_GetIndentForEnquiry>> GetIndentsForEnquiryAsync(bool ShowEnquiryGenerated = false)
    {
        return await _ctx.Connection.QueryAsync<Material_GetIndentForEnquiry>(
            "Material.Indent_GetForEnquiry",
            param: new { ShowEnquiryGenerated },
            commandType: CommandType.StoredProcedure,
            transaction: _ctx.Transaction);
    }

    public async Task<IEnumerable<Material_GetIndentDetailForEnquiry>> GetIndentDetailForEnquiryAsync(int DataPeriod, int IndentNo)
    {
        var res = await _ctx.Connection.QueryAsync<Material_GetIndentDetailForEnquiry>
        (
            "Material.IndentDetail_GetForEnquiry", param: new
            {
                IndentNo = IndentNo,
                DataPeriod = DataPeriod 
            }
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );
        return res;
    }

    #endregion

    #region AddAsync

    public async Task<CommonResponseForEnquiry> AddAsync(int? IndentDataPeriod, int? IndentNo, int? EnquiryDataPeriod, string Suppliers)
    {
        var response = new CommonResponseForEnquiry();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponseForEnquiry>
            (
                "Material.Enquiry_Create"
                , param: new
                {
                    IndentNo = IndentNo,
                    IndentDataPeriod = IndentDataPeriod,
                    Suppliers = Suppliers,
                    DataPeriod = EnquiryDataPeriod
                }
                , commandType: CommandType.StoredProcedure
                , transaction: _ctx.Transaction
            );
            if (resData != null)
            {
                response.Code = resData.Code;
                response.Success = resData.Success;
                response.Message = resData.Message;
                response.EnquiryNumbersJson = resData.EnquiryNumbersJson;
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

    #region GetAll
    public async Task<IEnumerable<Enquiry>> GetAllAsync(int? DataPeriod)
    {
        var res =  await _ctx.Connection.QueryAsync<Enquiry>
       (
           "Material.Enquiry_GetAll",
           param: new
           {
               FinancialYearID = DataPeriod
           }
           , commandType: CommandType.StoredProcedure
           , transaction: _ctx.Transaction
       );
        return res;
    }

    #endregion

    #region GetEnquiredSuppliersAsync
    public async Task<IEnumerable<Material_EnquiredSupplier>> GetEnquiredSuppliersAsync(int IndentNo, int IndentDataPeriod)
    {
        return await _ctx.Connection.QueryAsync<Material_EnquiredSupplier>(
            "Material.Enquiry_GetSuppliersByIndent",
            param: new { IndentNo, IndentDataPeriod },
            commandType: CommandType.StoredProcedure,
            transaction: _ctx.Transaction);
    }

    #endregion

}