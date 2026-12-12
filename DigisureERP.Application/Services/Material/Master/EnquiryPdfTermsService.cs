using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Application.Interfaces.Material.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Material.Master;
using System.Security.Cryptography.X509Certificates;

namespace DigisureERP.Application.Services.Material.Master;

// == Added By Nitesh on 27.06.2026
public class EnquiryPdfTermsService
{
    private readonly IEnquiryPdfTermsRepository _repo;
    public EnquiryPdfTermsService(IEnquiryPdfTermsRepository repo) => _repo = repo;

    #region GetAllAsync
    public async Task<IEnumerable<EnquiryPdfTermsDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);

    #endregion

    #region GetByIdAsync
    public async Task<EnquiryPdfTermsDto?> GetByIdAsync(int id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync
    public async Task<CommonResponse> CreateAsync(CreateEnquiryPdfTermsDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = new EnquiryPdfTerms
            {
                ConfigurationId = dto.ConfigurationId,
                TermNumber = dto.TermNumber,
                TermText = dto.TermText,
                IsActive = dto.IsActive,
            };
            var result =  await _repo.AddAsync(entity);
            if(result != null)
            {
                res.Code = result.Code; 
                res.Success = result.Success;
                res.Message = result.Message;
            }
        }
        catch(Exception ex)
        {
            res.Code = "999";
            res.Success = false;
            res.Message = ex.Message;
        }
        return res;
    }
    #endregion

    #region UpdateAsync
    public async Task<CommonResponse> UpdateAsync(int id, UpdateEnquiryPdfTermsDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = await _repo.GetByIdAsync(id)
           ?? throw new InvalidOperationException("Enquiry Configuration not found.");
            entity.ConfigurationId = dto.ConfigurationId;
            entity.Id = id;
            entity.TermNumber = dto.TermNumber;
            entity.TermText = dto.TermText;
            entity.IsActive = dto.IsActive;
            var resData =  await _repo.UpdateAsync(entity);
            if (resData != null)
            {
                res.Code = resData.Code;
     
                res.Success = resData.Success;
                res.Message = resData.Message;
            }
        }
        catch (Exception ex)
        {
            res.Code = "999";
            res.Success = false;
            res.Message = ex.Message;
        }
        return res;
    }
    #endregion

    #region DeleteAsync

    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(int id)
    {
        try
        {
            var resData = await _repo.DeleteAsync(id);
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
    //public Task DeleteAsync(string id) => _repo.DeleteAsync(id);
    #endregion

    #region MapToDto
    private static EnquiryPdfTermsDto MapToDto(EnquiryPdfTerms e) => new()
    {
        Id = e.Id,
        ConfigurationId = e.ConfigurationId,
        TermNumber = e.TermNumber,
        TermText = e.TermText,
        IsActive = e.IsActive,
        CreatedAt = e.CreatedAt,
        UpdatedAt = e.UpdatedAt
    };
    #endregion
}