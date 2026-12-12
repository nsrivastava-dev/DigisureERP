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
    public interface IEmployeeLeaveRepository
    {
        Task<IEnumerable<EmployeeLeave>> GetAllAsync();
        Task<EmployeeLeave?> GetByIdAsync(string ElCode, string ElLhHead , short ElDataperiod);
        Task<CommonResponse> AddAsync(EmployeeLeave entity);
        Task<CommonResponse> UpdateAsync(EmployeeLeave entity);
        Task<List<CheckChildRecordsResultDto>> DeleteAsync(string ElCode, string ElLhHead, short ElDataperiod);
    }
}
