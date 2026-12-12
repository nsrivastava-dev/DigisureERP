using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Activities;

namespace DigisureERP.Application.Interfaces.Finance.Activities
{
    // == Party Transaction (Finance / Activities)
    public interface IPartyRepository
    {
        #region Methods

        Task<IEnumerable<Party>> GetAllAsync();
        Task<Party?> GetByIdAsync(int id);
        Task<CommonResponse> AddAsync(Party entity);
        Task<CommonResponse> UpdateAsync(Party entity);
        Task<CommonResponse> DeleteAsync(int id);

        #endregion
    }
}
