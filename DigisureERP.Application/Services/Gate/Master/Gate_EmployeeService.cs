using DigisureERP.Application.DTOs.Gate.Master;
using DigisureERP.Application.Interfaces.Gate.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Gate.Master;

namespace DigisureERP.Application.Services.Gate.Master
{
    public class Gate_EmployeeService
    {
        private readonly Gate_IEmployeeRepository _repo;

        public Gate_EmployeeService(Gate_IEmployeeRepository repo)
        {
            _repo = repo;
        }

        #region GetAllAsync
        public async Task<IEnumerable<Gate_EmployeeDto>> GetAllAsync()
            => (await _repo.GetAllAsync()).Select(MapToDto);
        #endregion

        #region GetByIdAsync
        public async Task<Gate_EmployeeDto?> GetByIdAsync(string id)
        {
            var row = await _repo.GetByIdAsync(id);
            return row is null ? null : MapToDto(row);
        }
        #endregion

        #region CreateAsync
        public async Task<CommonResponse> CreateAsync(Gate_CreateEmployeeDto dto)
        {
            var res = new CommonResponse();

            try
            {
                var entity = new Gate_Employee
                {
                    EmployeeCode = dto.EmployeeCode,
                    EmployeeName = dto.EmployeeName,
                    Designation = dto.Designation,
                    Lock = dto.Lock,
                    WindowsUser = dto.WindowsUser
                };

                var result = await _repo.AddAsync(entity);

                if (result != null)
                {
                    res.Code = result.Code;
                    res.Success = result.Success;
                    res.Message = result.Message;
                }
            }
            catch (Exception ex)
            {
                res.Code = "999";
                res.Success = false;
                res.Message = ex.Message;
            }

            return res;
        }
        #endregion

        #region UpdateAsync
        public async Task<CommonResponse> UpdateAsync(
            string id,
            Gate_UpdateEmployeeDto dto)
        {
            var res = new CommonResponse();

            try
            {
                var entity = await _repo.GetByIdAsync(id)
                    ?? throw new InvalidOperationException("Employee not found.");

                entity.EmployeeCode= dto.EmployeeCode;
                entity.EmployeeName = dto.EmployeeName;
                entity.Designation = dto.Designation;
                entity.Lock = dto.Lock;
                entity.WindowsUser = dto.WindowsUser;

                var result = await _repo.UpdateAsync(entity);

                if (result != null)
                {
                    res.Code = result.Code;
                    res.Success = result.Success;
                    res.Message = result.Message;
                }
            }
            catch (Exception ex)
            {
                res.Code = "999";
                res.Success = false;
                res.Message = ex.Message;
            }

            return res;
        }
        #endregion

        #region DeleteAsync
        public async Task<CommonResponse> DeleteAsync(string id)
        {
            var res = new CommonResponse();

            try
            {
                var result = await _repo.DeleteAsync(id);

                if (result != null)
                {
                    res.Code = result.Code;
                    res.Success = result.Success;
                    res.Message = result.Message;
                }
            }
            catch (Exception ex)
            {
                res.Code = "999";
                res.Success = false;
                res.Message = ex.Message;
            }

            return res;
        }
        #endregion

        #region MapToDto
        private static Gate_EmployeeDto MapToDto(Gate_Employee e) => new()
        {
            EmployeeCode = e.EmployeeCode,
            EmployeeName = e.EmployeeName,
            Designation = e.Designation,
            Lock = e.Lock,
            WindowsUser = e.WindowsUser
        };
        #endregion
    }
}