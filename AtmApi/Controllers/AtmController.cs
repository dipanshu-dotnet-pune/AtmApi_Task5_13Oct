using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

[ApiController]
[Route("api/atm")]
public class ATMController : ControllerBase
{
    private readonly DepositService _depositService;
    private readonly WithdrawService _withdrawService;
    private readonly BalanceService _balanceService;
    private readonly MiniStatementService _miniStatementService;

    public ATMController(
        DepositService depositService,
        WithdrawService withdrawService,
        BalanceService balanceService,
        MiniStatementService miniStatementService)
    {
        _depositService = depositService;
        _withdrawService = withdrawService;
        _balanceService = balanceService;
        _miniStatementService = miniStatementService;
    }

    [HttpPost("deposit")]
    public async Task<IActionResult> Deposit([FromBody] TransactionRequest request)
    {
        var result = await _depositService.DepositAsync(request.AccountNumber, request.Amount);

        if (!result.success)
            return BadRequest(new { message = result.message });

        return Ok(new { message = result.message, newBalance = result.newBalance });
    }

    [HttpPost("withdraw")]
    public async Task<IActionResult> Withdraw([FromBody] TransactionRequest request)
    {
        var result = await _withdrawService.WithdrawAsync(request.AccountNumber, request.Amount);

        if (!result.success)
            return BadRequest(new { message = result.message });

        return Ok(new { message = result.message, remainingBalance = result.remainingBalance });
    }

    [HttpGet("balance/{accountNumber}")]
    public async Task<IActionResult> GetBalance(string accountNumber)
    {
        var result = await _balanceService.GetBalanceAsync(accountNumber);

        if (!result.success)
            return NotFound(new { message = result.message });

        return Ok(new { accountNumber = accountNumber, balance = result.balance });
    }

    [HttpGet("ministatement/{accountNumber}")]
    public async Task<IActionResult> GetMiniStatement(string accountNumber)
    {
        var result = await _miniStatementService.GetMiniStatementAsync(accountNumber);

        if (!result.success)
            return NotFound(new { message = result.message });

        return Ok(result.transactions);
    }
}

public class TransactionRequest
{
    public string AccountNumber { get; set; }
    public decimal Amount { get; set; }
}
