using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Application.Interfaces.Finance.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Master;
//==============================Application@Services==========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 10 Jul 2026
//============================================================================
namespace DigisureERP.Application.Services.Finance.Master;        
public class PartyTypeService_Finance
{
    #region Initialization
    private readonly IPartyTypeRepository_Finance _repo;
    public PartyTypeService_Finance(IPartyTypeRepository_Finance repo) => _repo = repo;
    #endregion

    #region GetExportDataAsync
    public async Task<List<Finance_PartyTypeExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new Finance_PartyTypeExportRow
        {
            PtCode = x.PtCode,
            PtName = x.PtName,
        }).ToList();
    }
    #endregion

    #region GetLookupAsync
    public async Task<List<Finance_PartyTypeLookupDto>> GetLookupAsync()
    {
        var _PartyType = await _repo.GetAllAsync();

        return _PartyType
            .OrderBy(x => x.PtCode)
            .Select(x => new Finance_PartyTypeLookupDto
            {
                id = x.PtCode,
                name = x.PtName
            })
            .ToList();
    }
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<Finance_PartyTypeDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<Finance_PartyTypeDto?> GetByIdAsync(string id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync

    public async Task<CommonResponse> CreateAsync(Finance_CreatePartyTypeDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = new PartyType_Finance
            {
                        PtCode = dto.PtCode,
                        PtName = dto.PtName,
                        PtCTds = dto.PtCTds,
                        PtITds = dto.PtITds,
                        PtCSc = dto.PtCSc,
                        PtISc = dto.PtISc,
                        PtTaxDeductionAccount = dto.PtTaxDeductionAccount,
                        PtCEc = dto.PtCEc,
                        PtIEc = dto.PtIEc,
                        PtSection = dto.PtSection,
                        PtCShEducationCess = dto.PtCShEducationCess,
                        PtIShEducationCess = dto.PtIShEducationCess,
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
    public async Task<CommonResponse> UpdateAsync(string id, Finance_UpdatePartyTypeDto dto)
    {
        var response = new CommonResponse();
        try
        {                    
            var entity = await _repo.GetByIdAsync(id);
            
            if (entity == null)
            {
                throw new InvalidOperationException("PartyType not found.");                    
            }
                    entity.PtName = dto.PtName;
                    entity.PtCTds = dto.PtCTds;
                    entity.PtITds = dto.PtITds;
                    entity.PtCSc = dto.PtCSc;
                    entity.PtISc = dto.PtISc;
                    entity.PtTaxDeductionAccount = dto.PtTaxDeductionAccount;
                    entity.PtCEc = dto.PtCEc;
                    entity.PtIEc = dto.PtIEc;
                    entity.PtSection = dto.PtSection;
                    entity.PtCShEducationCess = dto.PtCShEducationCess;
                    entity.PtIShEducationCess = dto.PtIShEducationCess;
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
    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id)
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

    #endregion

    #region MapToDto
    private static Finance_PartyTypeDto MapToDto(PartyType_Finance e) => new()
    {
                PtCode = e.PtCode,
                PtName = e.PtName,
                PtCTds = e.PtCTds,
                PtITds = e.PtITds,
                PtCSc = e.PtCSc,
                PtISc = e.PtISc,
                PtTaxDeductionAccount = e.PtTaxDeductionAccount,
                PtCEc = e.PtCEc,
                PtIEc = e.PtIEc,
                PtSection = e.PtSection,
                PtCShEducationCess = e.PtCShEducationCess,
                PtIShEducationCess = e.PtIShEducationCess,
    };
    #endregion
}