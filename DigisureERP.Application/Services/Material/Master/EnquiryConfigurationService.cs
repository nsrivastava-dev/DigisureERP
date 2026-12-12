using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Application.Interfaces.Material.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Material.Master;
using System.Security.Cryptography.X509Certificates;

namespace DigisureERP.Application.Services.Material.Master;

// == Added By Nitesh on 27.06.2026
public class EnquiryConfigurationService
{
    private readonly IEnquiryConfigurationRepository _repo;
    public EnquiryConfigurationService(IEnquiryConfigurationRepository repo) => _repo = repo;

    #region GetAllAsync
    public async Task<IEnumerable<EnquiryConfigurationDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);

    #endregion

    #region GetByIdAsync
    public async Task<EnquiryConfigurationDto?> GetByIdAsync(int id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync
    public async Task<CommonResponse> CreateAsync(CreateEnquiryConfigurationDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = new EnquiryConfiguration
            {
                ConfigurationName = dto.ConfigurationName,
                CompanyName = dto.CompanyName,
                CompanyAddress = dto.CompanyAddress,
                PurchaseEmail = dto.PurchaseEmail,
                GeneralEmail = dto.GeneralEmail,
                FaxNumber = dto.FaxNumber,
                GstNumber = dto.GstNumber,
                PanNumber = dto.PanNumber,
                StateName = dto.StateName,
                ContactNumbers = dto.ContactNumbers,
                DocumentTitle = dto.DocumentTitle,
                QuotationInstruction = dto.QuotationInstruction,
                EnclosureText = dto.EnclosureText,
                ThankingText = dto.ThankingText,
                ClosingText = dto.ClosingText,
                SignatureCompanyText = dto.SignatureCompanyText,
                SignatureDesignation = dto.SignatureDesignation,
                IssueRequestNumber       = dto.IssueRequestNumber,
                CanePurchaseAccountCode = dto.CanePurchaseAccountCode,
                SocietyAccountCode      = dto.SocietyAccountCode,
                CouncilAccountCode      = dto.CouncilAccountCode,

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
    public async Task<CommonResponse> UpdateAsync(int id, UpdateEnquiryConfigurationDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = await _repo.GetByIdAsync(id)
           ?? throw new InvalidOperationException("Enquiry Configuration not found.");
            entity.ConfigurationName = dto.ConfigurationName;
            entity.Id = id;
            entity.CompanyName = dto.CompanyName;
            entity.CompanyAddress = dto.CompanyAddress;
            entity.PurchaseEmail = dto.PurchaseEmail;
            entity.GeneralEmail = dto.GeneralEmail;
            entity.FaxNumber = dto.FaxNumber;
            entity.GstNumber = dto.GstNumber;
            entity.PanNumber = dto.PanNumber;
            entity.StateName = dto.StateName;
            entity.ContactNumbers = dto.ContactNumbers;
            entity.DocumentTitle = dto.DocumentTitle;
            entity.QuotationInstruction = dto.QuotationInstruction;
            entity.EnclosureText = dto.EnclosureText;
            entity.ThankingText = dto.ThankingText;
            entity.ClosingText = dto.ClosingText;
            entity.SignatureCompanyText = dto.SignatureCompanyText;
            entity.SignatureDesignation = dto.SignatureDesignation;
            entity.IssueRequestNumber          = dto.IssueRequestNumber;
            entity.CanePurchaseAccountCode     = dto.CanePurchaseAccountCode;
            entity.SocietyAccountCode          = dto.SocietyAccountCode;
            entity.CouncilAccountCode          = dto.CouncilAccountCode;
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
    private static EnquiryConfigurationDto MapToDto(EnquiryConfiguration e) => new()
    {
        Id = e.Id,
        ConfigurationName = e.ConfigurationName,
        CompanyName = e.CompanyName,
        CompanyAddress = e.CompanyAddress,
        PurchaseEmail = e.PurchaseEmail,
        GeneralEmail = e.GeneralEmail,
        FaxNumber = e.FaxNumber,
        GstNumber = e.GstNumber,
        PanNumber = e.PanNumber,
        StateName = e.StateName,
        ContactNumbers = e.ContactNumbers,
        DocumentTitle = e.DocumentTitle,
        QuotationInstruction = e.QuotationInstruction,
        EnclosureText = e.EnclosureText,
        ThankingText = e.ThankingText,
        ClosingText = e.ClosingText,
        SignatureCompanyText = e.SignatureCompanyText,
        SignatureDesignation = e.SignatureDesignation,
        IsActive = e.IsActive,
        UpdatedAt = e.UpdatedAt,
        IssueRequestNumber =e.IssueRequestNumber,
        CanePurchaseAccountCode =e.CanePurchaseAccountCode,
        SocietyAccountCode = e.SocietyAccountCode,
        CouncilAccountCode = e.CouncilAccountCode,
        TransporterAccountCode = e.TransporterAccountCode,
        LoaderAccountCode       = e.LoaderAccountCode,


    };
    #endregion
}