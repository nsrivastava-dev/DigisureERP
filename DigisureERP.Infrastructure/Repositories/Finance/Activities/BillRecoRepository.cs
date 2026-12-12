using System.Data;
using Dapper;
using DigisureERP.Application.DTOs.Finance.Activities;
using Microsoft.Extensions.Logging;
using DigisureERP.Application.DTOs.Finance.Reports;
using DigisureERP.Application.Interfaces.Finance.Activities;
using DigisureERP.Infrastructure.Persistence;

//==============================Infrastructure@Repositories====================
//== AUTHOR NAME : Raja
//== CREATE DATE : 30 Sep 2026
//== Finance Bill Reconciliation (Tag Debtors / Creditors) Repository
//============================================================================
namespace DigisureERP.Infrastructure.Repositories.Finance.Activities;

public class BillRecoRepository : IBillRecoRepository
{
    private readonly DapperContext _ctx;
    private readonly ILogger<BillRecoRepository> _logger;

    public BillRecoRepository(DapperContext ctx, ILogger<BillRecoRepository> logger)
    {
        _ctx = ctx;
        _logger = logger;
    }

    public async Task<List<Finance_AccountLookupDto>> SearchAccountsAsync(string? query)
    {
        return (await _ctx.Connection.QueryAsync<Finance_AccountLookupDto>(
            "Finance.BillReco_SearchAccounts", new { Term = query?.Trim() },
            transaction: _ctx.Transaction, commandType: CommandType.StoredProcedure)).ToList();
    }

    public async Task<BillRecoDataResultDto> GetTaggingDataAsync(
        string accountCode, DateTime fromDate, DateTime toDate,
        bool onlyBalance, string? refFilter, decimal? amountFilter)
    {
        var result = new BillRecoDataResultDto();

        if (string.IsNullOrWhiteSpace(accountCode))
        {
            result.Success = false;
            result.Message = "Account Code is required.";
            return result;
        }

        try
        {
            result.Account = await _ctx.Connection.QueryFirstOrDefaultAsync<BillRecoAccountInfoDto>(
                "Finance.BillReco_AccountInfoGet", new { AccountCode = accountCode.Trim() },
                transaction: _ctx.Transaction, commandType: CommandType.StoredProcedure);

            if (result.Account == null)
            {
                result.Success = false;
                result.Message = $"Account '{accountCode}' not found.";
                return result;
            }

            var debitParams = new
            {
                AccountCode = accountCode.Trim(),
                FromDate = fromDate.Date,
                ToDate = toDate.Date,
                IsDebit = true,
                OnlyBalance = onlyBalance,
                RefFilter = refFilter?.Trim(),
                AmtFilter = amountFilter
            };

            var creditParams = new
            {
                AccountCode = accountCode.Trim(),
                FromDate = fromDate.Date,
                ToDate = toDate.Date,
                IsDebit = false,
                OnlyBalance = onlyBalance,
                RefFilter = refFilter?.Trim(),
                AmtFilter = amountFilter
            };

            var debits = (await _ctx.Connection.QueryAsync<BillRecoVoucherItemDto>(
                "Finance.BillReco_TaggingDataGet", debitParams,
                transaction: _ctx.Transaction, commandType: CommandType.StoredProcedure)).ToList();
            var credits = (await _ctx.Connection.QueryAsync<BillRecoVoucherItemDto>(
                "Finance.BillReco_TaggingDataGet", creditParams,
                transaction: _ctx.Transaction, commandType: CommandType.StoredProcedure)).ToList();

            result.DebitEntries = debits;
            result.CreditEntries = credits;
            result.Summary = new BillRecoSummaryDto
            {
                TotalDebitCount = debits.Count,
                TotalDebitAmount = debits.Sum(x => x.VdAmount),
                TotalDebitTagged = debits.Sum(x => x.TagAmount),
                TotalDebitBalance = debits.Sum(x => x.BalanceAmount),
                TotalCreditCount = credits.Count,
                TotalCreditAmount = credits.Sum(x => x.VdAmount),
                TotalCreditTagged = credits.Sum(x => x.TagAmount),
                TotalCreditBalance = credits.Sum(x => x.BalanceAmount)
            };
            result.Success = true;
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting tagging data for account {AccountCode}", accountCode);
            result.Success = false;
            result.Message = "Failed to load tagging data: " + ex.Message;
            return result;
        }
    }

    public async Task<BillRecoOperationResultDto> TagVouchersAsync(BillRecoTagRequestDto request)
    {
        if (request?.DebitVoucher == null || request.CreditVoucher == null)
            return Fail("Debit and Credit vouchers are required.");

        var conn = _ctx.Connection;
        if (conn.State != System.Data.ConnectionState.Open) conn.Open();
        using var tx = conn.BeginTransaction();

        try
        {
            var drRow = await conn.QueryFirstOrDefaultAsync<BalanceRow>(
                "Finance.BillReco_VoucherBalanceGet",
                new { request.DebitVoucher.DataPeriod, request.DebitVoucher.Type, request.DebitVoucher.Number, request.DebitVoucher.SrNo },
                tx, commandType: CommandType.StoredProcedure);
            var crRow = await conn.QueryFirstOrDefaultAsync<BalanceRow>(
                "Finance.BillReco_VoucherBalanceGet",
                new { request.CreditVoucher.DataPeriod, request.CreditVoucher.Type, request.CreditVoucher.Number, request.CreditVoucher.SrNo },
                tx, commandType: CommandType.StoredProcedure);

            if (drRow == null || crRow == null) { tx.Rollback(); return Fail("One or both voucher records were not found."); }

            decimal drBalance = Math.Max(0, drRow.VD_AMOUNT - drRow.TagAmount);
            decimal crBalance = Math.Max(0, crRow.VD_AMOUNT - crRow.TagAmount);

            if (drBalance <= 0 || crBalance <= 0) { tx.Rollback(); return Fail("Selected entries must have unadjusted balance > 0."); }

            decimal maxAllowed = Math.Min(drBalance, crBalance);
            decimal tagAmount = maxAllowed;

            if (request.TagAmount.HasValue && request.TagAmount.Value > 0)
            {
                if (request.TagAmount.Value > maxAllowed) { tx.Rollback(); return Fail($"Specified tag amount ({request.TagAmount.Value:N2}) exceeds available balance ({maxAllowed:N2})."); }
                tagAmount = request.TagAmount.Value;
            }

            await conn.ExecuteAsync("Finance.BillReco_VoucherLinkUpdate",
                new
                {
                    LinkType = request.DebitVoucher.Type,
                    LinkNumber = request.DebitVoucher.Number,
                    LinkSrNo = request.DebitVoucher.SrNo,
                    LinkDataPeriod = request.DebitVoucher.DataPeriod,
                    TagAmount = tagAmount,
                    DataPeriod = request.CreditVoucher.DataPeriod,
                    Type = request.CreditVoucher.Type,
                    Number = request.CreditVoucher.Number,
                    SrNo = request.CreditVoucher.SrNo
                },
                tx, commandType: CommandType.StoredProcedure);

            await conn.ExecuteAsync("Finance.BillReco_VoucherLinkUpdate",
                new
                {
                    LinkType = request.CreditVoucher.Type,
                    LinkNumber = request.CreditVoucher.Number,
                    LinkSrNo = request.CreditVoucher.SrNo,
                    LinkDataPeriod = request.CreditVoucher.DataPeriod,
                    TagAmount = tagAmount,
                    DataPeriod = request.DebitVoucher.DataPeriod,
                    Type = request.DebitVoucher.Type,
                    Number = request.DebitVoucher.Number,
                    SrNo = request.DebitVoucher.SrNo
                },
                tx, commandType: CommandType.StoredProcedure);

            tx.Commit();
            return new BillRecoOperationResultDto
            {
                Success = true,
                Message = $"Successfully tagged ₹{tagAmount:N2} between {request.DebitVoucher.Type} #{request.DebitVoucher.Number} and {request.CreditVoucher.Type} #{request.CreditVoucher.Number}.",
                TaggedAmount = tagAmount,
                PairsCount = 1
            };
        }
        catch (Exception ex)
        {
            tx.Rollback();
            _logger.LogError(ex, "Error in TagVouchersAsync");
            return Fail("Failed to tag vouchers: " + ex.Message);
        }
    }

    public async Task<BillRecoOperationResultDto> TagOpeningAsync(BillRecoTagOpeningRequestDto request)
    {
        if (request?.Voucher == null || string.IsNullOrWhiteSpace(request.AccountCode))
            return Fail("Account code and voucher details are required.");

        var conn = _ctx.Connection;
        if (conn.State != System.Data.ConnectionState.Open) conn.Open();
        using var tx = conn.BeginTransaction();

        try
        {
            var accRow = await conn.QueryFirstOrDefaultAsync<OpeningRow>(
                "Finance.BillReco_OpeningGet",
                new { AccountCode = request.AccountCode.Trim() },
                tx, commandType: CommandType.StoredProcedure);

            if (accRow == null) { tx.Rollback(); return Fail("Account not found."); }

            decimal availableOpening = Math.Max(0, accRow.OpeningBalance - accRow.TaggedOpening);
            if (availableOpening <= 0) { tx.Rollback(); return Fail("No remaining Opening Balance available to tag."); }
            if (accRow.IsCredit && !request.IsDebit) { tx.Rollback(); return Fail("Credit Opening Balance can only be tagged against Debit vouchers."); }
            if (!accRow.IsCredit && request.IsDebit) { tx.Rollback(); return Fail("Debit Opening Balance can only be tagged against Credit vouchers."); }

            var vchRow = await conn.QueryFirstOrDefaultAsync<BalanceRow>(
                "Finance.BillReco_VoucherBalanceGet",
                new { request.Voucher.DataPeriod, request.Voucher.Type, request.Voucher.Number, request.Voucher.SrNo },
                tx, commandType: CommandType.StoredProcedure);

            if (vchRow == null) { tx.Rollback(); return Fail("Voucher detail line not found."); }

            decimal vchBalance = Math.Max(0, vchRow.VD_AMOUNT - vchRow.TagAmount);
            if (vchBalance <= 0) { tx.Rollback(); return Fail("Selected voucher already has zero unadjusted balance."); }

            decimal maxAllowed = Math.Min(availableOpening, vchBalance);
            decimal tagAmount = maxAllowed;

            if (request.TagAmount.HasValue && request.TagAmount.Value > 0)
            {
                if (request.TagAmount.Value > maxAllowed) { tx.Rollback(); return Fail($"Specified tag amount ({request.TagAmount.Value:N2}) exceeds available amount ({maxAllowed:N2})."); }
                tagAmount = request.TagAmount.Value;
            }

            await conn.ExecuteAsync("Finance.BillReco_OpeningTagUpdate",
                new { TagAmount = tagAmount, AccountCode = request.AccountCode.Trim() },
                tx, commandType: CommandType.StoredProcedure);

            await conn.ExecuteAsync("Finance.BillReco_VoucherAmountUpdate",
                new { TagAmount = tagAmount, request.Voucher.DataPeriod, request.Voucher.Type, request.Voucher.Number, request.Voucher.SrNo },
                tx, commandType: CommandType.StoredProcedure);

            tx.Commit();
            return new BillRecoOperationResultDto
            {
                Success = true,
                Message = $"Successfully tagged ₹{tagAmount:N2} against Opening Balance for voucher {request.Voucher.Type} #{request.Voucher.Number}.",
                TaggedAmount = tagAmount,
                PairsCount = 1
            };
        }
        catch (Exception ex)
        {
            tx.Rollback();
            _logger.LogError(ex, "Error in TagOpeningAsync");
            return Fail("Failed to tag against opening balance: " + ex.Message);
        }
    }

    public async Task<BillRecoOperationResultDto> UntagVoucherAsync(BillRecoUntagRequestDto request)
    {
        if (request?.Voucher == null)
            return Fail("Voucher detail is required.");

        var conn = _ctx.Connection;
        if (conn.State != System.Data.ConnectionState.Open) conn.Open();
        using var tx = conn.BeginTransaction();

        try
        {
            var vch = await conn.QueryFirstOrDefaultAsync<LinkedRow>(
                "Finance.BillReco_VoucherLinkGet",
                new { request.Voucher.DataPeriod, request.Voucher.Type, request.Voucher.Number, request.Voucher.SrNo },
                tx, commandType: CommandType.StoredProcedure);

            if (vch == null) { tx.Rollback(); return Fail("Voucher not found."); }
            if (vch.TagAmount <= 0 && string.IsNullOrEmpty(vch.LinkedType)) { tx.Rollback(); return Fail("Selected voucher is not tagged."); }

            if (!string.IsNullOrEmpty(vch.LinkedType) && vch.LinkedNumber.HasValue)
            {
                await conn.ExecuteAsync("Finance.BillReco_VoucherTagReset",
                    new { DataPeriod = vch.LinkedDataPeriod, Type = vch.LinkedType, Number = vch.LinkedNumber, SrNo = vch.LinkedSrNo },
                    tx, commandType: CommandType.StoredProcedure);
            }
            else
            {
                await conn.ExecuteAsync("Finance.BillReco_OpeningTagReduce",
                    new { vch.TagAmount, AccountCode = vch.AccountCode },
                    tx, commandType: CommandType.StoredProcedure);
            }

            await conn.ExecuteAsync("Finance.BillReco_VoucherTagReset",
                new { request.Voucher.DataPeriod, request.Voucher.Type, request.Voucher.Number, request.Voucher.SrNo },
                tx, commandType: CommandType.StoredProcedure);

            tx.Commit();
            return new BillRecoOperationResultDto
            {
                Success = true,
                Message = $"Successfully untagged voucher {request.Voucher.Type} #{request.Voucher.Number}.",
                TaggedAmount = vch.TagAmount
            };
        }
        catch (Exception ex)
        {
            tx.Rollback();
            _logger.LogError(ex, "Error in UntagVoucherAsync");
            return Fail("Failed to untag voucher: " + ex.Message);
        }
    }

    public async Task<BillRecoOperationResultDto> UntagAllPartyAsync(string accountCode)
    {
        if (string.IsNullOrWhiteSpace(accountCode))
            return Fail("Account Code is required.");

        var conn = _ctx.Connection;
        if (conn.State != System.Data.ConnectionState.Open) conn.Open();
        using var tx = conn.BeginTransaction();

        try
        {
            await conn.ExecuteAsync("Finance.BillReco_OpeningTagClear",
                new { AccountCode = accountCode.Trim() },
                tx, commandType: CommandType.StoredProcedure);

            int rowsUpdated = await conn.ExecuteAsync("Finance.BillReco_PartyTagReset",
                new { AccountCode = accountCode.Trim() },
                tx, commandType: CommandType.StoredProcedure);

            tx.Commit();
            return new BillRecoOperationResultDto
            {
                Success = true,
                Message = $"Successfully untagged all transactions for account '{accountCode.Trim()}' ({rowsUpdated} voucher details reset).",
                PairsCount = rowsUpdated
            };
        }
        catch (Exception ex)
        {
            tx.Rollback();
            _logger.LogError(ex, "Error in UntagAllPartyAsync");
            return Fail("Failed to untag party: " + ex.Message);
        }
    }

    public async Task<BillRecoOperationResultDto> AutoTagFifoAsync(string accountCode, DateTime fromDate, DateTime toDate)
    {
        if (string.IsNullOrWhiteSpace(accountCode))
            return Fail("Account Code is required.");

        var conn = _ctx.Connection;
        if (conn.State != System.Data.ConnectionState.Open) conn.Open();
        using var tx = conn.BeginTransaction();

        try
        {
            var debitParams = new { AccountCode = accountCode.Trim(), FromDate = fromDate.Date, ToDate = toDate.Date, IsDebit = true };
            var creditParams = new { AccountCode = accountCode.Trim(), FromDate = fromDate.Date, ToDate = toDate.Date, IsDebit = false };

            var debits = (await conn.QueryAsync<BillRecoVoucherItemDto>(
                "Finance.BillReco_FifoDataGet", debitParams,
                tx, commandType: CommandType.StoredProcedure)).ToList();

            var credits = (await conn.QueryAsync<BillRecoVoucherItemDto>(
                "Finance.BillReco_FifoDataGet", creditParams,
                tx, commandType: CommandType.StoredProcedure)).ToList();

            if (debits.Count == 0 || credits.Count == 0)
            {
                tx.Rollback();
                return Fail("Both open Debit and open Credit entries are required for FIFO auto-tagging.");
            }

            int drIndex = 0, crIndex = 0;
            decimal totalTagged = 0;
            int pairsTagged = 0;

            while (drIndex < debits.Count && crIndex < credits.Count)
            {
                var dr = debits[drIndex];
                var cr = credits[crIndex];
                decimal tagAmt = Math.Min(dr.BalanceAmount, cr.BalanceAmount);

                if (tagAmt > 0)
                {
                    await conn.ExecuteAsync("Finance.BillReco_VoucherLinkUpdate",
                        new
                        {
                            LinkType = dr.VdType,
                            LinkNumber = dr.VdNumber,
                            LinkSrNo = dr.VdSrNo,
                            LinkDataPeriod = dr.VdDataPeriod,
                            TagAmount = tagAmt,
                            DataPeriod = cr.VdDataPeriod,
                            Type = cr.VdType,
                            Number = cr.VdNumber,
                            SrNo = cr.VdSrNo
                        },
                        tx, commandType: CommandType.StoredProcedure);

                    await conn.ExecuteAsync("Finance.BillReco_VoucherLinkUpdate",
                        new
                        {
                            LinkType = cr.VdType,
                            LinkNumber = cr.VdNumber,
                            LinkSrNo = cr.VdSrNo,
                            LinkDataPeriod = cr.VdDataPeriod,
                            TagAmount = tagAmt,
                            DataPeriod = dr.VdDataPeriod,
                            Type = dr.VdType,
                            Number = dr.VdNumber,
                            SrNo = dr.VdSrNo
                        },
                        tx, commandType: CommandType.StoredProcedure);

                    totalTagged += tagAmt;
                    pairsTagged++;
                    dr.BalanceAmount -= tagAmt;
                    cr.BalanceAmount -= tagAmt;
                }

                if (dr.BalanceAmount <= 0) drIndex++;
                if (cr.BalanceAmount <= 0) crIndex++;
            }

            tx.Commit();
            return new BillRecoOperationResultDto
            {
                Success = true,
                Message = $"FIFO Auto-Tagging completed: Adjusted ₹{totalTagged:N2} across {pairsTagged} voucher pairs.",
                TaggedAmount = totalTagged,
                PairsCount = pairsTagged
            };
        }
        catch (Exception ex)
        {
            tx.Rollback();
            _logger.LogError(ex, "Error in AutoTagFifoAsync");
            return Fail("Failed to run FIFO auto-tagging: " + ex.Message);
        }
    }

    private static BillRecoOperationResultDto Fail(string message) => new() { Success = false, Message = message };

    private class BalanceRow { public decimal VD_AMOUNT { get; set; } public decimal TagAmount { get; set; } }
    private class OpeningRow { public decimal OpeningBalance { get; set; } public bool IsCredit { get; set; } public decimal TaggedOpening { get; set; } }
    private class LinkedRow
    {
        public string AccountCode { get; set; } = string.Empty;
        public string? LinkedType { get; set; }
        public int? LinkedNumber { get; set; }
        public int? LinkedSrNo { get; set; }
        public int? LinkedDataPeriod { get; set; }
        public decimal TagAmount { get; set; }
    }
}
