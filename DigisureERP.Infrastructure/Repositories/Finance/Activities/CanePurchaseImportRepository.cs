using Dapper;
using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Application.Interfaces.Finance.Activities;
using DigisureERP.Infrastructure.Persistence;
using System.Data;

//==============================Infrastructure@Repositories=====================
//== AUTHOR NAME : Raja
//== CREATE DATE : 31 Oct 2026
//============================================================================
namespace DigisureERP.Infrastructure.Repositories.Finance.Activities;

public class CanePurchaseImportRepository : ICanePurchaseImportRepository
{
    private readonly DapperContext _ctx;
    public CanePurchaseImportRepository(DapperContext ctx) => _ctx = ctx;

    public async Task<short> GetDataPeriodAsync()
    {
        const string sql = "SELECT DataPeriod FROM Finance.VoucherEntry_GetControlSettings()";
        // VoucherEntry_GetControlSettings is a SP, not a TVF – call it as SP
        var settings = await _ctx.Connection.QueryFirstOrDefaultAsync<dynamic>(
            "Finance.VoucherEntry_GetControlSettings",
            commandType: CommandType.StoredProcedure,
            transaction: _ctx.Transaction);
        return settings?.DataPeriod ?? 101;
    }

    public async Task<CanePurchasePostResultDto> PostVoucherAsync(
        short    dataPeriod,
        DateTime voucherDate,
        string   userCode,
        string   narration,
        string   linesJson)
    {
        var p = new DynamicParameters();
        p.Add("DataPeriod",  dataPeriod);
        p.Add("VoucherDate", voucherDate.Date);
        p.Add("UserCode",    userCode.Length > 3 ? userCode[..3] : userCode);
        p.Add("Narration",   narration);
        p.Add("Lines",       linesJson);

        var row = await _ctx.Connection.QueryFirstOrDefaultAsync<dynamic>(
            "[Finance].[CanePurchaseVoucher_Post]",
            p,
            commandType: CommandType.StoredProcedure,
            transaction: _ctx.Transaction);

        if (row is null)
            return new CanePurchasePostResultDto { Success = false, Message = "No response from database." };

        return new CanePurchasePostResultDto
        {
            Success       = ((string?)row.Success)?.Equals("TRUE", StringComparison.OrdinalIgnoreCase) ?? false,
            Message       = (string?)row.Message ?? "",
            Code          = (string?)row.Code,
            VoucherNumber = (int?)row.VoucherNumber ?? 0
        };
    }
}
