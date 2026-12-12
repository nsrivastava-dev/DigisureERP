using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Activities;
using DigisureERP.Application.DTOs.Material.Master;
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
    public class EmployeeDetailsService
    {
        private readonly IEmployeeDetailsRepository _repo;
        public EmployeeDetailsService(IEmployeeDetailsRepository repo) => _repo = repo;

        #region GetExportDataAsync

        public async Task<List<HRMS_EmpDetailsExportRow>> GetExportDataAsync()
        {
            var data = await _repo.GetAllAsync();

            return data.Select(x => new HRMS_EmpDetailsExportRow
            {
                EdCode = x.EdCode,
                EdSlHead = x.EdSlHead,
                EdPercent = x.EdPercent,
                EdAmount = x.EdAmount,
                EdOfSeasonAmount = x.EdOfSeasonAmount,
                EdLock = x.EdLock
            }).ToList();
        }

        #endregion

        #region GetAllEmployeeDetailsAsync
        public async Task<IEnumerable<HRMS_EmpDetailsDto>> GetAllAsync()
        {
            var res = await _repo.GetAllAsync();
            return res.Select(MapToDto);
        }
        #endregion


        #region GetByIdEmployeeDetailsAsync
        public async Task<HRMS_EmpDetailsDto?> GetByIdAsync(string edCode, string edSlHead)
        {
            try
            {
                var row = await _repo.GetByIdAsync(edCode, edSlHead);
                return row is null ? null : MapToDto(row);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion


        #region CreateEmployeeDetailsAsync

        public async Task<CommonResponse> CreateAsync(HRMS_CreateEmpDetailsDto dto)
        {
            var response = new CommonResponse();
            try
            {
                var entity = new EmployeeDetails
                {
                    EdCode = dto.EdCode,
                    EdSlHead = dto.EdSlHead,
                    EdPercent = dto.EdPercent,
                    EdAmount = dto.EdAmount,
                    EdOfSeasonAmount = dto.EdOfSeasonAmount,
                    EdLock = dto.EdLock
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


        #region UpdateHRMSEmployeeDetails

        public async Task<CommonResponse> UpdateAsync(string edCode, string edSlHead, HRMS_UpdateEmpDetailsDto dto)
        {
            var response = new CommonResponse();
            try
            {
                var entity = await _repo.GetByIdAsync(edCode, edSlHead);

                if (entity == null)
                {
                    throw new InvalidOperationException("Employee details not found.");
                }
                entity.EdPercent = dto.EdPercent;
                entity.EdAmount = dto.EdAmount;
                entity.EdOfSeasonAmount = dto.EdOfSeasonAmount;
                entity.EdLock = dto.EdLock;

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


        #region DeleteHRMSEmployeeDetails

        public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(string edCode, string edSlHead)
        {
            try
            {
                var resData = await _repo.DeleteAsync(edCode, edSlHead);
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
        private static HRMS_EmpDetailsDto MapToDto(EmployeeDetails e) => new()
        {
            EdCode = e.EdCode,
            EdSlHead = e.EdSlHead,
            EdPercent = e.EdPercent,
            EdAmount = e.EdAmount,
            EdOfSeasonAmount = e.EdOfSeasonAmount,
            EdLock = e.EdLock
        };

        #endregion
    }
}
