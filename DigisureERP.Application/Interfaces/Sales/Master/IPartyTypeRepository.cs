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
    public interface IPartyTypeRepository
    {
        Task<IEnumerable<PartyType>> GetAllAsync();
        Task<PartyType?> GetByIdAsync(string id);
        Task<CommonResponse> AddAsync(PartyType entity);
        Task<CommonResponse> UpdateAsync(PartyType entity);
        Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id);
    }
}
