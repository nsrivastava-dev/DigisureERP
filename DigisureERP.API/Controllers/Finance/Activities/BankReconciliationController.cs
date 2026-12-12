using DigisureERP.API.Authorization;
using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Application.Services.Finance.Activities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.API.Controllers.Finance.Activities;

[ApiController]
[Route("api/Finance/Activities/BankReconciliation")]
//[HasPermission("MANAGE_FINANCE_BANK_STATEMENT")]
[Authorize]
public class BankReconciliationController : ControllerBase
{
    private readonly BankReconciliationService _service;
    public BankReconciliationController(BankReconciliationService service) => _service = service;

    #region AutoProcess
    [HttpPost("AutoProcess")]
    //[RequiresPermission("MANAGE_FINANCE_BANK_RECONCILIATION", PermissionOp.Edit)]
    public async Task<IActionResult> AutoProcess([FromBody] BankRecoAutoProcessDto dto)
        => Ok(await _service.AutoProcessAsync(dto));
    #endregion

    #region GetVouchers
    [HttpPost("GetVouchers")]
    //[RequiresPermission("MANAGE_FINANCE_BANK_RECONCILIATION", PermissionOp.View)]
    public async Task<IActionResult> GetVouchers([FromBody] BankRecoGetVouchersDto dto)
        => Ok(await _service.GetVouchersAsync(dto));
    #endregion

    #region GetBankStatements
    [HttpPost("GetBankStatements")]
    //[RequiresPermission("MANAGE_FINANCE_BANK_RECONCILIATION", PermissionOp.View)]
    public async Task<IActionResult> GetBankStatements([FromBody] BankRecoGetBankStatementsDto dto)
        => Ok(await _service.GetBankStatementsAsync(dto));
    #endregion

    #region ManualTag
    [HttpPost("ManualTag")]
    //[RequiresPermission("MANAGE_FINANCE_BANK_RECONCILIATION", PermissionOp.Edit)]
    public async Task<IActionResult> ManualTag([FromBody] BankRecoManualTagDto dto)
        => Ok(await _service.ManualTagAsync(dto));
    #endregion

    #region GetStatement
    [HttpPost("GetStatement")]
    //[RequiresPermission("MANAGE_FINANCE_BANK_RECO_STATEMENT", PermissionOp.View)]
    public async Task<IActionResult> GetStatement([FromBody] BankRecoStatementDto dto)
        => Ok(await _service.GetStatementAsync(dto));
    #endregion
}
