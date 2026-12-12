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
    public interface IEmployeeDetailsRepository
    {
        Task<IEnumerable<EmployeeDetails>> GetAllAsync();
        Task<EmployeeDetails?> GetByIdAsync(string EdCode, string EdSlHead);
        Task<CommonResponse> AddAsync(EmployeeDetails entity);
        Task<CommonResponse> UpdateAsync(EmployeeDetails entity);
        Task<List<CheckChildRecordsResultDto>> DeleteAsync(string EdCode, string EdSlHead);
    }
}
