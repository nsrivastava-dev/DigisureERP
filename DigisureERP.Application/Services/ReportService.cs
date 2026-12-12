using AutoMapper;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.Interfaces;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Application.Services
{
    public class ReportService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        public ReportService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }
        public async Task<IEnumerable<Report_AccountMasterListDto>> GetAccountMasterListReportAsync(Request_Report_AccountMasterListDto dto)
        {
            var request = new Request_Report_AccountMasterList
            {
                FromAccount = dto.FromAccount,
                ToAccount = dto.ToAccount,
                FromLedger = dto.FromLedger,
                ToLedger = dto.ToLedger
            };

            var result = await _uow.Reports.GetAccountMasterListReportAsync(request);

            return _mapper.Map<IEnumerable<Report_AccountMasterListDto>>(result);
        }

        #region TrialBalance
        public async Task<IEnumerable<Report_TrialBalanceDto>> GetTrialBalanceReportAsync(Request_Report_TrialBalanceDto dto)
        {
            var request = new Request_Report_TrialBalance
            {
                FromAccount = dto.FromAccount,
                ToAccount = dto.ToAccount,
                FromLedger = dto.FromLedger,
                ToLedger = dto.ToLedger
            };

            var result = await _uow.Reports.GetTrialBalanceReportAsync(request);

            return _mapper.Map<IEnumerable<Report_TrialBalanceDto>>(result);
        }
        #endregion
    }
}
