using Microsoft.AspNetCore.Mvc;
using subma.Services;

namespace subma.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvoiceGenerationController : ControllerBase
{
    private readonly IInvoiceGenerationService _invoiceGenerationService;
    private readonly ILogger<InvoiceGenerationController> _logger;

    public InvoiceGenerationController(
        IInvoiceGenerationService invoiceGenerationService,
        ILogger<InvoiceGenerationController> logger)
    {
        _invoiceGenerationService = invoiceGenerationService;
        _logger = logger;
    }

    /// <summary>
    /// Сформировать счета для всех пользователей за указанный месяц
    /// </summary>
    [HttpPost("generate/{year}/{month}")]
    public async Task<ActionResult> GenerateInvoicesForMonth(int year, int month)
    {
        if (month < 1 || month > 12)
        {
            return BadRequest(new { message = "Месяц должен быть от 1 до 12" });
        }

        try
        {
            var invoices = await _invoiceGenerationService.GenerateInvoicesForMonthAsync(year, month);
            return Ok(new { message = $"Сформировано счетов: {invoices.Count()}", invoices = invoices });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при формировании счетов за {Year}-{Month}", year, month);
            return StatusCode(500, new { message = "Внутренняя ошибка сервера" });
        }
    }

    /// <summary>
    /// Сформировать счет для конкретного пользователя за указанный месяц
    /// </summary>
    [HttpPost("generate/{userId}/{year}/{month}")]
    public async Task<ActionResult> GenerateInvoiceForUser(Guid userId, int year, int month)
    {
        if (month < 1 || month > 12)
        {
            return BadRequest(new { message = "Месяц должен быть от 1 до 12" });
        }

        try
        {
            var invoice = await _invoiceGenerationService.GenerateInvoiceForUserAsync(userId, year, month);
            if (invoice == null)
            {
                return Ok(new { message = "Нет начислений для формирования счета" });
            }
            return Ok(invoice);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при формировании счета для пользователя {UserId} за {Year}-{Month}", userId, year, month);
            return StatusCode(500, new { message = "Внутренняя ошибка сервера" });
        }
    }
}

