using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Activities;
using DigisureERP.Application.DTOs.HRMS.Master;
using DigisureERP.Application.Interfaces.HRMS.Activities;
using DigisureERP.Application.Interfaces.HRMS.Master;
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
    public class LoansService
    {

        #region Initialization

        private readonly ILoansRepository _repo;
        public LoansService(ILoansRepository repo) => _repo = repo;

        #endregion


        #region GetExportDataAsync
        public async Task<List<HRMS_LoansExportRow>> GetExportDataAsync()
        {
            var data = await _repo.GetAllAsync();

            return data.Select(x => new HRMS_LoansExportRow
            {
                LNumber = x.LNumber.ToString(),
                LDate = x.LDate.ToString(),
                LEmployee = x.LEmployee,
                LType = x.LType,
                LApprover = x.LApprover,
                LAmount = x.LAmount,
                LInterest = x.LInterest,
                LInstallAmount = x.LInstallAmount,
                LNoOfInstall = x.LNoOfInstall,
                LCycle = x.LCycle,
                LRecAmount = x.LRecAmount,
                LVchType = x.LVchType,
                LVchNumber = x.LVchNumber,
            }).ToList();
        }
        #endregion

        #region GetAllAsync
        public async Task<IEnumerable<HRMS_LoansDtos>> GetAllAsync()
            => (await _repo.GetAllAsync()).Select(MapToDto);
        #endregion

        #region GetByIdAsync
        public async Task<HRMS_LoansDtos?> GetByIdAsync(int LNumber)
        {
            var row = await _repo.GetByIdAsync(LNumber);
            return row is null ? null : MapToDto(row);
        }
        #endregion

        #region CreateAsync
        public async Task<CommonResponse> CreateAsync(HRMS_CreateLoansDtos dto)
        {
            var response = new CommonResponse();
            try
            {
                var entity = new Loans
                {
                    LNumber = dto.LNumber,
                    LDate = dto.LDate,
                    LEmployee = dto.LEmployee,
                    LType = dto.LType,
                    LApprover = dto.LApprover,
                    LAmount = dto.LAmount,
                    LInterest = dto.LInterest,
                    LInstallAmount = dto.LInstallAmount,
                    LNoOfInstall = dto.LNoOfInstall,
                    LCycle = dto.LCycle,
                    LRecAmount = dto.LRecAmount,
                    LVchType = dto.LVchType,
                    LVchNumber = dto.LVchNumber,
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


        #region UpdateAsync
        public async Task<CommonResponse> UpdateAsync(int lNumber, HRMS_UpdateLoansDtos dto)
        {
            var response = new CommonResponse();
            try
            {
                var entity = await _repo.GetByIdAsync(lNumber);

                if (entity == null)
                {
                    throw new InvalidOperationException("Loans not found.");
                }
                entity.LDate = dto.LDate;
                entity.LEmployee = dto.LEmployee;
                entity.LType = dto.LType;
                entity.LApprover = dto.LApprover;
                entity.LAmount = dto.LAmount;
                entity.LInterest = dto.LInterest;
                entity.LInstallAmount = dto.LInstallAmount;
                entity.LNoOfInstall = dto.LNoOfInstall;
                entity.LCycle = dto.LCycle;
                entity.LRecAmount = dto.LRecAmount;
                entity.LVchType = dto.LVchType;
                entity.LVchNumber = dto.LVchNumber;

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

        #region DeleteAsync
        public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(int lNumber)
        {
            try
            {
                var resData = await _repo.DeleteAsync(lNumber);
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
        private static HRMS_LoansDtos MapToDto(Loans e) => new()
        {
            LNumber = e.LNumber,
            LDate = e.LDate,
            LEmployee = e.LEmployee,
            LType = e.LType,
            LApprover = e.LApprover,
            LAmount = e.LAmount,
            LInterest = e.LInterest,
            LInstallAmount = e.LInstallAmount,
            LNoOfInstall = e.LNoOfInstall,
            LCycle = e.LCycle,
            LRecAmount = e.LRecAmount,
            LVchType = e.LVchType,
            LVchNumber = e.LVchNumber,
        };
        #endregion

    }
}
