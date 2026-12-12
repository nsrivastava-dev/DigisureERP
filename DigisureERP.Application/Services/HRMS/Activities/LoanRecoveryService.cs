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
    public class LoanRecoveryService
    {
        private readonly ILoanRecoveryRepository _repo;
        public LoanRecoveryService(ILoanRecoveryRepository repo) => _repo = repo;

        #region GetExportDataAsync
        public async Task<List<HRMS_LoanRecoveryExportRow>> GetExportDataAsync()
        {
            var data = await _repo.GetAllAsync();
            return data.Select(x => new HRMS_LoanRecoveryExportRow
            {
                LrNumber = x.LrNumber,
                LrInstall = x.LrInstall,
                LrDate = x.LrDate,
                LrSheetNo = x.LrSheetNo,
                LrAmount = x.LrAmount,
                LrInterest = x.LrInterest,
                LrType = x.LrType
            }).ToList();
        }

        #endregion


        #region GetAll LoanRecovery
        public async Task<IEnumerable<HRMS_LoanRecoveryDtos>> GetAllAsync()
        {
            var res = await _repo.GetAllAsync();
            return res.Select(MapToDto);
        }
        #endregion


        #region GetById LoanRecoveryAsync
        public async Task<HRMS_LoanRecoveryDtos?> GetByIdAsync(int LrNumber, byte LrInstall)
        {
            try
            {
                var row = await _repo.GetByIdAsync(LrNumber, LrInstall);
                return row is null ? null : MapToDto(row);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion


        #region CreateHRMSEmployeeAccounts

        public async Task<CommonResponse> AddAsync(HRMS_CreateLoanRecoveryDtos dto)
        {
            var response = new CommonResponse();
            try
            {
                var entity = new LoanRecovery
                {

                    LrNumber = dto.LrNumber,
                    LrInstall = dto.LrInstall,
                    LrDate = dto.LrDate,
                    LrSheetNo = dto.LrSheetNo,
                    LrAmount = dto.LrAmount,
                    LrInterest = dto.LrInterest,
                    LrType = dto.LrType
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

        public async Task<CommonResponse> UpdateAsync(int LrNumber, byte LrInstall, HRMS_UpdateLoanRecoveryDtos dto)
        {
            var response = new CommonResponse();
            try
            {
                var entity = await _repo.GetByIdAsync(LrNumber, LrInstall);

                if (entity == null)
                {
                    throw new InvalidOperationException("Loan Recovery not found.");
                }
                entity.LrDate = dto.LrDate;
                entity.LrSheetNo = dto.LrSheetNo;
                entity.LrAmount = dto.LrAmount;
                entity.LrInterest = dto.LrInterest;
                entity.LrType = dto.LrType;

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

        public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(int LrNumber, byte LrInstall)
        {
            try
            {
                var resData = await _repo.DeleteAsync(LrNumber, LrInstall);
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
        private static HRMS_LoanRecoveryDtos MapToDto(LoanRecovery
            e) => new()
        {
            LrNumber = e.LrNumber,
            LrInstall = e.LrInstall,
            LrDate = e.LrDate,
            LrSheetNo = e.LrSheetNo,
            LrAmount = e.LrAmount,
            LrInterest = e.LrInterest,
            LrType = e.LrType
        };

        #endregion


    }
}
