using AutoMapper;
using DigisureERP.Application.DTOs.Sales.Master;
using DigisureERP.Application.DTOs.Sales.Activities;
using DigisureERP.Domain.Entities.Sales.Master;
using DigisureERP.Domain.Entities.Sales.Activities;

namespace DigisureERP.Application.Mappings;

public partial class MappingProfile
{
    partial void ConfigureSalesMappings()
    {
        CreateMap<Bank, BankDto>();
        CreateMap<PartyType, PartyTypeDto>();
        CreateMap<Party, Sales_PartyDto>();
        CreateMap<ProductAccounts, Sales_ProductAccountsDto>();
        CreateMap<Product, Sales_ProductDto>();
        CreateMap<ProductGrade, Sales_ProductGradeDto>();
        CreateMap<Scrap, Sales_ScrapDto>();
        CreateMap<Stock, Sales_StockDto>();
        CreateMap<ValidRoAo, Sales_ValidRoAoDto>();
        CreateMap<SaleAdvice, SaleAdviceDto>();
    }
}