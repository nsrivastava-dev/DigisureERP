using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Application.DTOs.HRMS.Activities;
using DigisureERP.Application.DTOs.HRMS.Master;
using DigisureERP.Application.Interfaces.Finance.Master;
using DigisureERP.Application.Interfaces.HRMS.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.HRMS.Activities;
using DigisureERP.Domain.Entities.HRMS.Master;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Application.Services.HRMS.Activities
{

    public class OtherAdvanceService
    {
        private readonly IOtherAdvanceRepository _repo;
        public OtherAdvanceService(IOtherAdvanceRepository repo) => _repo = repo;

        #region GetExportDataAsync
        public async Task<List<HRMS_OtherAdvanceExportRow>> GetExportDataAsync()
        {
            var data = await _repo.GetAllAsync();
            return data.Select(x => new HRMS_OtherAdvanceExportRow
            {
                OaEmployee = x.OaEmployee,
                OaType = x.OaType,
                OaYear = x.OaYear,
                OaHead = x.OaHead,
                OaAmount = x.OaAmount,
                OaMonth = x.OaMonth,
            }).ToList();
        }

        #endregion

        #region  getAllAsync
        public async Task<IEnumerable<HRMS_OtherAdvanceDtos>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);

        #endregion

        #region GetByIdAsync
        public async Task<HRMS_OtherAdvanceDtos?> GetByIdAsync(string OaEmployee, byte OaType, short OaYear, string OaHead, int OaMonth)
        {
            var row = await _repo.GetByIdAsync(OaEmployee, OaType, OaYear, OaHead, OaMonth);

            if (row == null)
                return null;

            return MapToDto(row);
        }
        #endregion

        #region CreateHRMSOtherAdvance
        public async Task<CommonResponse> AddAsync(HRMS_CreateOtherAdvanceDtos dto)
        {
            var response = new CommonResponse();
            try
            {
                var entity = new OtherAdvance
                {

                    OaEmployee = dto.OaEmployee,
                    OaType = dto.OaType,
                    OaYear = dto.OaYear,
                    OaHead = dto.OaHead,
                    OaAmount = dto.OaAmount,
                    OaMonth = dto.OaMonth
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

        public async Task<CommonResponse> UpdateAsync(string OaEmployee, byte OaType, short OaYear, string OaHead, int OaMonth, HRMS_UpdateOtherAdvanceDtos dto)
        {
            var response = new CommonResponse();

            try
            {
                var entity = await _repo.GetByIdAsync(OaEmployee, OaType, OaYear, OaHead, OaMonth);

                if (entity == null)
                {
                    throw new InvalidOperationException("Other Advance not found.");
                }
                entity.OaEmployee = dto.OaEmployee;
                entity.OaType = dto.OaType;
                entity.OaYear = dto.OaYear;
                entity.OaHead = dto.OaHead;
                entity.OaAmount = dto.OaAmount;
                entity.OaMonth = dto.OaMonth;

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

        #region DeleteHRMSOtherAdvance

        public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(string OaEmployee, byte OaType, short OaYear, string OaHead, int OaMonth)
        {
            try
            {
                var resData = await _repo.DeleteAsync(OaEmployee, OaType, OaYear, OaHead, OaMonth);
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
        private static HRMS_OtherAdvanceDtos MapToDto(OtherAdvance e) => new()
        {
            OaEmployee = e.OaEmployee,
            OaType = e.OaType,
            OaYear = e.OaYear,
            OaHead = e.OaHead,
            OaAmount = e.OaAmount,
            OaMonth = e.OaMonth
        };

        #endregion


    }
}
