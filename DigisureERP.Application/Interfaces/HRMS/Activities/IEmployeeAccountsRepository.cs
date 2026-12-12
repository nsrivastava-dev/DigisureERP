using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.HRMS.Activities;
using DigisureERP.Domain.Entities.HRMS.Master;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Application.Interfaces.HRMS.Activities
{
    public interface IEmployeeAccountsRepository
    {
        Task<IEnumerable<EmployeeAccounts>> GetAllAsync();
        Task<EmployeeAccounts?> GetByIdAsync(string EaCode, byte EaSrNo);
        Task<CommonResponse> AddAsync(EmployeeAccounts entity);
        Task<CommonResponse> UpdateAsync(EmployeeAccounts entity);
        Task<List<CheckChildRecordsResultDto>> DeleteAsync(string EaCode, byte EaSrNo);
    }
}
