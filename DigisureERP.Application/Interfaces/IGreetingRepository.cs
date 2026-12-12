using DigisureERP.Domain.Entities;

namespace DigisureERP.Application.Interfaces;

public interface IGreetingRepository
{
    Task<IEnumerable<Greeting>> GetAllAsync();
    Task<Greeting?> GetByIdAsync(int id);
    Task<int> AddAsync(Greeting entity);
}
