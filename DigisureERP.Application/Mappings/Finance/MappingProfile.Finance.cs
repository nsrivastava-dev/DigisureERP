using AutoMapper;
using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;

namespace DigisureERP.Application.Mappings;

public partial class MappingProfile
{
    partial void ConfigureFinanceMappings()
    {
        CreateMap<Report_AccountMasterList, Report_AccountMasterListDto>();
    }
}