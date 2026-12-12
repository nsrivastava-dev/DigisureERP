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
    // == Added By Nitesh on 26.06.2026
    public interface IExpenseTypeRepository
    {
        Task<IEnumerable<ExpenseType>> GetAllAsync();
        Task<ExpenseType?> GetByIdAsync(string id);
        Task<CommonResponse> AddAsync(ExpenseType entity);
        Task<CommonResponse> UpdateAsync(ExpenseType entity);
        Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id);
    }
}
