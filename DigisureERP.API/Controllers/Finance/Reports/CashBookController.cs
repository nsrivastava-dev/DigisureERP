using DigisureERP.API.Authorization;
using DigisureERP.Application.DTOs.Finance.Reports;
using DigisureERP.Application.Services.Finance.Reports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.API.Controllers.Finance.Reports;

[ApiController]
[Route("api/Finance/Reports/CashBook")]
[Authorize]
//[HasPermission("MANAGE_FINANCE_CASH_BOOK")]
public class CashBookController : ControllerBase
{
    private readonly CashBookService _service;
    public CashBookController(CashBookService service) => _service = service;

    #region GetCashBook
    [HttpPost("GetCashBook")]
    //[RequiresPermission("MANAGE_FINANCE_CASH_BOOK", PermissionOp.View)]
    public async Task<IActionResult> GetCashBook([FromBody] CashBookRequestDto dto)
        => Ok(await _service.GetCashBookAsync(dto));
    #endregion

    #region GetCashBankBook
    [HttpPost("GetCashBankBook")]
    //[RequiresPermission("MANAGE_FINANCE_CASH_BANK_BOOK", PermissionOp.View)]
    public async Task<IActionResult> GetCashBankBook([FromBody] CashBankBookRequestDto dto)
        => Ok(await _service.GetCashBankBookAsync(dto));
    #endregion
}
