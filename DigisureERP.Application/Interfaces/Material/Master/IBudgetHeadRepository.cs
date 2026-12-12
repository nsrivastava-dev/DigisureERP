using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Material.Master;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Application.Interfaces.Material.Master
{
    // == Added By Nitesh on 04.07.2026
    public interface IBudgetHeadRepository
    {
        Task<IEnumerable<BudgetHead>> GetAllAsync();
        Task<BudgetHead?> GetByIdAsync(int id);
        Task<CommonResponse> AddAsync(BudgetHead entity);
        Task<CommonResponse> UpdateAsync(BudgetHead entity);
        Task<List<CheckChildRecordsResultDto>> DeleteAsync(int id);
    }
}
