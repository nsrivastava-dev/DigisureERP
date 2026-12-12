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
    public interface ILeaveSlipRepository
    {
        Task<IEnumerable<LeaveSlip>> GetAllAsync();
        Task<LeaveSlip?> GetByIdAsync(int LsNumber);
        Task<CommonResponse> AddAsync(LeaveSlip entity);
        Task<CommonResponse> UpdateAsync(LeaveSlip entity);
        Task<List<CheckChildRecordsResultDto>> DeleteAsync(int LsNumber);
    }
}
