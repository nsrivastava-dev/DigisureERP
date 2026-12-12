using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Application.Interfaces.Material.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Material.Master;

namespace DigisureERP.Application.Services.Material.Master;


public class DepartmentService
{
    private readonly IDepartmentRepository _repo;
    public DepartmentService(IDepartmentRepository repo) => _repo = repo;

    public Task<IEnumerable<Department>> GetAllAsync()
        => _repo.GetAllAsync();

    public Task<Department?> GetByIdAsync(string id) => _repo.GetByIdAsync(id);

    public async Task<CommonResponse> AddAsync(CreateDepartmentDto dto)
    {
        var res =new CommonResponse();
        try
        {
            var entity = new Department
            {
                DepartmentCode = dto.DepartmentCode,
                DepartmentName = dto.DepartmentName,
                DepartmentHead = dto.DepartmentHead,
            };
            var resData = await _repo.AddAsync(entity);
            if(resData!=null)
            {
                res.Success = resData.Success;
                res.Message = resData.Message;
                res.Code = resData.Code;
            }
        }
        catch (Exception ex)
        {
            res.Success = false;
            res.Message  = ex.Message;
            res.Code = "999";
        }
        return res;
    }

    public async Task<CommonResponse> UpdateAsync(string id, UpdateDepartmentDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = await _repo.GetByIdAsync(id) ?? throw new KeyNotFoundException();
            entity.DepartmentName = dto.DepartmentName;
            entity.DepartmentHead = dto.DepartmentHead;
            var resData = await _repo.UpdateAsync(entity);
            if (resData != null)
            {
                res.Success = resData.Success;
                res.Message = resData.Message;
                res.Code = resData.Code;
            }
        }
        catch(Exception ex)
        {
            res.Success = false;
            res.Message = ex.Message;
            res.Code = "999";
        }
        return res;
    }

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

    //public Task<IEnumerable<DepartmentLookupDto>> GetLookupAsync() => _repo.GetLookupAsync();

}


public class SectionService
{
    private readonly ISectionRepository _repo;
    public SectionService(ISectionRepository repo) => _repo = repo;

    public Task<IEnumerable<Section>> GetAllAsync()
        => _repo.GetAllAsync();

    public Task<Section?> GetByIdAsync(string id) => _repo.GetByIdAsync(id);

    public async Task<CommonResponse> AddAsync(CreateSectionDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = new Section
            {
                SectionCode = dto.SectionCode,
                SectionName = dto.SectionName,
                SectionDepartment = dto.SectionDepartment,
            };
            var resData = await _repo.AddAsync(entity);
            if (resData != null)
            {
                res.Success = resData.Success;
                res.Message = resData.Message;
                res.Code = resData.Code;
            }
        }
       catch(Exception ex)
        {
            res.Success = false;
            res.Message = ex.Message;
            res.Code = "999";
        }
        return res;
        
    }

    public async Task<CommonResponse> UpdateAsync(string id, UpdateSectionDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = await _repo.GetByIdAsync(id) ?? throw new KeyNotFoundException();
            entity.SectionName = dto.SectionName;
            entity.SectionDepartment = dto.SectionDepartment;
            var resData = await _repo.UpdateAsync(entity);
            if (resData != null)
            {
                res.Success = resData.Success;
                res.Message = resData.Message;
                res.Code = resData.Code;
            }
        }
        catch (Exception ex)
        {
            res.Success = false;
            res.Message = ex.Message;
            res.Code = "999";
        }
        return res;
    }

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

}


public class StationService
{
    private readonly IStationRepository _repo;
    public StationService(IStationRepository repo) => _repo = repo;

    public Task<IEnumerable<Station>> GetAllAsync()
     => _repo.GetAllAsync();

    public Task<Station?> GetByIdAsync(string id) => _repo.GetByIdAsync(id);

    public async Task<CommonResponse> AddAsync(CreateStationDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = new Station
            {
                StationCode = dto.StationCode,
                StationName = dto.StationName,
                StationSection = dto.StationSection,
                StationAccountCode = dto.StationAccountCode,
            };
            var resData = await _repo.AddAsync(entity);
            if (resData != null)
            {
                res.Success = resData.Success;
                res.Message = resData.Message;
                res.Code = resData.Code;
            }
        }
        catch (Exception ex)
        {
            res.Success = false;
            res.Message = ex.Message;
            res.Code = "999";
        }
        return res;

    }

    public async Task<CommonResponse> UpdateAsync(string id, UpdateStationDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = await _repo.GetByIdAsync(id) ?? throw new KeyNotFoundException();
            entity.StationName = dto.StationName;
            entity.StationSection = dto.StationSection;
            entity.StationAccountCode = dto.StationAccountCode;
            var resData = await _repo.UpdateAsync(entity);
            if (resData != null)
            {
                res.Success = resData.Success;
                res.Message = resData.Message;
                res.Code = resData.Code;
            }
        }
        catch (Exception ex)
        {
            res.Success = false;
            res.Message = ex.Message;
            res.Code = "999";
        }
        return res;
    }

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

}


public class CCentreService
{
    private readonly ICCentreRepository _repo;
    public CCentreService(ICCentreRepository repo) => _repo = repo;

    public Task<IEnumerable<CCentre>> GetAllAsync()
        => _repo.GetAllAsync();

    public Task<CCentre?> GetByIdAsync(string id) => _repo.GetByIdAsync(id);

    public async Task<CommonResponse> AddAsync(CreateCCentreDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = new CCentre
            {
                CostCentreCode = dto.CostCentreCode,
                CostCentreName = dto.CostCentreName,
                CostCentreStation = dto.CostCentreStation,
                CostCentreAccountCode = dto.CostCentreAccountCode,
                CostCentreCorI = dto.CostCentreCorI,
                CostCentrePlant = dto.CostCentrePlant,
                CostCentreLocked = dto.CostCentreLocked,
                CostCentreStartDate = dto.CostCentreStartDate,
                CostCentreEndDate = dto.CostCentreEndDate,
                CostCentreType = dto.CostCentreType,
                CostCentreOldCode = dto.CostCentreOldCode,
                CostCentreLongName = dto.CostCentreLongName,
                CostCentreProcess = dto.CostCentreProcess,
                CostCentreStoreAbstract = dto.CostCentreStoreAbstract,
                CostCentreConsumptionDtlCode = dto.CostCentreConsumptionDtlCode,
                CostCentreConsumptionCcCode = dto.CostCentreConsumptionCcCode
            };
            var resData = await _repo.AddAsync(entity);
            if (resData != null)
            {
                res.Success = resData.Success;
                res.Message = resData.Message;
                res.Code = resData.Code;
            }
        }
        catch (Exception ex)
        {
            res.Success = false;
            res.Message = ex.Message;
            res.Code = "999";
        }
        return res;
    }

    public async Task<CommonResponse> UpdateAsync(string id, UpdateCCentreDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = await _repo.GetByIdAsync(id) ?? throw new KeyNotFoundException();
            entity.CostCentreName = dto.CostCentreName;
            entity.CostCentreStation = dto.CostCentreStation;
            entity.CostCentreAccountCode = dto.CostCentreAccountCode;
            entity.CostCentreCorI = dto.CostCentreCorI;
            entity.CostCentrePlant = dto.CostCentrePlant;
            entity.CostCentreLocked = dto.CostCentreLocked;
            entity.CostCentreStartDate = dto.CostCentreStartDate;
            entity.CostCentreEndDate = dto.CostCentreEndDate;
            entity.CostCentreType = dto.CostCentreType;
            entity.CostCentreOldCode = dto.CostCentreOldCode;
            entity.CostCentreLongName = dto.CostCentreLongName;
            entity.CostCentreProcess = dto.CostCentreProcess;
            entity.CostCentreStoreAbstract = dto.CostCentreStoreAbstract;
            entity.CostCentreConsumptionDtlCode = dto.CostCentreConsumptionDtlCode;
            entity.CostCentreConsumptionCcCode = dto.CostCentreConsumptionCcCode;
            var resData = await _repo.UpdateAsync(entity);
            if (resData != null)
            {
                res.Success = resData.Success;
                res.Message = resData.Message;
                res.Code = resData.Code;
            }
        }
        catch (Exception ex)
        {
            res.Success = false;
            res.Message = ex.Message;
            res.Code = "999";
        }
        return res;
    }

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

}

