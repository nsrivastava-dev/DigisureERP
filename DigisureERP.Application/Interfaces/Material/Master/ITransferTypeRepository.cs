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
    public interface ITransferTypeRepository
    {
        Task<IEnumerable<TransferType>> GetAllAsync();
        Task<TransferType?> GetByIdAsync(string id);
        Task<CommonResponse> AddAsync(TransferType entity);
        Task<CommonResponse> UpdateAsync(TransferType entity);
        Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id);
    }
}
