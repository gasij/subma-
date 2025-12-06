using subma.Domain.Models;

namespace subma.Services;

public interface IPlaceService
{
    Task<Place?> GetPlaceByIdAsync(Guid id);
    Task<IEnumerable<Place>> GetAllPlacesAsync();
    Task<Place> CreatePlaceAsync(Place place);
    Task UpdatePlaceAsync(Place place);
    Task DeletePlaceAsync(Guid id);
}

