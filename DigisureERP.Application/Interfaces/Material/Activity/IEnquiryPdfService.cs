using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Application.DTOs.MATERIAL.Activity;
using DigisureERP.Domain.Entities.Material.Master;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Application.Interfaces.MATERIAL.Activity
{
  public interface IEnquiryPdfService
{
    byte[] GenerateEnquiryPdf(
        string enquiryNo,
        DateTime enquiryDate,
        int indentNo,
        string supplierCode,
        string supplierName,
        IEnumerable<Material_GetIndentDetailForEnquiry> items,
        EnquiryConfiguration enqConfig,
        IEnumerable<EnquiryPdfTerms> terms
        );
}
}
