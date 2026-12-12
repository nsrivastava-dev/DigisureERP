using DigisureERP.Application.DTOs.Sales.Activities;
using DigisureERP.Application.Interfaces.Sales.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Sales.Activities;

//==============================Application@Services==========================
//== AUTHOR NAME : GAURAV SHUKLA
//== CREATE DATE : 16 Oct 2026
//============================================================================
namespace DigisureERP.Application.Services.Sales.Activities;

public class SugarLoadingSlipEntryService
{
    #region Initialization

    private readonly ISugarLoadingSlipEntryRepository _repo;

    public SugarLoadingSlipEntryService(ISugarLoadingSlipEntryRepository repo) => _repo = repo;

    // Insert SP khud DataPeriod 501 leta hai, isliye number / lookups bhi usi period ke
    private const short CurrentDataPeriod = 501;

    #endregion




    #region GetAllAsync

    public async Task<IEnumerable<SugarLoadingSlipListItemDto>> GetAllAsync(SugarLoadingSlipListFilterDto filter)
        => await _repo.GetAllAsync(filter);

    #endregion




    #region GetByIdAsync

    public async Task<SugarLoadingSlipDto?> GetByIdAsync(int productCode, long id)
    {
        var row = await _repo.GetByIdAsync(productCode, id);
        return row is null ? null : MapToDto(row);
    }

    #endregion


    #region CreateAsync

    public async Task<CommonResponse> CreateAsync(SugarLoadingSlipCreateDto dto)
    {
        var response = new CommonResponse();

        try
        {
            var entity = new SugarLoadingSlipEntry
            {
                ProductCode = dto.ProductCode,
                InvoiceNumber = dto.InvoiceNumber,   // final number Insert SP lock ke andar set karega
                DataPeriod = CurrentDataPeriod
            };

            ApplyDto(entity, dto);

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

    public async Task<CommonResponse> UpdateAsync(
        int productCode,
        long id,
        SugarLoadingSlipUpdateDto dto)
    {
        var response = new CommonResponse();

        try
        {
            var entity = await _repo.GetByIdAsync(productCode, id);

            if (entity == null)
            {
                throw new InvalidOperationException("Loading Slip not found.");
            }

            ApplyDto(entity, dto);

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

    public async Task<CommonResponse> DeleteAsync(int productCode, long id)
    {
        var res = new CommonResponse();

        try
        {
            var resData = await _repo.DeleteAsync(productCode, id);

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


    #region GetNextNumberAsync

    public async Task<long> GetNextNumberAsync(int productCode)
        => await _repo.GetNextNumberAsync(productCode, CurrentDataPeriod);

    #endregion


    #region Lookups

    // Pay RECD No + Dataperiod -> party, DO, deal no, agent, advice grades
    public async Task<SugarLoadingSlipPaymentReceiptLookupDto?> GetPaymentReceiptLookupAsync(
        int productCode, long paymentReceiptNo, int paymentReceiptDataPeriod)
        => await _repo.GetPaymentReceiptLookupAsync(productCode, paymentReceiptNo, paymentReceiptDataPeriod);

    // Deal No (Pay RECD No blank) -> Sale_Advice
    public async Task<SugarLoadingSlipDealLookupDto?> GetDealLookupAsync(long dealNo)
        => await _repo.GetDealLookupAsync(dealNo, CurrentDataPeriod);

    // Product_Codes + Duties
    public async Task<IEnumerable<SugarLoadingSlipDutyMasterDto>> GetDutyMasterAsync(
        int productCode, int saleType, int taxType)
        => await _repo.GetDutyMasterAsync(productCode, saleType, taxType);

    // Dropdowns
    public async Task<IEnumerable<SugarLoadingSlipLookupDto>> GetPartiesAsync()
        => await _repo.GetPartiesAsync();

    public async Task<IEnumerable<SugarLoadingSlipLookupDto>> GetStocksAsync(int productCode, int? gradeCode)
        => await _repo.GetStocksAsync(productCode, gradeCode);

    #endregion


    #region Helpers

    // Create + Update dono ka common mapping (key fields yahan nahi badalte)
    private static void ApplyDto(SugarLoadingSlipEntry entity, SugarLoadingSlipDto dto)
    {
        var grades = MapGrades(dto.Grades);
        var duties = MapDuties(dto.Duties);

        if (dto.PartyCode <= 0)
            throw new InvalidOperationException("Party is required.");

        if (grades.Count == 0 || grades.All(g => g.Quantity <= 0))
            throw new InvalidOperationException("At least one grade with quantity is required.");

        entity.InvoiceDate = dto.InvoiceDate;

        entity.PaymentReceiptNo = dto.PaymentReceiptNo;
        entity.PaymentReceiptDataPeriod = dto.PaymentReceiptDataPeriod;

        entity.DoNumber = dto.DoNumber;
        entity.DoDate = dto.DoDate;
        entity.SaleOrderNo = dto.SaleOrderNo;
        entity.RoNumber = dto.RoNumber;

        entity.PartyCode = dto.PartyCode;
        entity.AgentCode = dto.AgentCode;
        entity.ConsigneePartyCode = dto.ConsigneePartyCode;
        entity.OrganisationPartyCode = dto.OrganisationPartyCode;
        entity.TransporterCode = dto.TransporterCode;

        entity.SaleType = dto.SaleType;
        entity.TaxType = dto.TaxType;
        entity.IsDutyFree = dto.IsDutyFree;
        entity.IsRoad = dto.IsRoad;
        entity.IsDelivered = dto.IsDelivered;

        entity.VehicleNo = dto.VehicleNo;
        entity.Gross = dto.Gross;
        entity.Tare = dto.Tare;
        entity.CounterFrom = dto.CounterFrom;
        entity.CounterTo = dto.CounterTo;
        entity.PerTankWeight = dto.PerTankWeight;
        entity.NikashiTime = dto.NikashiTime;
        entity.PariwahanTime = dto.PariwahanTime;
        entity.PariwahanMarg = dto.PariwahanMarg;

        entity.Destination = dto.Destination;
        entity.Distance = dto.Distance;
        entity.TransporterAmount = dto.TransporterAmount;

        entity.TcsApplicableValue = dto.TcsApplicableValue;
        entity.TcsValue = dto.TcsValue;
        entity.PenaltyChangeReason = dto.PenaltyChangeReason;

        // Browser ka total nahi, grades / duties ka sum server par nikalo
        // VB6 SetAmount: Total = Amount + Tot. Duty + Transporter Amount (Sugar mein TCS nahi judta, Round Off comment hai = 0)
        entity.Amount = SumAmount(grades);
        entity.TotalAmount = Math.Round(entity.Amount + SumDuties(duties) + (dto.TransporterAmount ?? 0m), 2);

        entity.Grades = grades;
        entity.Duties = duties;
    }

    private static List<SugarLoadingSlipGrade> MapGrades(IEnumerable<SugarLoadingSlipGradeDto>? grades)
        => (grades ?? Enumerable.Empty<SugarLoadingSlipGradeDto>())
            .Select(grade => new SugarLoadingSlipGrade
            {
                SrNo = grade.SrNo,
                GradeCode = grade.GradeCode,
                StockCode = grade.StockCode,
                Units = grade.Units,
                Quantity = grade.Quantity,
                Rate = grade.Rate,
                Season = grade.Season,
                Brix = grade.Brix,
                Pol = grade.Pol
            }).ToList();

    private static List<SugarLoadingSlipDuty> MapDuties(IEnumerable<SugarLoadingSlipDutyDto>? duties)
        => (duties ?? Enumerable.Empty<SugarLoadingSlipDutyDto>())
            .Select(duty => new SugarLoadingSlipDuty
            {
                DutyCode = duty.DutyCode,
                Amount = duty.Amount
            }).ToList();

    private static decimal SumAmount(IEnumerable<SugarLoadingSlipGrade> grades)
        => Math.Round(grades.Sum(g => g.Quantity * g.Rate), 2);

    private static decimal SumDuties(IEnumerable<SugarLoadingSlipDuty> duties)
        => Math.Round(duties.Sum(d => d.Amount), 2);

    #endregion


    #region MapToDto

    private static SugarLoadingSlipDto MapToDto(SugarLoadingSlipEntry e) => new()
    {
        ProductCode = e.ProductCode,
        InvoiceNumber = e.InvoiceNumber,
        DataPeriod = e.DataPeriod,
        InvoiceDate = e.InvoiceDate,

        PaymentReceiptNo = e.PaymentReceiptNo,
        PaymentReceiptDataPeriod = e.PaymentReceiptDataPeriod,

        DoNumber = e.DoNumber,
        DoDate = e.DoDate,
        SaleOrderNo = e.SaleOrderNo,
        RoNumber = e.RoNumber,

        PartyCode = e.PartyCode,
        PartyName = e.PartyName,
        AgentCode = e.AgentCode,
        AgentName = e.AgentName,
        ConsigneePartyCode = e.ConsigneePartyCode,
        ConsigneePartyName = e.ConsigneePartyName,
        OrganisationPartyCode = e.OrganisationPartyCode,
        OrganisationPartyName = e.OrganisationPartyName,
        TransporterCode = e.TransporterCode,
        TransporterName = e.TransporterName,

        SaleType = e.SaleType,
        TaxType = e.TaxType,
        IsDutyFree = e.IsDutyFree,
        IsRoad = e.IsRoad,
        IsDelivered = e.IsDelivered,

        VehicleNo = e.VehicleNo,
        Gross = e.Gross,
        Tare = e.Tare,
        CounterFrom = e.CounterFrom,
        CounterTo = e.CounterTo,
        PerTankWeight = e.PerTankWeight,
        NikashiTime = e.NikashiTime,
        PariwahanTime = e.PariwahanTime,
        PariwahanMarg = e.PariwahanMarg,

        Destination = e.Destination,
        Distance = e.Distance,
        TransporterAmount = e.TransporterAmount,

        Amount = e.Amount,
        TotalAmount = e.TotalAmount,
        TcsApplicableValue = e.TcsApplicableValue,
        TcsValue = e.TcsValue,
        PenaltyChangeReason = e.PenaltyChangeReason,

        Grades = e.Grades?.Select(grade => new SugarLoadingSlipGradeDto
        {
            SrNo = grade.SrNo,
            GradeCode = grade.GradeCode,
            GradeName = grade.GradeName,
            StockCode = grade.StockCode,
            StockName = grade.StockName,
            Units = grade.Units,
            Quantity = grade.Quantity,
            Rate = grade.Rate,
            Season = grade.Season,
            Brix = grade.Brix,
            Pol = grade.Pol
        }).ToList() ?? new List<SugarLoadingSlipGradeDto>(),

        Duties = e.Duties?.Select(duty => new SugarLoadingSlipDutyDto
        {
            DutyCode = duty.DutyCode,
            DutyName = duty.DutyName,
            Amount = duty.Amount,
            IsEditable = duty.IsEditable
        }).ToList() ?? new List<SugarLoadingSlipDutyDto>()
    };

    #endregion
}
