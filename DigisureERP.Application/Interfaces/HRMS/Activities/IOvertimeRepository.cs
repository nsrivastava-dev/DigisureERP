using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.HRMS.Activities;

namespace DigisureERP.Application.Interfaces.HRMS.Activities
{
    public interface IOvertimeRepository
    {
        Task<IEnumerable<Overtime>> GetAllAsync(int dataPeriod);
        Task<Overtime?> GetByIdAsync(int OtNumber, int dataPeriod);
        Task<int> GetNextNumberAsync(int dataPeriod);
        Task<List<CheckChildRecordsResultDto>> DeleteAsync(int OtNumber, int dataPeriod);
        Task<IEnumerable<HRMS_OvertimeEmployeeLookupDto>> GetEmployeeLookupAsync();
        Task<CommonResponse> AddAsync(Overtime entity);
        Task<CommonResponse> UpdateAsync(Overtime entity);
        Task<IEnumerable<HRMS_OvertimeEmployeeLookupDto>> GetApproverLookupAsync();
        Task<HashSet<string>> GetExistingEmployeeCodesAsync(
          IEnumerable<string> employeeCodes);
        Task<OvertimeImportDbResult> ImportOvertimeAsync(
            List<OvertimeImportDbRow> records,
            int financialYearId);
    }
}