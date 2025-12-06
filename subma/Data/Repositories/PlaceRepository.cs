using subma.Data;
using subma.Domain.Models;

namespace subma.Data.Repositories;

public class PlaceRepository : Repository<Place>, IPlaceRepository
{
    public PlaceRepository(ApplicationDbContext context) : base(context)
    {
    }
}

