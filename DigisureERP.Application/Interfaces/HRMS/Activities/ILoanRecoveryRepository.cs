using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.HRMS.Activities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Application.Interfaces.HRMS.Activities
{
    public interface ILoanRecoveryRepository
    {
        Task<IEnumerable<LoanRecovery>> GetAllAsync();
        Task<LoanRecovery?> GetByIdAsync(int LrNumber, byte LrInstall);
        Task<CommonResponse> AddAsync(LoanRecovery entity);
        Task<CommonResponse> UpdateAsync(LoanRecovery entity);
        Task<List<CheckChildRecordsResultDto>> DeleteAsync(int LrNumber, byte LrInstall);
    }
}
