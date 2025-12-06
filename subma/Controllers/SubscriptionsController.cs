using Microsoft.AspNetCore.Mvc;
using subma.Domain.Models;
using subma.Services;

namespace subma.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SubscriptionsController : ControllerBase
{
    private readonly ISubscriptionService _subscriptionService;
    private readonly ILogger<SubscriptionsController> _logger;

    public SubscriptionsController(ISubscriptionService subscriptionService, ILogger<SubscriptionsController> logger)
    {
        _subscriptionService = subscriptionService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Subscription>>> GetAllSubscriptions()
    {
        try
        {
            var subscriptions = await _subscriptionService.GetAllSubscriptionsAsync();
            return Ok(subscriptions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении списка подписок");
            return StatusCode(500, "Внутренняя ошибка сервера");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Subscription>> GetSubscription(Guid id)
    {
        try
        {
            var subscription = await _subscriptionService.GetSubscriptionByIdAsync(id);
            if (subscription == null)
            {
                return NotFound($"Подписка с ID {id} не найдена");
            }
            return Ok(subscription);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении подписки {SubscriptionId}", id);
            return StatusCode(500, "Внутренняя ошибка сервера");
        }
    }

    [HttpGet("user/{userId}")]
    public async Task<ActionResult<IEnumerable<Subscription>>> GetSubscriptionsByUser(Guid userId)
    {
        try
        {
            var subscriptions = await _subscriptionService.GetSubscriptionsByUserIdAsync(userId);
            return Ok(subscriptions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении подписок пользователя {UserId}", userId);
            return StatusCode(500, "Внутренняя ошибка сервера");
        }
    }

    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<Subscription>>> GetActiveSubscriptions()
    {
        try
        {
            var subscriptions = await _subscriptionService.GetActiveSubscriptionsAsync();
            return Ok(subscriptions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении активных подписок");
            return StatusCode(500, "Внутренняя ошибка сервера");
        }
    }

    [HttpPost]
    public async Task<ActionResult<Subscription>> CreateSubscription([FromBody] Subscription subscription)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .SelectMany(x => x.Value!.Errors.Select(e => $"{x.Key}: {e.ErrorMessage}"))
                .ToList();
            return BadRequest(new { message = "Ошибка валидации", errors = errors });
        }

        try
        {
            // Если ID не указан, сервис сгенерирует его сам
            if (subscription.Id == Guid.Empty)
            {
                subscription.Id = Guid.NewGuid();
            }

            var createdSubscription = await _subscriptionService.CreateSubscriptionAsync(subscription);
            return CreatedAtAction(nameof(GetSubscription), new { id = createdSubscription.Id }, createdSubscription);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при создании подписки");
            return StatusCode(500, new { message = "Внутренняя ошибка сервера" });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateSubscription(Guid id, [FromBody] Subscription subscription)
    {
        try
        {
            if (id != subscription.Id)
            {
                return BadRequest("ID в URL не совпадает с ID в теле запроса");
            }

            await _subscriptionService.UpdateSubscriptionAsync(subscription);
            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при обновлении подписки {SubscriptionId}", id);
            return StatusCode(500, "Внутренняя ошибка сервера");
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSubscription(Guid id)
    {
        try
        {
            await _subscriptionService.DeleteSubscriptionAsync(id);
            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при удалении подписки {SubscriptionId}", id);
            return StatusCode(500, "Внутренняя ошибка сервера");
        }
    }

    /// <summary>
    /// Приостановить подписку
    /// </summary>
    [HttpPost("{id}/pause")]
    public async Task<ActionResult<Subscription>> PauseSubscription(Guid id)
    {
        try
        {
            var subscription = await _subscriptionService.PauseSubscriptionAsync(id);
            return Ok(subscription);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при приостановке подписки {SubscriptionId}", id);
            return StatusCode(500, new { message = "Внутренняя ошибка сервера" });
        }
    }

    /// <summary>
    /// Возобновить подписку
    /// </summary>
    [HttpPost("{id}/resume")]
    public async Task<ActionResult<Subscription>> ResumeSubscription(Guid id)
    {
        try
        {
            var subscription = await _subscriptionService.ResumeSubscriptionAsync(id);
            return Ok(subscription);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при возобновлении подписки {SubscriptionId}", id);
            return StatusCode(500, new { message = "Внутренняя ошибка сервера" });
        }
    }
}

