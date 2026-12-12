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
public class TransactionTypeService_Finance
{
    #region Initialization
    private readonly ITransactionTypeRepository_Finance _repo;
    public TransactionTypeService_Finance(ITransactionTypeRepository_Finance repo) => _repo = repo;
    #endregion

    #region GetExportDataAsync
    public async Task<List<Finance_TransactionTypeExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new Finance_TransactionTypeExportRow
        {
            TtCode = x.TtCode,
            TtName = x.TtName,
        }).ToList();
    }
    #endregion

    #region GetLookupAsync
    public async Task<List<Finance_TransactionTypeLookupDto>> GetLookupAsync()
    {
        var _TransactionType = await _repo.GetAllAsync();

        return _TransactionType
            .OrderBy(x => x.TtCode)
            .Select(x => new Finance_TransactionTypeLookupDto
            {
                id = x.TtCode,
                name = x.TtName
            })
            .ToList();
    }
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<Finance_TransactionTypeDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<Finance_TransactionTypeDto?> GetByIdAsync(int id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync

    public async Task<CommonResponse> CreateAsync(Finance_CreateTransactionTypeDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = new TransactionType_Finance
            {
                        TtCode = dto.TtCode,
                        TtName = dto.TtName,
                        TtVchType = dto.TtVchType,
                        TtPymtRecpt = dto.TtPymtRecpt,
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
    public async Task<CommonResponse> UpdateAsync(int id, Finance_UpdateTransactionTypeDto dto)
    {
        var response = new CommonResponse();
        try
        {                    
            var entity = await _repo.GetByIdAsync(id);
            
            if (entity == null)
            {
                throw new InvalidOperationException("TransactionType not found.");                    
            }
                    entity.TtName = dto.TtName;
                    entity.TtVchType = dto.TtVchType;
                    entity.TtPymtRecpt = dto.TtPymtRecpt;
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

    #endregion

    #region MapToDto
    private static Finance_TransactionTypeDto MapToDto(TransactionType_Finance e) => new()
    {
                TtCode = e.TtCode,
                TtName = e.TtName,
                TtVchType = e.TtVchType,
                TtPymtRecpt = e.TtPymtRecpt,
    };
    #endregion
}