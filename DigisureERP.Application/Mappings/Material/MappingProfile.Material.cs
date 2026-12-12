using AutoMapper;
using MaterialDto = DigisureERP.Application.DTOs.Material.Master;
using MaterialEntity = DigisureERP.Domain.Entities.Material.Master;

namespace DigisureERP.Application.Mappings;

public partial class MappingProfile
{
    partial void ConfigureMaterialMappings()
    {
        CreateMap<MaterialEntity.Plant, MaterialDto.PlantDto>();
        CreateMap<MaterialEntity.Material_Employee, MaterialDto.Material_EmployeeDto>();

        CreateMap<MaterialEntity.Department, MaterialDto.DepartmentDto>();

        CreateMap<MaterialEntity.Section, MaterialDto.SectionDto>();
        CreateMap<MaterialEntity.Station, MaterialDto.StationDto>();
        CreateMap<MaterialEntity.CCentre, MaterialDto.CCentreDto>();

        // == Added By Nitesh 26.06.2026
        CreateMap<MaterialEntity.ExpenseType, MaterialDto.ExpenseTypeDto>();
        CreateMap<MaterialEntity.SubStore, MaterialDto.SubStoreDto>();
        CreateMap<MaterialEntity.Location, MaterialDto.LocationDto>();

        // == Added By Nitesh 27.06.2026
        CreateMap<MaterialEntity.EnquiryPdfTerms, MaterialDto.UomDto>();

        // == Added By Nitesh 04.07.2026
        CreateMap<MaterialEntity.BudgetHead, MaterialDto.BudgetHeadDto>();
        // == Added By Nitesh 06.07.2026
        CreateMap<MaterialEntity.Parameter, MaterialDto.ParameterDto>(); 
        // == Added By Nitesh 06.07.2026
        CreateMap<MaterialEntity.TransferType, MaterialDto.TransferTypeDto>();
    }
}