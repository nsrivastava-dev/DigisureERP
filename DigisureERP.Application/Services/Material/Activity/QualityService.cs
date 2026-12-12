using DigisureERP.Application.DTOs.MATERIAL.Activity;
using DigisureERP.Application.Interfaces.MATERIAL.Activity;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.MATERIAL.Activity;
//==============================Application@Services==========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 11 Aug 2026
//============================================================================
namespace DigisureERP.Application.Services.MATERIAL.Activity;        
public class QualityService
{
    #region Initialization
    private readonly IQualityRepository _repo;
    public QualityService(IQualityRepository repo) => _repo = repo;
    #endregion

    #region GetExportDataAsync
    //public async Task<List<Material_QualityExportRow>> GetExportDataAsync()
    //{
    //    var data = await _repo.GetAllAsync();

    //    return data.Select(x => new Material_QualityExportRow
    //    {
    //        QualityCode = x.QualityCode,
    //        QualityName = x.QualityName,
    //    }).ToList();
    //}
    #endregion

    #region GetLookupAsync
    //public async Task<List<Material_QualityLookupDto>> GetLookupAsync()
    //{
    //    var _Quality = await _repo.GetAllAsync();

    //    return _Quality
    //        .OrderBy(x => x.QualityCode)
    //        .Select(x => new Material_QualityLookupDto
    //        {
    //            id = x.QualityCode,
    //            name = x.QualityName
    //        })
    //        .ToList();
    //}
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<Material_QualityDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<Material_QualityDto?> GetByIdAsync(string qcItem, int qcParam)
    {
        var row = await _repo.GetByIdAsync(qcItem, qcParam);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync

    public async Task<CommonResponse> CreateAsync(Material_CreateQualityDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = new Quality
            {
                        QcItem = dto.QcItem,
                        QcParam = dto.QcParam,
                        QcValue = dto.QcValue,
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
    public async Task<CommonResponse> UpdateAsync(string qcItem, int qcParam, Material_UpdateQualityDto dto)
    {
        var response = new CommonResponse();
        try
        {                    
            var entity = await _repo.GetByIdAsync(qcItem, qcParam);
            
            if (entity == null)
            {
                throw new InvalidOperationException("Quality not found.");                    
            }
                    entity.QcValue = dto.QcValue;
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
    public async Task<CommonResponse> DeleteAsync(string qcItem, int qcParam)
    {
        var response = new CommonResponse();
        try
        {
            var resData = await _repo.DeleteAsync(qcItem, qcParam);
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

    #region MapToDto
    private static Material_QualityDto MapToDto(Quality e) => new()
    {
                QcItem = e.QcItem,
                QcParam = e.QcParam,
                QcValue = e.QcValue,
    };
    #endregion
}