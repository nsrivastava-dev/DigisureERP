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
    public interface IOtherAdvanceRepository
    {
        Task<IEnumerable<OtherAdvance>> GetAllAsync();
        Task<OtherAdvance?> GetByIdAsync(string OaEmployee, byte OaType, short OaYear, string OaHead, int OaMonth);
        Task<CommonResponse> AddAsync(OtherAdvance entity);
        Task<CommonResponse> UpdateAsync(OtherAdvance entity);
        Task<List<CheckChildRecordsResultDto>> DeleteAsync(string OaEmployee, byte OaType, short OaYear, string OaHead, int OaMonth);
    }
}
