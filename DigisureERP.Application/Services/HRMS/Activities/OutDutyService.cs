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
    public class OutDutyService
    {
        private readonly IOutDutyRepository _repo;
        public OutDutyService(IOutDutyRepository repo) => _repo = repo;


        #region GetExportDataAsync
        public async Task<List<HRMS_OutDutyExportRow>> GetExportDataAsync()
        {
            var data = await _repo.GetAllAsync();
            return data.Select(x => new HRMS_OutDutyExportRow
            {
                OdNumber = x.OdNumber,
                OdEmployee = x.OdEmployee,
                OdStastDate = x.OdStastDate,
                OdDuration = x.OdDuration,
                OdAppRover = x.OdAppRover,
                OdCancle = x.OdCancle,
                OdFsHalf = x.OdFsHalf
            }).ToList();
        }

        #endregion


        #region GetAll OutDuty
        public async Task<IEnumerable<HRMS_OutDutyDtos>> GetAllAsync()
        {
            var res = await _repo.GetAllAsync();
            return res.Select(MapToDto);
        }
        #endregion


        #region GetById OutDutyAsync
        public async Task<HRMS_OutDutyDtos?> GetByIdAsync(int OdNumber)
        {
            try
            {
                var row = await _repo.GetByIdAsync(OdNumber);
                return row is null ? null : MapToDto(row);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion


        #region CreateHRMSOutDuty
        public async Task<CommonResponse> AddAsync(HRMS_CreateOutDutyDtos dto)
        {
            var response = new CommonResponse();
            try
            {
                var entity = new OutDuty
                {

                    OdNumber = dto.OdNumber,
                    OdEmployee = dto.OdEmployee,
                    OdStastDate = dto.OdStastDate,
                    OdDuration = dto.OdDuration,
                    OdAppRover = dto.OdAppRover,
                    OdCancle = dto.OdCancle,
                    OdFsHalf = dto.OdFsHalf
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


        #region UpdateHRMSOutDuty

        public async Task<CommonResponse> UpdateAsync(int OdNumber, HRMS_UpdateOutDutyDtos dto)
        {
            var response = new CommonResponse();
            try
            {
                var entity = await _repo.GetByIdAsync(OdNumber);

                if (entity == null)
                {
                    throw new InvalidOperationException("Out Duty not found.");
                }
                entity.OdEmployee = dto.OdEmployee;
                entity.OdStastDate = dto.OdStastDate;
                entity.OdDuration = dto.OdDuration;
                entity.OdAppRover = dto.OdAppRover;
                entity.OdCancle = dto.OdCancle;
                entity.OdFsHalf = dto.OdFsHalf;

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


        #region DeleteHRMSOutDuty

        public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(int OdNumber)
        {
            try
            {
                var resData = await _repo.DeleteAsync(OdNumber);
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
        private static HRMS_OutDutyDtos MapToDto(OutDuty
            e) => new()
            {
                OdNumber = e.OdNumber,
                OdEmployee = e.OdEmployee,
                OdStastDate = e.OdStastDate,
                OdDuration = e.OdDuration,
                OdAppRover = e.OdAppRover,
                OdCancle = e.OdCancle,
                OdFsHalf = e.OdFsHalf
            };

        #endregion

    }
}
