using Microsoft.AspNetCore.Mvc;
using subma.Domain.Models;
using subma.Services;

namespace subma.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvoicesController : ControllerBase
{
    private readonly IInvoiceService _invoiceService;
    private readonly ILogger<InvoicesController> _logger;

    public InvoicesController(IInvoiceService invoiceService, ILogger<InvoicesController> logger)
    {
        _invoiceService = invoiceService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Invoice>>> GetAllInvoices()
    {
        try
        {
            var invoices = await _invoiceService.GetAllInvoicesAsync();
            return Ok(invoices);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении списка счетов");
            return StatusCode(500, "Внутренняя ошибка сервера");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Invoice>> GetInvoice(Guid id)
    {
        try
        {
            var invoice = await _invoiceService.GetInvoiceByIdAsync(id);
            if (invoice == null)
            {
                return NotFound($"Счет с ID {id} не найден");
            }
            return Ok(invoice);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении счета {InvoiceId}", id);
            return StatusCode(500, "Внутренняя ошибка сервера");
        }
    }

    [HttpGet("{id}/with-items")]
    public async Task<ActionResult<Invoice>> GetInvoiceWithItems(Guid id)
    {
        try
        {
            var invoice = await _invoiceService.GetInvoiceWithItemsAsync(id);
            if (invoice == null)
            {
                return NotFound($"Счет с ID {id} не найден");
            }
            return Ok(invoice);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении счета с элементами {InvoiceId}", id);
            return StatusCode(500, "Внутренняя ошибка сервера");
        }
    }

    [HttpGet("user/{userId}")]
    public async Task<ActionResult<IEnumerable<Invoice>>> GetInvoicesByUser(Guid userId)
    {
        try
        {
            var invoices = await _invoiceService.GetInvoicesByUserIdAsync(userId);
            return Ok(invoices);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении счетов пользователя {UserId}", userId);
            return StatusCode(500, "Внутренняя ошибка сервера");
        }
    }

    [HttpPost]
    public async Task<ActionResult<Invoice>> CreateInvoice([FromBody] Invoice invoice)
    {
        try
        {
            var createdInvoice = await _invoiceService.CreateInvoiceAsync(invoice);
            return CreatedAtAction(nameof(GetInvoice), new { id = createdInvoice.Id }, createdInvoice);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при создании счета");
            return StatusCode(500, "Внутренняя ошибка сервера");
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateInvoice(Guid id, [FromBody] Invoice invoice)
    {
        try
        {
            if (id != invoice.Id)
            {
                return BadRequest("ID в URL не совпадает с ID в теле запроса");
            }

            await _invoiceService.UpdateInvoiceAsync(invoice);
            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при обновлении счета {InvoiceId}", id);
            return StatusCode(500, "Внутренняя ошибка сервера");
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteInvoice(Guid id)
    {
        try
        {
            await _invoiceService.DeleteInvoiceAsync(id);
            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при удалении счета {InvoiceId}", id);
            return StatusCode(500, "Внутренняя ошибка сервера");
        }
    }
}

