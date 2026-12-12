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
    public interface ISubStoreRepository
    {
        Task<IEnumerable<SubStore>> GetAllAsync();
        Task<SubStore?> GetByIdAsync(int id);
        Task<CommonResponse> AddAsync(SubStore entity);
        Task<CommonResponse> UpdateAsync(SubStore entity);
        Task<List<CheckChildRecordsResultDto>> DeleteAsync(int id);
    }
}
