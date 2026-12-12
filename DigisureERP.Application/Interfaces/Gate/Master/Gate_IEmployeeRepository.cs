using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Gate.Master;


namespace DigisureERP.Application.Interfaces.Gate.Master
{
    public interface Gate_IEmployeeRepository
    {
        Task<IEnumerable<Gate_Employee>> GetAllAsync();
        Task<Gate_Employee?> GetByIdAsync(string id);
        Task<CommonResponse> AddAsync(Gate_Employee entity);
        Task<CommonResponse> UpdateAsync(Gate_Employee entity);
        Task<CommonResponse> DeleteAsync(string id);

    }
}
