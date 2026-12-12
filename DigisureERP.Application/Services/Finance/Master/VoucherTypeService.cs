using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Application.Interfaces.Finance.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Master;
//==============================Application@Services==========================
//== AUTHOR NAME : Jaya Srivastava
//== CREATE DATE : 10 Jul 2026
//============================================================================
namespace DigisureERP.Application.Services.Finance.Master;        
public class VoucherTypeService
{
    #region Initialization
    private readonly IVoucherTypeRepository _repo;
    public VoucherTypeService(IVoucherTypeRepository repo) => _repo = repo;
    #endregion

    #region GetExportDataAsync
    public async Task<List<Finance_VoucherTypeExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new Finance_VoucherTypeExportRow
        {
            VtCode = x.VtCode,
            VtName = x.VtName,
        }).ToList();
    }
    #endregion

    #region GetLookupAsync
    public async Task<List<Finance_VoucherTypeLookupDto>> GetLookupAsync()
    {
        var _VoucherType = await _repo.GetAllAsync();

        return _VoucherType
            .OrderBy(x => x.VtCode)
            .Select(x => new Finance_VoucherTypeLookupDto
            {
                id = x.VtCode,
                name = x.VtName
            })
            .ToList();
    }
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<Finance_VoucherTypeDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<Finance_VoucherTypeDto?> GetByIdAsync(string id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync

    public async Task<CommonResponse> CreateAsync(Finance_CreateVoucherTypeDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = new VoucherType
            {
                        VtCode = dto.VtCode,
                        VtName = dto.VtName,
                        VtLNumber = dto.VtLNumber,
                        VtNature = dto.VtNature,
                        VtMonthlyNumber = dto.VtMonthlyNumber,
                        VtDatewiseNumber = dto.VtDatewiseNumber,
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
    public async Task<CommonResponse> UpdateAsync(string id, Finance_UpdateVoucherTypeDto dto)
    {
        var response = new CommonResponse();
        try
        {                    
            var entity = await _repo.GetByIdAsync(id);
            
            if (entity == null)
            {
                throw new InvalidOperationException("VoucherType not found.");                    
            }
                    entity.VtName = dto.VtName;
                    entity.VtLNumber = dto.VtLNumber;
                    entity.VtNature = dto.VtNature;
                    entity.VtMonthlyNumber = dto.VtMonthlyNumber;
                    entity.VtDatewiseNumber = dto.VtDatewiseNumber;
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
    private static Finance_VoucherTypeDto MapToDto(VoucherType e) => new()
    {
                VtCode = e.VtCode,
                VtName = e.VtName,
                VtLNumber = e.VtLNumber,
                VtNature = e.VtNature,
                VtMonthlyNumber = e.VtMonthlyNumber,
                VtDatewiseNumber = e.VtDatewiseNumber,
    };
    #endregion
}