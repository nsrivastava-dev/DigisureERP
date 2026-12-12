using DigisureERP.Domain.Entities.Finance.Master;
using DigisureERP.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DigisureERP.Application.DTOs;

namespace DigisureERP.Application.Interfaces.Finance.Master
{
    // == Added By Jaya on 09.07.2026
    public interface IAccountTypeRepository
    {
        Task<IEnumerable<AccountType>> GetAllAsync();
        Task<AccountType?> GetByIdAsync(short id);
        Task<CommonResponse> AddAsync(AccountType entity);
        Task<CommonResponse> UpdateAsync(AccountType entity);
        Task<List<CheckChildRecordsResultDto>> DeleteAsync(short id);
    }
}
