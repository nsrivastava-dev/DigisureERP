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
    // == Added By Nitesh on 06.07.2026
    public interface IParameterRepository
    {
        Task<IEnumerable<Parameter>> GetAllAsync();
        Task<Parameter?> GetByIdAsync(int id);
        Task<CommonResponse> AddAsync(Parameter entity);
        Task<CommonResponse> UpdateAsync(Parameter entity);
        Task<List<CheckChildRecordsResultDto>> DeleteAsync(int id);
    }
}
