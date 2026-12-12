using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Activities;
using DigisureERP.Application.Interfaces.HRMS.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.HRMS.Activities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Application.Services.HRMS.Activities
{
    public class EmployeeLeaveService
    {

        private readonly IEmployeeLeaveRepository _repo;
        public EmployeeLeaveService(IEmployeeLeaveRepository repo) => _repo = repo;


        #region GetExportDataAsync
        public async Task<List<HRMS_EmployeeLeaveExportRow>> GetExportDataAsync()
        {
            var data = await _repo.GetAllAsync();
            return data.Select(x => new HRMS_EmployeeLeaveExportRow
            {
                ElCode = x.ElCode,
                ElLhHead = x.ElLhHead,
                ElDataperiod = x.ElDataperiod,
                ElOpening = x.ElOpening,
                ElUsed = x.ElUsed,
                ElEncashed = x.ElEncashed,
                ElLapsed = x.ElLapsed
            }).ToList();
        }

        #endregion

        #region  getAllAsync
        public async Task<IEnumerable<HRMS_EmployeeLeaveDtos>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);

        #endregion

        #region GetByIdAsync
        public async Task<HRMS_EmployeeLeaveDtos?> GetByIdAsync(string ElCode, string ElLhHead, short ElDataperiod)
        {
            var row = await _repo.GetByIdAsync(ElCode, ElLhHead , ElDataperiod);

            if (row == null)
                return null;

            return MapToDto(row);
        }
        #endregion

        #region Create HRMSEmployeeLeave

        public async Task<CommonResponse> AddAsync(HRMS_CreateEmployeeLeaveDtos dto)
        {
            var response = new CommonResponse();
            try
            {
                var entity = new EmployeeLeave
                {

                    ElCode = dto.ElCode,
                    ElLhHead = dto.ElLhHead,
                    ElDataperiod = dto.ElDataperiod,
                    ElOpening = dto.ElOpening,
                    ElUsed = dto.ElUsed,
                    ElEncashed = dto.ElEncashed,
                    ElLapsed = dto.ElLapsed,
                };
                var resData = await _repo.AddAsync(entity);
                if (resData != null)
                {
                    response = resData;
                }
            }
            catch (Exception ex)
            {
                response.Code = "999";
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;

        }

        #endregion

        #region UpdateHRMSEmployeeAccounts

        public async Task<CommonResponse> UpdateAsync(string ElCode, string ElLhHead, short ElDataperiod, HRMS_UpdateEmployeeLeaveDtos dto)
        {
            var response = new CommonResponse();

            try
            {
                var entity = await _repo.GetByIdAsync(ElCode, ElLhHead, ElDataperiod);

                if (entity == null)
                {
                    throw new InvalidOperationException("Employee Leave not found.");
                }
                    entity.ElOpening = dto.ElOpening;
                    entity.ElUsed = dto.ElUsed;
                    entity.ElEncashed = dto.ElEncashed;
                    entity.ElLapsed = dto.ElLapsed;

                var resData = await _repo.UpdateAsync(entity);

                if (resData != null)
                {
                    response.Code = resData.Code;
                    response.Success = resData.Success;
                    response.Message = resData.Message;
                }
            }
            catch (Exception ex)
            {
                response.Code = "999";
                response.Success = false;
                response.Message = ex.Message;
            }

            return response;
        }

        #endregion

        #region DeleteHRMSEmployeeAccounts

        public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(string ElCode, string ElLhHead, short ElDataperiod)
        {
            try
            {
                var resData = await _repo.DeleteAsync(ElCode, ElLhHead, ElDataperiod);
                if (resData != null && resData.Any())
                {
                    return resData;
                }
                return new List<CheckChildRecordsResultDto>
         {
            new CheckChildRecordsResultDto
            {
                Code = "999",
                Success = false,
                Message = "No response received from repository.",
                CanDelete = false
            }
        };
            }
            catch (Exception ex)
            {
                return new List<CheckChildRecordsResultDto>
        {
            new CheckChildRecordsResultDto
            {
                Code = "999",
                Success = false,
                Message = ex.Message,
                CanDelete = false
            }
        };
            }
        }

        #endregion

        #region MapToDto
        private static HRMS_EmployeeLeaveDtos MapToDto(EmployeeLeave e) => new()
        {
            ElCode = e.ElCode,
            ElLhHead = e.ElLhHead,
            ElDataperiod = e.ElDataperiod,
            ElOpening = e.ElOpening,
            ElUsed = e.ElUsed,
            ElEncashed = e.ElEncashed,
            ElLapsed = e.ElLapsed,
        };

        #endregion


    }
}
