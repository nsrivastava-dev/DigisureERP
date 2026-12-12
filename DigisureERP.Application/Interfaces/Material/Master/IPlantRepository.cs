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
    // == Added By Nitesh on 24.06.2026
    public interface IPlantRepository
    {
        Task<IEnumerable<Plant>> GetAllAsync();
        Task<Plant?> GetByIdAsync(int id);
        Task<CommonResponse> AddAsync(Plant entity);
        Task<CommonResponse> UpdateAsync(Plant entity);
        Task<List<CheckChildRecordsResultDto>> DeleteAsync(int id);
    }
}
