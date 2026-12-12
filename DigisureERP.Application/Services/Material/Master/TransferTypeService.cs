using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Application.Interfaces.Material.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Material.Master;

namespace DigisureERP.Application.Services.Material.Master;

// == Added By Nitesh on 26.06.2026
public class TransferTypeService
{
    private readonly ITransferTypeRepository _repo;
    public TransferTypeService(ITransferTypeRepository repo) => _repo = repo;

    #region GetAllAsync
    public async Task<IEnumerable<TransferTypeDto>> GetAllAsync()
    {
        var res = (await _repo.GetAllAsync()).Select(MapToDto);
        return res;

    }

    #endregion

    #region GetByIdAsync
    public async Task<TransferTypeDto?> GetByIdAsync(string id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync
    public async Task<CommonResponse> CreateAsync(CreateTransferTypeDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = new TransferType
            {
                TransferTypeCode = dto.TransferTypeCode,
                TransferTypeName = dto.TransferTypeName,
                LastNoOfIn = dto.LastNoOfIn,
                LastNoOfOutTransfer = dto.LastNoOfOutTransfer,
                Flag = dto.Flag,
                Adjustment = dto.Adjustment,
                Stationery = dto.Stationery,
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
    public async Task<CommonResponse> UpdateAsync(string id, UpdateTransferTypeDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = await _repo.GetByIdAsync(id)
           ?? throw new InvalidOperationException("MaterialTransferType not found.");
            entity.TransferTypeCode = dto.TransferTypeCode;
            entity.TransferTypeName = dto.TransferTypeName;
            entity.LastNoOfIn = dto.LastNoOfIn;
            entity.LastNoOfOutTransfer = dto.LastNoOfOutTransfer;
            entity.Adjustment = dto.Adjustment;
            entity.Stationery = dto.Stationery;
            entity.Flag = dto.Flag;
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
    private static TransferTypeDto MapToDto(TransferType e) => new()
    {
        TransferTypeCode = e.TransferTypeCode,
        TransferTypeName = e.TransferTypeName,
        LastNoOfIn = e.LastNoOfIn,
        LastNoOfOutTransfer = e.LastNoOfOutTransfer,
        Adjustment = e.Adjustment,
        Flag = e.Flag,
        Stationery = e.Stationery
    };
    #endregion
}