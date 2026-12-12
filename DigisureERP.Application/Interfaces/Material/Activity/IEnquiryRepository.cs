using DigisureERP.Application.DTOs.MATERIAL.Activity;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.MATERIAL.Activity;        
//==============================Application@Interfaces========================
//== AUTHOR NAME : Nitesh Srivastava
//== CREATE DATE : 27 Aug 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.MATERIAL.Activity;
public interface IEnquiryRepository
{
    Task<IEnumerable<Material_GetIndentForEnquiry>> GetIndentsForEnquiryAsync(bool ShowEnquiryGenerated =false);
    Task<IEnumerable<Material_GetIndentDetailForEnquiry>> GetIndentDetailForEnquiryAsync(int DataPeriod,int IndentNo);

    Task<CommonResponseForEnquiry> AddAsync(int? IndentDataPeriod, int? IndentNo,int? EnquiryDataPeriod,string Suppliers);

    Task<IEnumerable<Enquiry>> GetAllAsync(int? DataPeriod);
    Task<IEnumerable<Material_EnquiredSupplier>> GetEnquiredSuppliersAsync(int IndentNo, int IndentDataPeriod);
}