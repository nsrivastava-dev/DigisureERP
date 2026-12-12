using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Material.Master;

namespace DigisureERP.Application.Interfaces.Material.Master;


public interface IDepartmentRepository
{
    Task<IEnumerable<Department>> GetAllAsync();
    Task<Department?> GetByIdAsync(string id);
    Task<CommonResponse> AddAsync(Department entity);
    Task<CommonResponse> UpdateAsync(Department entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id);

    //Task<IEnumerable<DepartmentLookupDto>> GetLookupAsync();

}


public interface ISectionRepository
{
    Task<IEnumerable<Section>> GetAllAsync();
    Task<Section?> GetByIdAsync(string id);
    Task<CommonResponse> AddAsync(Section entity);
    Task<CommonResponse> UpdateAsync(Section entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id);

    //Task<IEnumerable<SectionLookupDto>> GetLookupAsync();

}


public interface IStationRepository
{
    Task<IEnumerable<Station>> GetAllAsync();
    Task<Station?> GetByIdAsync(string id);
    Task<CommonResponse> AddAsync(Station entity);
    Task<CommonResponse> UpdateAsync(Station entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id);

}


public interface ICCentreRepository
{

    Task<IEnumerable<CCentre>> GetAllAsync();
    Task<CCentre?> GetByIdAsync(string id);
    Task<CommonResponse> AddAsync(CCentre entity);
    Task<CommonResponse> UpdateAsync(CCentre entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id);
}

