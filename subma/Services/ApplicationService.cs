using subma.Data.Repositories;
using subma.Domain.Models;

namespace subma.Services;

public class ApplicationService : IApplicationService
{
    private readonly IApplicationRepository _applicationRepository;

    public ApplicationService(IApplicationRepository applicationRepository)
    {
        _applicationRepository = applicationRepository;
    }

    public async Task<Application?> GetApplicationByIdAsync(Guid id)
    {
        return await _applicationRepository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<Application>> GetAllApplicationsAsync()
    {
        return await _applicationRepository.GetAllAsync();
    }

    public async Task<Application> CreateApplicationAsync(Application application)
    {
        if (string.IsNullOrWhiteSpace(application.Name))
        {
            throw new ArgumentException("Название приложения не может быть пустым");
        }

        if (application.Price < 0)
        {
            throw new ArgumentException("Цена не может быть отрицательной");
        }

        if (application.Id == Guid.Empty)
        {
            application.Id = Guid.NewGuid();
        }

        return await _applicationRepository.AddAsync(application);
    }

    public async Task UpdateApplicationAsync(Application application)
    {
        if (string.IsNullOrWhiteSpace(application.Name))
        {
            throw new ArgumentException("Название приложения не может быть пустым");
        }

        if (application.Price < 0)
        {
            throw new ArgumentException("Цена не может быть отрицательной");
        }

        var existingApplication = await _applicationRepository.GetByIdAsync(application.Id);
        if (existingApplication == null)
        {
            throw new ArgumentException($"Приложение с ID {application.Id} не найдено");
        }

        await _applicationRepository.UpdateAsync(application);
    }

    public async Task DeleteApplicationAsync(Guid id)
    {
        var application = await _applicationRepository.GetByIdAsync(id);
        if (application == null)
        {
            throw new ArgumentException($"Приложение с ID {id} не найдено");
        }

        await _applicationRepository.DeleteAsync(application);
    }
}

