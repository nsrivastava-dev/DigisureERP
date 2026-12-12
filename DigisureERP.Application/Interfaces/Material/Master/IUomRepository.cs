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
    // == Added By Nitesh on 27.06.2026
    public interface IUomRepository
    {
        Task<IEnumerable<Uom>> GetAllAsync();
        Task<Uom?> GetByIdAsync(string id);
        Task<CommonResponse> AddAsync(Uom entity);
        Task<CommonResponse> UpdateAsync(Uom entity);
        Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id);
    }
}
