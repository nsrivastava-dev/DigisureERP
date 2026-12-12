
using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Sales.Master;
using DigisureERP.Application.Interfaces.Sales.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Sales.Master;

namespace DigisureERP.Application.Services.Sales.Master;

// == Added By Akash on 26.06.2026
public class PartyTypeService
{
    private readonly IPartyTypeRepository _repo;
    public PartyTypeService(IPartyTypeRepository repo) => _repo = repo;

    #region GetAllAsync
    public async Task<IEnumerable<PartyTypeDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);

    #endregion

    #region GetByIdAsync
    public async Task<PartyTypeDto?> GetByIdAsync(string id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion
        
    #region CreateAsync
    public async Task<CommonResponse> CreateAsync(CreatePartyTypeDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = new PartyType
            {
                PartyTypeCode = dto.PartyTypeCode,
                PartyTypeName = dto.PartyTypeName,
                PartyTypeType = dto.PartyTypeType,
                PartyTypeLedger = dto.PartyTypeLedger,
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
    public async Task<CommonResponse> UpdateAsync(string id, UpdatePartyTypeDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null)
            {
                throw new InvalidOperationException("Party Type not found.");
            }

            entity.PartyTypeName = dto.PartyTypeName;
            entity.PartyTypeCode = dto.PartyTypeCode;
            entity.PartyTypeType = dto.PartyTypeType;
            entity.PartyTypeLedger = dto.PartyTypeLedger;
            var resData = await _repo.UpdateAsync(entity);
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
    //public Task DeleteAsync(string id) => _repo.DeleteAsync(id);
    #endregion

    #region MapToDto
    private static PartyTypeDto MapToDto(PartyType e) => new()
    {
        PartyTypeCode = e.PartyTypeCode,
        PartyTypeName = e.PartyTypeName,
        PartyTypeType = e.PartyTypeType,
        PartyTypeLedger = e.PartyTypeLedger,
    };
    #endregion
}