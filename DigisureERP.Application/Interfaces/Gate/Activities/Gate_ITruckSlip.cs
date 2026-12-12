using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Gate.Activities;

namespace DigisureERP.Application.Interfaces.Gate.Activities
{
    public interface Gate_ITruckSlipRepository
    {
        Task<IEnumerable<Gate_TruckSlip>> GetAllAsync();


        Task<Gate_TruckSlip?> GetByIdAsync(int id);

        Task<CommonResponse> AddAsync(Gate_TruckSlip entity);

        Task<CommonResponse> UpdateAsync(Gate_TruckSlip entity);

        Task<CommonResponse> DeleteAsync(int id);
    }
    public interface Gate_ITruckSlipDetailRepository
    {
        Task<IEnumerable<Gate_TruckSlipDetail>> GetAllAsync();
        Task<Gate_TruckSlipDetail?> GetByIdAsync(int slipNumber, int serialNumber);
        Task<CommonResponse> AddAsync(Gate_TruckSlipDetail entity);
        Task<CommonResponse> UpdateAsync(Gate_TruckSlipDetail entity);
        Task<CommonResponse> DeleteAsync(int slipNumber, int serialNumber);


    }

}
