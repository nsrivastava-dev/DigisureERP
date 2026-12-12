using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Gate.Activities;

namespace DigisureERP.Application.Interfaces.Gate.Activities
{
    public interface Gate_IVisitorRepository
    {
        Task<IEnumerable<Gate_Visitor>> GetAllAsync();


    Task<Gate_Visitor?> GetByIdAsync(decimal id);

        Task<CommonResponse> AddAsync(Gate_Visitor entity);

        Task<CommonResponse> UpdateAsync(Gate_Visitor entity);

        Task<CommonResponse> DeleteAsync(decimal id);
    }


}
