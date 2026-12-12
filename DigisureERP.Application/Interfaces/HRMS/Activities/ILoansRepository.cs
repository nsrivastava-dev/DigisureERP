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
    public interface ILoansRepository
    {
        Task<IEnumerable<Loans>> GetAllAsync();
        Task<Loans?> GetByIdAsync(int id);
        Task<CommonResponse> AddAsync(Loans entity);
        Task<CommonResponse> UpdateAsync(Loans entity);
        Task<List<CheckChildRecordsResultDto>> DeleteAsync(int id);
    }
}
