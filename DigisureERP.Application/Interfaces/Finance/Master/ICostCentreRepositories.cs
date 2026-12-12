using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Master;

namespace DigisureERP.Application.Interfaces.Finance.Master;

// ── MAIN COST HEAD ────────────────────────────────────────────
public interface IMainCostHeadRepository
{
    Task<IEnumerable<MainCostHead>>  GetAllAsync();
    Task<MainCostHead?>   GetByCodeAsync(string code);
    Task<CommonResponse>  AddAsync(MainCostHead entity);
    Task<CommonResponse>  UpdateAsync(MainCostHead entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(string code);
}

// ── DETAIL COST HEAD ──────────────────────────────────────────
public interface IDetailCostHeadRepository
{
    Task<IEnumerable<DetailCostHead>>  GetAllAsync();
    Task<DetailCostHead?>GetByCodeAsync(string code);
    Task<CommonResponse> AddAsync(DetailCostHead entity);
    Task<CommonResponse> UpdateAsync(DetailCostHead entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(string code);
}

// ── COST CENTRE ───────────────────────────────────────────────
public interface ICostCentreRepository
{
    Task<IEnumerable<CostCentre>>  GetAllAsync();
    Task<CostCentre?> GetByKeyAsync(string detailHead, short code);
    Task<CommonResponse>  AddAsync(CostCentre entity);
    Task<CommonResponse>  UpdateAsync(CostCentre entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(string detailHead, short code);
}

