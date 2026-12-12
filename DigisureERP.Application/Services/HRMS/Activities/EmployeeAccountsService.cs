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

    public class EmployeeAccountsService
    {
        private readonly IEmployeeAccountsRepository _repo;
        public EmployeeAccountsService(IEmployeeAccountsRepository repo) => _repo = repo;

        #region GetExportDataAsync
        public async Task<List<HRMS_EmployeeAccountsExportRow>> GetExportDataAsync()
        {
            var data = await _repo.GetAllAsync();
            return data.Select(x => new HRMS_EmployeeAccountsExportRow
            {
                Eacode = x.EaCode,
                EaSrNo = x.EaSrNo,
                EaType = x.EaType,
                EaAccountCode = x.EaAccountCode,
                EaAmount = x.EaAmount,
                EaStartDedDate = x.EaStartDedDate,
                EaEndDedDate = x.EaEndDedDate,
            }).ToList();
        }

        #endregion

        #region  getallasync
        public async Task<IEnumerable<HRMS_EmployeeAccountsDtos>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);

        #endregion


        #region GetByIdAsync
        public async Task<HRMS_EmployeeAccountsDtos?> GetByIdAsync(string EaCode, byte EaSrNo)
        {
            var row = await _repo.GetByIdAsync(EaCode, EaSrNo);

            if (row == null)
                return null;

            return MapToDto(row);
        }
        #endregion


        #region CreateHRMSEmployeeAccounts

        public async Task<CommonResponse> AddAsync(HRMS_EmployeeAccountsDtos dto)
        {
            var response = new CommonResponse();
            try
            {
                var entity = new EmployeeAccounts
                {

                    EaCode = dto.EaCode,
                    EaSrNo = dto.EaSrNo,
                    EaType = dto.EaType,
                    EaAccountCode = dto.EaAccountCode,
                    EaAmount = dto.EaAmount,
                    EaStartDedDate = dto.EaStartDedDate,
                    EaEndDedDate = dto.EaEndDedDate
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

        public async Task<CommonResponse> UpdateAsync(string EaCode, byte EaSrNo, UpdateHRMS_EmployeeAccountsDtos dto)
        {
            var response = new CommonResponse();

            try
            {
                var entity = await _repo.GetByIdAsync(EaCode, EaSrNo);

                if (entity == null)
                {
                    throw new InvalidOperationException("Employee Account not found.");
                }
                entity.EaType = dto.EaType;
                entity.EaAccountCode = dto.EaAccountCode;
                entity.EaAmount = dto.EaAmount;
                entity.EaStartDedDate = dto.EaStartDedDate;
                entity.EaEndDedDate = dto.EaEndDedDate;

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

        public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(string EaCode, byte EaSrNo)
        {
            try
            {
                var resData = await _repo.DeleteAsync(EaCode, EaSrNo);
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
        private static HRMS_EmployeeAccountsDtos MapToDto(EmployeeAccounts e) => new()
        {
            EaCode = e.EaCode,
            EaSrNo = e.EaSrNo,
            EaType = e.EaType,
            EaAccountCode = e.EaAccountCode,
            EaAmount = e.EaAmount,
            EaStartDedDate = e.EaStartDedDate,
            EaEndDedDate = e.EaEndDedDate
        };

        #endregion


    }
}
