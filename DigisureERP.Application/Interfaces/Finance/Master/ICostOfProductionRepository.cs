using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Master;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Application.Interfaces.Finance.Master
{
    // == Added By Jaya on 09.07.2026
    public interface ICostOfProductionRepository
    {
        #region Methods

        Task<IEnumerable<CostOfProduction>> GetAllAsync();
        Task<CostOfProduction?> GetByIdAsync(short id);
        Task<CommonResponse> AddAsync(CostOfProduction entity);
        Task<CommonResponse> UpdateAsync(CostOfProduction entity);
        Task<List<CheckChildRecordsResultDto>> DeleteAsync(short id);

        #endregion
    }
}
