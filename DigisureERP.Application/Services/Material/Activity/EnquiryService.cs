
using System.Net;
using System.Text;
using System.Text.Json;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.MATERIAL.Activity;
using DigisureERP.Application.Interfaces;
using DigisureERP.Application.Interfaces.Material.Master;
using DigisureERP.Application.Interfaces.MATERIAL.Activity;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.MATERIAL.Activity;

namespace DigisureERP.Application.Services.MATERIAL.Activity;

public class EnquiryService
{
    #region Initialization

    private readonly IEnquiryRepository _repo;
    private readonly IMaterialSupplierRepository _supplierrepo;
    private readonly IEmailService _emailService;
    private readonly IEmailTemplateRepository _emailTemplateRepository;
    private readonly IEnquiryConfigurationRepository _enquiryConfigurationRepository;
    private readonly IEnquiryPdfTermsRepository _enquiryPdfTermsRepository;
    private readonly IEnquiryPdfService _enquiryPdfService;

    public EnquiryService(
        IEnquiryRepository repo,
        IMaterialSupplierRepository supplierrepo,
        IEmailService emailService,
        IEmailTemplateRepository emailTemplateRepository,
        IEnquiryConfigurationRepository enquiryConfigurationRepository,
        IEnquiryPdfTermsRepository enquiryPdfTermsRepository,
        IEnquiryPdfService enquiryPdfService)
    {
        _repo = repo;
        _supplierrepo = supplierrepo;
        _emailService = emailService;
        _emailTemplateRepository = emailTemplateRepository;
        _enquiryConfigurationRepository = enquiryConfigurationRepository;
        _enquiryPdfTermsRepository = enquiryPdfTermsRepository;
        _enquiryPdfService = enquiryPdfService;
    }

    #endregion

    #region Get Indents For Enquiry

    public async Task<IEnumerable<Material_GetIndentForEnquiry>>
        GetIndentsForEnquiryAsync(bool ShowEnquiryGenerated = false)
    {
        return await _repo.GetIndentsForEnquiryAsync(ShowEnquiryGenerated);
    }

    #endregion


    #region Get Indent Details For Enquiry

    public async Task<IEnumerable<Material_GetIndentDetailForEnquiry>>
        GetIndentDetailForEnquiryAsync(int DataPeriod, int IndentNo)
    {
        return await _repo.GetIndentDetailForEnquiryAsync(
            DataPeriod,
            IndentNo);
    }

    #endregion

    #region Create Enquiry

    public async Task<CommonResponseForEnquiry> CreateAsync(
        Material_CreateEnquiryDto dto)
    {
        var response = new CommonResponseForEnquiry();

        // STEP 1: Create enquiry in database.
        try
        {
            var resData = await _repo.AddAsync(
                dto.IndentDataPeriod,
                dto.IndentNo,
                dto.EnquiryDataPeriod,
                dto.Suppliers);

            if (resData == null)
            {
                response.Code = "999";
                response.Success = false;
                response.Message = "Unable to create enquiry.";

                return response;
            }

            response = resData;

            if (!response.Success)
                return response;
        }
        catch (Exception ex)
        {
            response.Code = "999";
            response.Success = false;
            response.Message = ex.Message;

            return response;
        }

        // STEP 2: Process supplier emails after successful creation.
        // Email errors must not undo the created enquiry.
        try
        {
            var sent = new List<string>();
            var failed = new List<string>();

            // Get active email template.
            var template =
                await _emailTemplateRepository.GetByKeyAsync("enquiry");

            if (template == null ||
                !template.IsActive ||
                string.IsNullOrWhiteSpace(template.BodyHtml))
            {
                AppendResponseMessage(
                    response,
                    "Enquiry created, but email not sent: active enquiry template not found.");

                return response;
            }

            if (string.IsNullOrWhiteSpace(template.Subject))
            {
                AppendResponseMessage(
                    response,
                    "Enquiry created, but email not sent: template subject is empty.");

                return response;
            }

            // The stored procedure must return the generated enquiry
            // numbers in EnquiryNumbersJson.
            if (string.IsNullOrWhiteSpace(response.EnquiryNumbersJson))
            {
                AppendResponseMessage(
                    response,
                    "Enquiry created, but email not sent: generated enquiry numbers were not returned by the repository.");

                return response;
            }

            var createdEnquiries =
                JsonSerializer.Deserialize<List<CreatedEnquiryInfo>>(
                    response.EnquiryNumbersJson,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }) ?? new List<CreatedEnquiryInfo>();

            if (createdEnquiries.Count == 0)
            {
                AppendResponseMessage(
                    response,
                    "Enquiry created, but email not sent: no generated enquiry numbers were returned.");

                return response;
            }

            // Fetch all indent items once.
            var indentDetails = (
                await _repo.GetIndentDetailForEnquiryAsync(Convert.ToInt32(dto.IndentDataPeriod),Convert.ToInt32(dto.IndentNo))
            ).ToList();

            var enqConfig = (await _enquiryConfigurationRepository.GetAllAsync()).FirstOrDefault();
            var terms = (await _enquiryPdfTermsRepository.GetAllAsync()).ToList();

            if (indentDetails.Count == 0)
            {
                AppendResponseMessage(
                    response,
                    "Enquiry created, but email not sent: no indent items found.");

                return response;
            }

            // Existing supporting document names.
            var documents = indentDetails
                .Where(x => !string.IsNullOrWhiteSpace(x.DocumentName))
                .Select(x => x.DocumentName!.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var fromName = "DigisureERP";

            // Process each supplier/enquiry number returned by SQL.
            var processed = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            foreach (var created in createdEnquiries)
            {
                var supplierCode = created.SupplierCode?.Trim();

                if (string.IsNullOrWhiteSpace(supplierCode))
                    continue;

                // Avoid duplicate emails for the same supplier/enquiry.
                var key = $"{created.EnquiryDataPeriod}:{created.EnquiryNo}:{supplierCode}";

                if (!processed.Add(key))
                    continue;

                var supplierName = supplierCode;

                try
                {
                    // Get supplier information.
                    var supplier =
                        await _supplierrepo.GetByIdAsync(supplierCode);

                    if (supplier == null)
                    {
                        failed.Add(
                            $"{supplierCode}: supplier not found.");

                        continue;
                    }

                    supplierName = supplier.SpName ?? supplierCode;

                    if (string.IsNullOrWhiteSpace(supplier.SpEmail))
                    {
                        failed.Add(
                            $"{supplierName}: email address not available.");

                        continue;
                    }

                    // Use the exact Enquiry Number generated by SQL.
                    var enquiryNo = created.EnquiryNo.ToString();

                    // Generate a new PDF for this supplier at runtime.
                    var enquiryPdf = _enquiryPdfService.GenerateEnquiryPdf(
                        enquiryNo,
                        DateTime.Now,
                        Convert.ToInt32(dto.IndentNo),
                        supplierCode,
                        supplierName,
                        indentDetails,
                        enqConfig,
                        terms);

                    if (enquiryPdf == null || enquiryPdf.Length == 0)
                    {
                        failed.Add(
                            $"{supplierName}: generated enquiry PDF is empty.");

                        continue;
                    }

                    // Render email using the same enquiry number.
                    var emailBody = RenderEnquiryTemplate(
                        template,
                        indentDetails,
                        supplierCode,
                        supplierName,
                        Convert.ToInt32(dto.IndentNo),
                        fromName,
                        documents.Count > 0,
                        enquiryNo);

                    // Attach existing documents and generated PDF together.
                    await _emailService.SendEmailWithDocumentsAsync(
                        supplier.SpEmail.Trim(),
                        supplierName,
                        template.Subject,
                        emailBody,
                        documents,
                        enquiryPdf,
                        $"Enquiry_{enquiryNo}.pdf");

                    sent.Add($"{supplierName} (Enquiry No: {enquiryNo})");
                }
                catch (Exception ex)
                {
                    failed.Add(
                        $"{supplierName}, Enquiry No {created.EnquiryNo}: {ex.Message}");
                }
            }

            if (sent.Count > 0)
            {
                AppendResponseMessage(
                    response,
                    $"Email sent successfully to: {string.Join(", ", sent)}.");
            }

            if (failed.Count > 0)
            {
                AppendResponseMessage(
                    response,
                    $"Email sending failed: {string.Join(" | ", failed)}");
            }

            if (sent.Count == 0 && failed.Count == 0)
            {
                AppendResponseMessage(
                    response,
                    "Enquiry created, but no supplier emails were processed.");
            }
        }
        catch (Exception ex)
        {
            AppendResponseMessage(
                response,
                $"Enquiry created successfully, but email processing failed: {ex.Message}");
        }

        return response;
    }

    #endregion

    #region Get All Enquiries

    public async Task<IEnumerable<Material_GetAllEnquiryDto>>
        GetAllAsync(int? DataPeriod)
    {
        return (await _repo.GetAllAsync(DataPeriod))
            .Select(MapToDto);
    }

    #endregion

    #region Map To DTO

    private static Material_GetAllEnquiryDto MapToDto(Enquiry e) => new()
    {
        DataPeriod = e.DataPeriod,
        EnquiryNo = e.EnquiryNo,
        ItemCode = e.ItemCode,
        ItemName = e.ItemName,
        Quantity = e.Quantity,
        SupplierCode = e.SupplierCode,
        SupplierName = e.SupplierName,
        EnquiryDate = e.EnquiryDate,
        IndentDataPeriod = e.IndentDataPeriod,
        IndentNo = e.IndentNo,
        Narration = e.Narration,
        EnquiryType = e.EnquiryType
    };

    #endregion

    #region Build Items HTML Table

    private static string BuildItemsTable(
        IEnumerable<Material_GetIndentDetailForEnquiry> items)
    {
        var sb = new StringBuilder();

        sb.Append("""
            <table width="100%" cellpadding="0" cellspacing="0" border="0"
                   style="border-collapse:collapse;font-size:12px;border:1px solid #dce4ef;">
                <thead>
                    <tr style="background-color:#173b70;color:#ffffff;">
                        <th align="left" style="padding:12px 8px;">Item Code</th>
                        <th align="left" style="padding:12px 8px;">Description</th>
                        <th align="left" style="padding:12px 8px;">UOM</th>
                        <th align="right" style="padding:12px 8px;">Quantity</th>
                        <th align="left" style="padding:12px 8px;">Remarks</th>
                    </tr>
                </thead>
                <tbody>
            """);

        foreach (var item in items)
        {
            sb.Append("<tr>");

            sb.Append(
                $"<td style=\"padding:11px 8px;border-bottom:1px solid #e5eaf1;\">{WebUtility.HtmlEncode(item.ItemCode)}</td>");

            sb.Append(
                $"<td style=\"padding:11px 8px;border-bottom:1px solid #e5eaf1;\">{WebUtility.HtmlEncode(item.ItemName)}</td>");

            sb.Append(
                $"<td style=\"padding:11px 8px;border-bottom:1px solid #e5eaf1;\">{WebUtility.HtmlEncode(item.Uom)}</td>");

            sb.Append(
                $"<td align=\"right\" style=\"padding:11px 8px;border-bottom:1px solid #e5eaf1;font-weight:bold;\">{item.OrderQuantity}</td>");

            sb.Append(
                $"<td style=\"padding:11px 8px;border-bottom:1px solid #e5eaf1;\">{WebUtility.HtmlEncode(item.Narration)}</td>");

            sb.Append("</tr>");
        }

        sb.Append("""
                </tbody>
            </table>
            """);

        return sb.ToString();
    }

    #endregion

    #region Render Email Template

    private static string RenderEnquiryTemplate(
        EmailTemplate template,
        IEnumerable<Material_GetIndentDetailForEnquiry> items,
        string supplierCode,
        string supplierName,
        int indentNo,
        string fromName,
        bool hasSupportingDocuments,
        string enquiryNo)
    {
        var html = template.BodyHtml;

        var replacements = new Dictionary<string, string>
        {
            ["{{LOGO_BLOCK}}"] = string.Empty,

            ["{{FROM_NAME}}"] =
                WebUtility.HtmlEncode(fromName),

            ["{{GREETING}}"] =
                $"Dear {WebUtility.HtmlEncode(supplierName)},",

            ["{{ENQUIRY_NO}}"] =
                WebUtility.HtmlEncode(enquiryNo),

            ["{{ENQUIRY_DATE}}"] =
                DateTime.Now.ToString("dd-MMM-yyyy"),

            ["{{INDENT_NO}}"] =
                indentNo.ToString(),

            ["{{SUPPLIER_CODE}}"] =
                WebUtility.HtmlEncode(supplierCode),

            ["{{SUPPLIER_NAME}}"] =
                WebUtility.HtmlEncode(supplierName),

            ["{{QUOTATION_DUE_DATE_ROW}}"] =
                string.Empty,

            ["{{CONTACT_PERSON_ROW}}"] =
                string.Empty,

            ["{{ITEMS_TABLE}}"] =
                BuildItemsTable(items),

            ["{{ATTACHMENT_MESSAGE}}"] = hasSupportingDocuments
                ? "The generated enquiry PDF and supporting documents are attached."
                : "The generated enquiry PDF is attached."
        };

        foreach (var replacement in replacements)
        {
            html = html.Replace(
                replacement.Key,
                replacement.Value,
                StringComparison.Ordinal);
        }

        return html;
    }

    #endregion

    #region Append Response Message

    private static void AppendResponseMessage(
        CommonResponseForEnquiry response,
        string message)
    {
        response.Message = string.IsNullOrWhiteSpace(response.Message)
            ? message
            : response.Message + Environment.NewLine + message;
    }

    #endregion

    #region Created Enquiry Result

    private sealed class CreatedEnquiryInfo
    {
        public int EnquiryDataPeriod { get; set; }

        public int EnquiryNo { get; set; }

        public string SupplierCode { get; set; } = string.Empty;
    }

    #endregion

    #region GetEnquiredSuppliersAsync
    public async Task<IEnumerable<Material_EnquiredSupplier>> GetEnquiredSuppliersAsync(int IndentNo, int IndentDataPeriod)
    {
        return await _repo.GetEnquiredSuppliersAsync(IndentNo, IndentDataPeriod);
    }

    #endregion
}
