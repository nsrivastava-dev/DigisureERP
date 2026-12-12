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
    public interface ILocationRepository
    {
        Task<IEnumerable<Location>> GetAllAsync();
        Task<Location?> GetByIdAsync(int id);
        Task<CommonResponse> AddAsync(Location entity);
        Task<CommonResponse> UpdateAsync(Location entity);
        Task<List<CheckChildRecordsResultDto>> DeleteAsync(int id);
    }
}
