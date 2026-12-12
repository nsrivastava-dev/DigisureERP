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
    public interface IOutDutyRepository
    {
        Task<IEnumerable<OutDuty>> GetAllAsync();
        Task<OutDuty?> GetByIdAsync(int OdNumber);
        Task<CommonResponse> AddAsync(OutDuty entity);
        Task<CommonResponse> UpdateAsync(OutDuty entity);
        Task<List<CheckChildRecordsResultDto>> DeleteAsync(int OdNumber);
    }
}
