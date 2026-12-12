using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Material.Master;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Application.Interfaces.Material.Master
{
    // == Added By Nitesh on 27.06.2026
    public interface IEnquiryPdfTermsRepository
    {
        Task<IEnumerable<EnquiryPdfTerms>> GetAllAsync();
        Task<EnquiryPdfTerms?> GetByIdAsync(int id);
        Task<CommonResponse> AddAsync(EnquiryPdfTerms entity);
        Task<CommonResponse> UpdateAsync(EnquiryPdfTerms entity);
        Task<List<CheckChildRecordsResultDto>> DeleteAsync(int id);
    }
}
