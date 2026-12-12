using System.Data;
using Dapper;
using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Application.DTOs.Sales.Activities;
using DigisureERP.Application.Interfaces.Finance.Activities;
using DigisureERP.Infrastructure.Persistence;

//==============================Infrastructure@Repositories===================
//== AUTHOR NAME : Raja
//== CREATE DATE : 28 Sep 2026
//== Finance Voucher Entry Repository (Cash, Bank, Journal)
//============================================================================
namespace DigisureERP.Infrastructure.Repositories.Finance.Activities;

public class VoucherEntryRepository : IVoucherEntryRepository
{
    private readonly DapperContext _ctx;

    public VoucherEntryRepository(DapperContext ctx) => _ctx = ctx;

    #region GetVoucherTypesAsync
    public async Task<IEnumerable<VoucherEntryTypeLookupDto>> GetVoucherTypesAsync(
    VoucherNature? nature = null)
    {
        return await _ctx.Connection.QueryAsync<VoucherEntryTypeLookupDto>(
            "[Finance].[VoucherEntry_GetVoucherTypes]",
            new
            {
                Nature = nature.HasValue ? (byte?)nature.Value : null
            },
            transaction: _ctx.Transaction,
            commandType: CommandType.StoredProcedure);
    }
    #endregion

    #region GetTransactionTypesAsync

    public async Task<IEnumerable<VoucherEntryTransactionTypeLookupDto>> GetTransactionTypesAsync(string? voucherType = null)
    {
        return await _ctx.Connection.QueryAsync<VoucherEntryTransactionTypeLookupDto>(
            "[Finance].[VoucherEntry_GetTransactionTypes]",
            new
            {
                VoucherType = voucherType
            },
            transaction: _ctx.Transaction,
            commandType: CommandType.StoredProcedure);
    }
    #endregion

    #region GetBankAccountsAsync
    public async Task<IEnumerable<VoucherEntryBankAccountLookupDto>> GetBankAccountsAsync()
    {
        var banks = (await _ctx.Connection.QueryAsync<VoucherEntryBankAccountLookupDto>(
            "Finance.VoucherEntry_GetBankAccounts",
            transaction: _ctx.Transaction,
            commandType: CommandType.StoredProcedure)).ToList();

        foreach (var b in banks)
            b.CurrentBalance = await GetAccountBalanceAsync(b.AccountCode);

        return banks;
    }
    #endregion

    #region GetCashAccountsAsync
    public async Task<IEnumerable<VoucherEntryCashAccountLookupDto>> GetCashAccountsAsync()
    {
        var accounts = (await _ctx.Connection.QueryAsync<VoucherEntryCashAccountLookupDto>(
            "Finance.VoucherEntry_GetCashAccounts",
            transaction: _ctx.Transaction,
            commandType: CommandType.StoredProcedure)).ToList();

        // Cash account comes from system parameter (Finance.CONTROL -> CN_OWN_AC_CODE)
        var cashSettings = await GetControlSettingsAsync();

        if (!accounts.Any(x => x.AccountCode == cashSettings.CashAccountCode))
            accounts.Insert(0, new VoucherEntryCashAccountLookupDto
            {
                AccountCode = cashSettings.CashAccountCode,
                AccountName = "CASH IN HAND"
            });

        foreach (var c in accounts)
            c.CurrentBalance = await GetAccountBalanceAsync(c.AccountCode);

        return accounts;
    }
    #endregion

    #region SearchAccountsAsync
    public async Task<IEnumerable<VoucherEntryAccountLookupDto>> SearchAccountsAsync(
     string query, int maxResults = 30, bool salesPartyOnly = false)
    {
        return await _ctx.Connection.QueryAsync<VoucherEntryAccountLookupDto>(
            "Finance.VoucherEntry_SearchAccounts",
            new 
            {
                Pattern = $"%{query}%",
                MaxResults = maxResults,
                SalesPartyOnly = salesPartyOnly
            },
            transaction: _ctx.Transaction,
            commandType: CommandType.StoredProcedure);
    }
    #endregion

    #region GetCostCentresAsync
    public async Task<IEnumerable<VoucherEntryCostCentreLookupDto>> GetCostCentresAsync()
    {
        return await _ctx.Connection.QueryAsync<VoucherEntryCostCentreLookupDto>(
            "Finance.VoucherEntry_GetCostCentres",
            transaction: _ctx.Transaction,
            commandType: CommandType.StoredProcedure);
    }
    #endregion

    #region GetPartyChequeNameAsync
    public async Task<string?> GetPartyChequeNameAsync(string accountCode)
    {
        return await _ctx.Connection.QueryFirstOrDefaultAsync<string?>(
            "Finance.VoucherEntry_GetPartyChequeName",
            new
            {
                AccountCode = accountCode
            },
            transaction: _ctx.Transaction,
            commandType: CommandType.StoredProcedure);
    }
    #endregion

    #region GetOutstandingBillsAsync
    public async Task<IEnumerable<VoucherEntryOutstandingBillDto>> GetOutstandingBillsAsync(
        string accountCode, string? currentVoucherType, int? currentVoucherNumber)
    {
        return await _ctx.Connection.QueryAsync<VoucherEntryOutstandingBillDto>(
            "[Finance].[VoucherEntry_GetOutstandingBills]",
            new
            {
                AccountCode = accountCode,
                CurrentVoucherType = currentVoucherType,
                CurrentVoucherNumber = currentVoucherNumber
            },
            transaction: _ctx.Transaction,
            commandType: CommandType.StoredProcedure);
    }
    #endregion

    #region GetPartyTdsInfoAsync
    public async Task<VoucherEntryPartyTdsInfoDto?> GetPartyTdsInfoAsync(string accountCode)
    {
        return await _ctx.Connection.QueryFirstOrDefaultAsync<VoucherEntryPartyTdsInfoDto?>(
            "[Finance].[VoucherEntry_GetPartyTdsInfo]",
            new { AccountCode = accountCode },
            transaction: _ctx.Transaction,
            commandType: CommandType.StoredProcedure);
    }
    #endregion

    #region GetAccountBalanceAsync
    public async Task<decimal> GetAccountBalanceAsync(string accountCode)
    {
        var result = await _ctx.Connection.QueryFirstOrDefaultAsync<decimal?>(
            "Finance.VoucherEntry_GetAccountBalance",
            new { AccountCode = accountCode },
            transaction: _ctx.Transaction,
            commandType: CommandType.StoredProcedure);

        return result ?? 0m;
    }
    #endregion

    #region GetNextVoucherNumberAsync
    public async Task<int> GetNextVoucherNumberAsync(string voucherType, DateTime voucherDate)
    {
        var settings = await GetControlSettingsAsync();

        var lastVtNum = await _ctx.Connection.QueryFirstOrDefaultAsync<int?>(
            "Finance.VoucherEntry_GetLastVoucherTypeNumber",
            new { VoucherType = voucherType },
            transaction: _ctx.Transaction,
            commandType: CommandType.StoredProcedure) ?? 0;

        var maxVchNum = await _ctx.Connection.QueryFirstOrDefaultAsync<int>(
            "Finance.VoucherEntry_GetMaxVoucherNumber",
            new
            {
                VoucherType = voucherType,
                DataPeriod = settings.DataPeriod
            },
            transaction: _ctx.Transaction,
            commandType: CommandType.StoredProcedure);

        return Math.Max(lastVtNum, maxVchNum) + 1;
    }
    #endregion

    #region GetNextReceiptNumberAsync
    public async Task<int> GetNextReceiptNumberAsync()
    {
        return await _ctx.Connection.QueryFirstOrDefaultAsync<int>(
            "Finance.VoucherEntry_GetNextReceiptNumber",
            transaction: _ctx.Transaction,
            commandType: CommandType.StoredProcedure);
    }
    #endregion

    #region GetControlSettingsAsync
    public async Task<VoucherEntryControlSettingsDto> GetControlSettingsAsync()
    {
        return await _ctx.Connection.QueryFirstOrDefaultAsync<VoucherEntryControlSettingsDto>(
            "Finance.VoucherEntry_GetControlSettings",
            transaction: _ctx.Transaction,
            commandType: CommandType.StoredProcedure) ?? new VoucherEntryControlSettingsDto();
    }
    #endregion

    #region SaveVoucherAsync
    public async Task<VoucherEntrySaveResultDto> SaveVoucherAsync(VoucherEntrySubmissionDto voucher)
    {
        try
        {
            var lineItems = new DataTable();

            lineItems.Columns.Add("SerialNo", typeof(int));
            lineItems.Columns.Add("AccountCode", typeof(string));
            lineItems.Columns.Add("Amount", typeof(decimal));
            lineItems.Columns.Add("DbCrBit", typeof(bool));
            lineItems.Columns.Add("Narration1", typeof(string));
            lineItems.Columns.Add("Narration2", typeof(string));
            lineItems.Columns.Add("Narration3", typeof(string));
            lineItems.Columns.Add("CostCentreDetail", typeof(string));
            lineItems.Columns.Add("CostCentreCode", typeof(short));
            lineItems.Columns.Add("ChequeNo", typeof(string));
            lineItems.Columns.Add("ChequeDate", typeof(DateTime));
            lineItems.Columns.Add("ChequeName", typeof(string));
            lineItems.Columns.Add("RefNo", typeof(int));
            lineItems.Columns.Add("RefDate", typeof(DateTime));
            lineItems.Columns.Add("ReceiptNo", typeof(int));
            lineItems.Columns.Add("ReceiptDate", typeof(DateTime));
            lineItems.Columns.Add("BillNo", typeof(string));
            lineItems.Columns.Add("BillDate", typeof(DateTime));
            lineItems.Columns.Add("DueDate", typeof(DateTime));
            lineItems.Columns.Add("PONo", typeof(string));
            lineItems.Columns.Add("PODate", typeof(DateTime));
            lineItems.Columns.Add("Quantity", typeof(decimal));
            lineItems.Columns.Add("Tag", typeof(byte));
            lineItems.Columns.Add("BillVchType", typeof(string));
            lineItems.Columns.Add("BillVchNumber", typeof(int));
            lineItems.Columns.Add("BillVchSrNo", typeof(short));
            lineItems.Columns.Add("BillVchDataPeriod", typeof(short));

            int srNo = 1;

            foreach (var item in voucher.LineItems)
            {
                bool dbCrBit =item.DebitCredit?.ToUpper() is "C" or "CR"|| item.DebitCredit == "1";

                lineItems.Rows.Add(
                    srNo++,
                    item.AccountCode,
                    Math.Abs(item.Amount),
                    dbCrBit,
                    item.Narration1 ?? (object)DBNull.Value,
                    item.Narration2 ?? (object)DBNull.Value,
                    item.Narration3 ?? (object)DBNull.Value,
                    item.CostCentreDetail ?? (object)DBNull.Value,
                    item.CostCentreCode ?? (object)DBNull.Value,
                    item.ChequeNo ?? (item.IsCounterpart ? voucher.ChequeNo : null) ?? (object)DBNull.Value,
                    item.ChequeDate ?? (item.IsCounterpart ? voucher.ChequeDate : null) ?? (object)DBNull.Value,
                    item.ChequeName ?? (item.IsCounterpart ? voucher.ChequeName : null) ?? (object)DBNull.Value,
                    item.RefNo ?? (object)DBNull.Value,
                    item.RefDate ?? (object)DBNull.Value,
                    item.ReceiptNo ?? (object)DBNull.Value,
                    item.ReceiptDate ?? (object)DBNull.Value,
                    item.BillNo ?? (object)DBNull.Value,
                    item.BillDate ?? (object)DBNull.Value,
                    item.DueDate ?? (object)DBNull.Value,
                    item.PONo ?? (object)DBNull.Value,
                    item.PODate ?? (object)DBNull.Value,
                    item.Quantity ?? (object)DBNull.Value,
                    item.Tag ?? (object)DBNull.Value,
                    item.BillVchType ?? (object)DBNull.Value,
                    item.BillVchNumber ?? (object)DBNull.Value,
                    item.BillVchSrNo ?? (object)DBNull.Value,
                    item.BillVchDataPeriod ?? (object)DBNull.Value
                );
            }
            var parameters = new DynamicParameters();
            parameters.Add("DataPeriod", voucher.DataPeriod);
            parameters.Add("VoucherType", voucher.VoucherType);
            parameters.Add("VoucherNumber", voucher.VoucherNumber);
            parameters.Add("VoucherDate", voucher.VoucherDate.Date);
            parameters.Add("TransactionType", voucher.TransactionType);
            parameters.Add("UserInitials",string.IsNullOrWhiteSpace(voucher.UserInitials)? "sa"
                    : voucher.UserInitials);
            parameters.Add("MasterNarration",
                voucher.MasterNarration ?? string.Empty);

            parameters.Add("LineItems",lineItems.AsTableValuedParameter(
                    "Finance.VoucherEntryLineItemType"));

            return await _ctx.Connection.QueryFirstAsync<VoucherEntrySaveResultDto>(voucher.IsEdit ? "Finance.VoucherEntry_UpdateVoucher" : "Finance.VoucherEntry_SaveVoucher",
                parameters,
                transaction: _ctx.Transaction,
                commandType: CommandType.StoredProcedure);
        }
        catch (Exception ex)
        {
            return new VoucherEntrySaveResultDto
            {
                Success = false,
                Message = $"Error saving voucher: {ex.Message}",
                Errors = new List<VoucherEntryValidationErrorDto>
            {
                new()
                {
                    Field = "General",
                    Message = ex.Message,
                    ErrorCode = "DB_ERROR"
                }
            }
            };
        }
    }
    #endregion

    #region GetVoucherAsync
    public async Task<VoucherEntryDisplayDto?> GetVoucherAsync(string voucherType, int voucherNumber, short? dataPeriod = null)
    {
        var voucher = await _ctx.Connection.QueryFirstOrDefaultAsync<VoucherEntryDisplayDto>(
            "Finance.VoucherEntry_GetVoucherMaster",
            new
            {
                VoucherType = voucherType,
                VoucherNumber = voucherNumber,
                DataPeriod = dataPeriod
            },
            transaction: _ctx.Transaction,
            commandType: CommandType.StoredProcedure);

        if (voucher == null)
            return null;

        voucher.LineItems = (await _ctx.Connection.QueryAsync<VoucherEntryLineDisplayDto>(
                "Finance.VoucherEntry_GetVoucherDetails",
            new
            {
                VoucherType = voucherType,
                VoucherNumber = voucherNumber,
                DataPeriod = voucher.DataPeriod
            },
            transaction: _ctx.Transaction,
            commandType: CommandType.StoredProcedure)).ToList();

        return voucher;
    }
    #endregion

    #region GetSalesReceiptByVoucherAsync

    // Sales Payment Receipt linked to this voucher (PR_VCH_* columns). Returns null if not generated yet.
    public async Task<SalePaymentReceiptDto?> GetSalesReceiptByVoucherAsync(
        short voucherDataPeriod, string voucherType, int voucherNumber)
    {
        var key = await _ctx.Connection.QueryFirstOrDefaultAsync<SalesReceiptKey>(
            @"SELECT TOP 1
                     CAST(PR_DATAPERIOD AS smallint) AS DataPeriod,
                     CAST(PR_NUMBER AS int)          AS Number
              FROM   [Sales].[PAYMENT_RECEIPT]
              WHERE  PR_VCH_DATAPERIOD = @VoucherDataPeriod
                AND  PR_VCH_TYPE       = @VoucherType
                AND  PR_VCH_NUMBER     = @VoucherNumber
              ORDER  BY PR_NUMBER;",
            new { VoucherDataPeriod = voucherDataPeriod, VoucherType = voucherType, VoucherNumber = voucherNumber },
            transaction: _ctx.Transaction);

        if (key == null) return null;

        var header = await _ctx.Connection.QueryFirstOrDefaultAsync<SalePaymentReceiptDto>(
            "[Sales].[PaymentReceipt_Get]",
            new { DataPeriod = key.DataPeriod, PaymentReceiptNumber = key.Number },
            commandType: CommandType.StoredProcedure,
            transaction: _ctx.Transaction);

        if (header == null) return null;

        header.Details = (await _ctx.Connection.QueryAsync<SalePaymentReceiptDetailDto>(
            "[Sales].[PaymentReceiptDetail_Get]",
            new { DataPeriod = key.DataPeriod, PaymentReceiptNumber = key.Number },
            commandType: CommandType.StoredProcedure,
            transaction: _ctx.Transaction)).ToList();

        return header;
    }

    private sealed class SalesReceiptKey
    {
        public short DataPeriod { get; set; }
        public int Number { get; set; }
    }

    #endregion
}
