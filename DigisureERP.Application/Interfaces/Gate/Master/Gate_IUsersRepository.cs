using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Gate.Master;


namespace DigisureERP.Application.Interfaces.Gate.Master
{
    public interface Gate_IUsersRepository
    {
        Task<IEnumerable<Gate_Users>> GetAllAsync();
        Task<Gate_Users?> GetByIdAsync(string id);
        Task<CommonResponse> AddAsync(Gate_Users entity);
        Task<CommonResponse> UpdateAsync(Gate_Users entity);
        Task<CommonResponse> DeleteAsync(string id);

    }
}
