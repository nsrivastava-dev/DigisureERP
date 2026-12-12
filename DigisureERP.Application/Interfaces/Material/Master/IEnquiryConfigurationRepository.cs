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
    public interface IEnquiryConfigurationRepository
    {
        Task<IEnumerable<EnquiryConfiguration>> GetAllAsync();
        Task<EnquiryConfiguration?> GetByIdAsync(int id);
        Task<CommonResponse> AddAsync(EnquiryConfiguration entity);
        Task<CommonResponse> UpdateAsync(EnquiryConfiguration entity);
        Task<List<CheckChildRecordsResultDto>> DeleteAsync(int id);
    }
}
