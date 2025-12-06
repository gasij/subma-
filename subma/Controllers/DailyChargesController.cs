using Microsoft.AspNetCore.Mvc;
using subma.Services;

namespace subma.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DailyChargesController : ControllerBase
{
    private readonly IDailyChargeService _dailyChargeService;
    private readonly ILogger<DailyChargesController> _logger;

    public DailyChargesController(IDailyChargeService dailyChargeService, ILogger<DailyChargesController> logger)
    {
        _dailyChargeService = dailyChargeService;
        _logger = logger;
    }

    /// <summary>
    /// Обработать ежедневные начисления для всех активных подписок
    /// Вызывается ежедневно (например, через cron job)
    /// </summary>
    [HttpPost("process")]
    public async Task<IActionResult> ProcessDailyCharges()
    {
        try
        {
            await _dailyChargeService.ProcessDailyChargesAsync();
            return Ok(new { message = "Ежедневные начисления обработаны успешно" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при обработке ежедневных начислений");
            return StatusCode(500, new { message = "Внутренняя ошибка сервера" });
        }
    }
}

