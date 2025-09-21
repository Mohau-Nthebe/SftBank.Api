namespace SftBank.Api.Controllers;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; 
using SftBank.Api.Contracts;
using SftBank.Api.Errors;
using SftBank.Api.Services;

[ApiController]
[Route("bank")]
public sealed class BankAccountController : ControllerBase
{
    private readonly IWithdrawalService _service;

    public BankAccountController(IWithdrawalService service) => _service = service;


    [HttpPost("withdraw")]
    public async Task<ActionResult<WithdrawResponse>> Withdraw(
        [FromBody] WithdrawRequest request,
        CancellationToken ct)
    {
        if (request is null) return BadRequest(new WithdrawResponse("Invalid request."));
        if (request.AccountId <= 0) return BadRequest(new WithdrawResponse("AccountId must be positive."));
        if (request.Amount <= 0m) return BadRequest(new WithdrawResponse("Amount must be positive."));

        try
        {
            await _service.WithdrawAsync(request.AccountId, request.Amount, ct);
            return Ok(new WithdrawResponse("Withdrawal successful"));
        }
        catch (NotFoundException ex)
        {
            return NotFound(new WithdrawResponse(ex.Message));
        }
        catch (InsufficientFundsException ex)
        {
            return BadRequest(new WithdrawResponse(ex.Message));
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict(new WithdrawResponse("Concurrent update detected. Please retry."));
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return BadRequest(new WithdrawResponse(ex.Message));
        }
        catch (Exception)
        {
            return StatusCode(500, new WithdrawResponse("Withdrawal failed"));
        }
    }
}
