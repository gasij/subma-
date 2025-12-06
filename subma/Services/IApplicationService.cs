using subma.Domain.Models;

namespace subma.Services;

public interface IApplicationService
{
    Task<Application?> GetApplicationByIdAsync(Guid id);
    Task<IEnumerable<Application>> GetAllApplicationsAsync();
    Task<Application> CreateApplicationAsync(Application application);
    Task UpdateApplicationAsync(Application application);
    Task DeleteApplicationAsync(Guid id);
}

