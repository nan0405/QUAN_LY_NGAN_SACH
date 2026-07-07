using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalBudgetApi.DTOs;
using PersonalBudgetApi.Interfaces;

namespace PersonalBudgetApi.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class TransactionsController : ControllerBase
{
    private readonly ITransactionService _transactionService;

    public TransactionsController(ITransactionService transactionService)
    {
        _transactionService = transactionService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
    {
        var userId = GetUserId();
        var result = await _transactionService.GetAllAsync(userId, fromDate, toDate);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var userId = GetUserId();
        var result = await _transactionService.GetByIdAsync(id, userId);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTransactionRequestDto request)
    {
        var userId = GetUserId();
        var result = await _transactionService.CreateAsync(userId, request);
        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTransactionRequestDto request)
    {
        var userId = GetUserId();
        var result = await _transactionService.UpdateAsync(id, userId, request);
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = GetUserId();
        var result = await _transactionService.DeleteAsync(id, userId);
        return Ok(result);
    }

    [HttpGet("income")]
    public async Task<IActionResult> GetIncome()
    {
        var userId = GetUserId();
        var result = await _transactionService.GetIncomeAsync(userId);
        return Ok(result);
    }

    [HttpGet("expense")]
    public async Task<IActionResult> GetExpense()
    {
        var userId = GetUserId();
        var result = await _transactionService.GetExpenseAsync(userId);
        return Ok(result);
    }

    [HttpGet("month")]
    public async Task<IActionResult> GetByMonth([FromQuery] int month, [FromQuery] int year)
    {
        var userId = GetUserId();
        var result = await _transactionService.GetByMonthAsync(userId, month, year);
        return Ok(result);
    }

    [HttpGet("year")]
    public async Task<IActionResult> GetByYear([FromQuery] int year)
    {
        var userId = GetUserId();
        var result = await _transactionService.GetByYearAsync(userId, year);
        return Ok(result);
    }

    private Guid GetUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.Parse(claim ?? Guid.Empty.ToString());
    }
}
