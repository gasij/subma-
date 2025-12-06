using Microsoft.AspNetCore.Mvc;
using subma.Domain.Models;
using subma.Services;

namespace subma.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlacesController : ControllerBase
{
    private readonly IPlaceService _placeService;
    private readonly ILogger<PlacesController> _logger;

    public PlacesController(IPlaceService placeService, ILogger<PlacesController> logger)
    {
        _placeService = placeService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Place>>> GetAllPlaces()
    {
        try
        {
            var places = await _placeService.GetAllPlacesAsync();
            return Ok(places);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении списка пиццерий");
            return StatusCode(500, "Внутренняя ошибка сервера");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Place>> GetPlace(Guid id)
    {
        try
        {
            var place = await _placeService.GetPlaceByIdAsync(id);
            if (place == null)
            {
                return NotFound($"Пиццерия с ID {id} не найдена");
            }
            return Ok(place);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении пиццерии {PlaceId}", id);
            return StatusCode(500, "Внутренняя ошибка сервера");
        }
    }

    [HttpPost]
    public async Task<ActionResult<Place>> CreatePlace([FromBody] Place place)
    {
        try
        {
            var createdPlace = await _placeService.CreatePlaceAsync(place);
            return CreatedAtAction(nameof(GetPlace), new { id = createdPlace.Id }, createdPlace);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при создании пиццерии");
            return StatusCode(500, "Внутренняя ошибка сервера");
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePlace(Guid id, [FromBody] Place place)
    {
        try
        {
            if (id != place.Id)
            {
                return BadRequest("ID в URL не совпадает с ID в теле запроса");
            }

            await _placeService.UpdatePlaceAsync(place);
            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при обновлении пиццерии {PlaceId}", id);
            return StatusCode(500, "Внутренняя ошибка сервера");
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePlace(Guid id)
    {
        try
        {
            await _placeService.DeletePlaceAsync(id);
            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при удалении пиццерии {PlaceId}", id);
            return StatusCode(500, "Внутренняя ошибка сервера");
        }
    }
}

