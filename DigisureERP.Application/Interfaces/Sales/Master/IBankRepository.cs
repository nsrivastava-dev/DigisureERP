using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Sales.Master;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Application.Interfaces.Sales.Master
{
    // == Added By Akash on 24.06.2026
    public interface IBankRepository
    {
        Task<IEnumerable<Bank>> GetAllAsync();
        Task<Bank?> GetByIdAsync(int id);
        Task<CommonResponse> AddAsync(Bank entity);
        Task<CommonResponse> UpdateAsync(Bank entity);
        Task<List<CheckChildRecordsResultDto>> DeleteAsync(int id);
    }
}
