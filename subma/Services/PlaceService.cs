using subma.Data.Repositories;
using subma.Domain.Models;

namespace subma.Services;

public class PlaceService : IPlaceService
{
    private readonly IPlaceRepository _placeRepository;

    public PlaceService(IPlaceRepository placeRepository)
    {
        _placeRepository = placeRepository;
    }

    public async Task<Place?> GetPlaceByIdAsync(Guid id)
    {
        return await _placeRepository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<Place>> GetAllPlacesAsync()
    {
        return await _placeRepository.GetAllAsync();
    }

    public async Task<Place> CreatePlaceAsync(Place place)
    {
        if (string.IsNullOrWhiteSpace(place.Name))
        {
            throw new ArgumentException("Название пиццерии не может быть пустым");
        }

        if (place.Id == Guid.Empty)
        {
            place.Id = Guid.NewGuid();
        }

        return await _placeRepository.AddAsync(place);
    }

    public async Task UpdatePlaceAsync(Place place)
    {
        if (string.IsNullOrWhiteSpace(place.Name))
        {
            throw new ArgumentException("Название пиццерии не может быть пустым");
        }

        var existingPlace = await _placeRepository.GetByIdAsync(place.Id);
        if (existingPlace == null)
        {
            throw new ArgumentException($"Пиццерия с ID {place.Id} не найдена");
        }

        await _placeRepository.UpdateAsync(place);
    }

    public async Task DeletePlaceAsync(Guid id)
    {
        var place = await _placeRepository.GetByIdAsync(id);
        if (place == null)
        {
            throw new ArgumentException($"Пиццерия с ID {id} не найдена");
        }

        await _placeRepository.DeleteAsync(place);
    }
}

