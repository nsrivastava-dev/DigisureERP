using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Activities;
using DigisureERP.Application.Interfaces.HRMS.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.HRMS.Activities;
using DigisureERP.Domain.Entities.HRMS.Master;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Application.Services.HRMS.Activities
{
    public class LeaveSlipService
    {
        private readonly ILeaveSlipRepository _repo;
        public LeaveSlipService(ILeaveSlipRepository repo) => _repo = repo;



        #region GetExportDataAsync
        public async Task<List<HRMS_LeaveSlipExportRowDtos>> GetExportDataAsync()
        {
            var data = await _repo.GetAllAsync();
            return data.Select(x => new HRMS_LeaveSlipExportRowDtos
            {
                LsNumber = x.LsNumber,
                LsLhCode = x.LsLhCode,
                LsEmployee = x.LsEmployee,
                LsStartDate = x.LsStartDate,
                LsDuration = x.LsDuration,
                LsApprover = x.LsApprover,
                LsExcess = x.LsExcess,
                LsFsHalf = x.LsFsHalf,
                LsCancel = x.LsCancel,
                LsLeaveAsAbsent = x.LsLeaveAsAbsent
            }).ToList();
        }

        #endregion


        #region GetAll Leave Slip
        public async Task<IEnumerable<HRMS_LeaveSlipDtos>> GetAllAsync()
        {
            var res = await _repo.GetAllAsync();
            return res.Select(MapToDto);
        }
        #endregion


        #region GetByIdLeaveSlipAsync
        public async Task<HRMS_LeaveSlipDtos?> GetByIdAsync(int LsNumber)
        {
            try
            {
                var row = await _repo.GetByIdAsync(LsNumber);
                return row is null ? null : MapToDto(row);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion


        #region CreateHRMSLeaveSlip

        public async Task<CommonResponse> AddAsync(HRMS_CreateLeaveSlipDtos dto)
        {
            var response = new CommonResponse();
            try
            {
                var entity = new LeaveSlip
                {

                    LsNumber = dto.LsNumber,
                    LsLhCode = dto.LsLhCode,
                    LsEmployee = dto.LsEmployee,
                    LsStartDate = dto.LsStartDate,
                    LsDuration = dto.LsDuration,
                    LsApprover = dto.LsApprover,
                    LsExcess = dto.LsExcess,
                    LsFsHalf = dto.LsFsHalf,
                    LsCancel = dto.LsCancel,
                    LsLeaveAsAbsent = dto.LsLeaveAsAbsent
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

        public async Task<CommonResponse> UpdateAsync(int LsNumber, HRMS_UpdateLeaveSlipDtos dto)
        {
            var response = new CommonResponse();
            try
            {
                var entity = await _repo.GetByIdAsync(LsNumber);

                if (entity == null)
                {
                    throw new InvalidOperationException("Leave Slip not found.");
                }
                  entity.LsLhCode = dto.LsLhCode;
                  entity.LsEmployee = dto.LsEmployee;
                  entity.LsStartDate = dto.LsStartDate;
                  entity.LsDuration = dto.LsDuration;
                  entity.LsApprover = dto.LsApprover;
                  entity.LsExcess = dto.LsExcess;
                  entity.LsFsHalf = dto.LsFsHalf;
                  entity.LsCancel = dto.LsCancel;
                  entity.LsLeaveAsAbsent = dto.LsLeaveAsAbsent;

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

        public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(int LsNumber)
        {
            try
            {
                var resData = await _repo.DeleteAsync(LsNumber);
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
        private static HRMS_LeaveSlipDtos MapToDto(LeaveSlip
            e) => new()
            {
                LsNumber = e.LsNumber,
                LsLhCode = e.LsLhCode,
                LsEmployee = e.LsEmployee,
                LsStartDate = e.LsStartDate,
                LsDuration = e.LsDuration,
                LsApprover = e.LsApprover,
                LsExcess = e.LsExcess,
                LsFsHalf = e.LsFsHalf,
                LsCancel = e.LsCancel,
                LsLeaveAsAbsent = e.LsLeaveAsAbsent
            };

        #endregion

    }
}
