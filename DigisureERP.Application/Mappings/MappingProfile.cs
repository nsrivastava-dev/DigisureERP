using AutoMapper;

namespace DigisureERP.Application.Mappings;

public partial class MappingProfile : Profile
{
    public MappingProfile()
    {
        ConfigureSecurityMappings();
        ConfigureFinanceMappings();
        ConfigureGateMappings();
        ConfigureHRMSMappings();
        ConfigureMaterialMappings();
        ConfigureSalesMappings();
    }

    partial void ConfigureSecurityMappings();
    partial void ConfigureFinanceMappings();
    partial void ConfigureGateMappings();
    partial void ConfigureHRMSMappings();
    partial void ConfigureMaterialMappings();
    partial void ConfigureSalesMappings();
}