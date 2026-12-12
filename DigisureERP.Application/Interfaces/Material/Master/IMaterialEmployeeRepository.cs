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
    public interface IMaterialEmployeeRepository
    {
        Task<IEnumerable<Material_Employee>> GetAllAsync();
        Task<Material_Employee?> GetByIdAsync(string id);
        Task<CommonResponse> AddAsync(Material_Employee entity);
        Task<CommonResponse> UpdateAsync(Material_Employee entity);
        Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id);
    }
}
