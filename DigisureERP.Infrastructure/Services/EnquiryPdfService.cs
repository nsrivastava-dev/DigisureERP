using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Application.DTOs.MATERIAL.Activity;
using DigisureERP.Application.Interfaces.MATERIAL.Activity;
using DigisureERP.Domain.Entities.Material.Master;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Infrastructure.Services
{
    public class EnquiryPdfService : IEnquiryPdfService
    {
        public byte[] GenerateEnquiryPdf(
            string enquiryNo,
            DateTime enquiryDate,
            int indentNo,
            string supplierCode,
            string supplierName,
            IEnumerable<Material_GetIndentDetailForEnquiry> items,
            EnquiryConfiguration enqConfig,
        IEnumerable<EnquiryPdfTerms> terms)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var itemList = items.ToList();

            return Document.Create(document =>
            {
                document.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(9));

                    page.Header().Column(column =>
                    {
                        column.Item().AlignCenter()
                            .Text(enqConfig.CompanyName)
                            .FontSize(17).Bold();

                        column.Item().AlignCenter()
                            .Text(enqConfig.CompanyAddress)
                            .FontSize(9);

                        column.Item().AlignCenter()
                            .Text($"Purchase e-mail : {enqConfig.PurchaseEmail} e-mail : {enqConfig.GeneralEmail}")
                            .FontSize(9);

                         column.Item().AlignCenter()
                            .Text(enqConfig.ContactNumbers)
                            .FontSize(9);
                        column.Item().AlignCenter()
                            .Text($"GST : {enqConfig.GstNumber} PAN : {enqConfig.PanNumber}")
                            .FontSize(8);

                       



                        column.Item().PaddingTop(8).LineHorizontal(1);

                        column.Item().PaddingTop(8).AlignCenter()
                            .Text(enqConfig.DocumentTitle)
                            .FontSize(14).Bold();
                    });

                    page.Content().PaddingVertical(12).Column(column =>
                    {
                        column.Spacing(8);

                        column.Item().Border(1).Padding(8).Column(details =>
                        {
                            details.Item().Text($"Enquiry No: {enquiryNo}");
                            details.Item().Text(
                                $"Enquiry Date: {enquiryDate:dd-MMM-yyyy}");
                            details.Item().Text($"Indent No: {indentNo}");
                            details.Item().Text($"Vendor Code: {supplierCode}");
                            details.Item().Text($"Vendor Name: {supplierName}");
                        });

                        column.Item().Text(
                            enqConfig.QuotationInstruction);

                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(28);
                                columns.ConstantColumn(75);
                                columns.RelativeColumn(3);
                                columns.ConstantColumn(45);
                                columns.ConstantColumn(55);
                                columns.ConstantColumn(45);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Element(HeaderCell).Text("S.No");
                                header.Cell().Element(HeaderCell).Text("Item Code");
                                header.Cell().Element(HeaderCell).Text("Description");
                                header.Cell().Element(HeaderCell).Text("Unit");
                                header.Cell().Element(HeaderCell).Text("Qty");
                                header.Cell().Element(HeaderCell).Text("Due Date");
                            });

                            var serial = 1;

                            foreach (var item in itemList)
                            {
                                table.Cell().Element(BodyCell)
                                    .Text(serial++.ToString());

                                table.Cell().Element(BodyCell)
                                    .Text(item.ItemCode ?? "");

                                table.Cell().Element(BodyCell)
                                    .Text(item.ItemName ?? "");

                                table.Cell().Element(BodyCell)
                                    .Text(item.Uom ?? "");

                                table.Cell().Element(BodyCell)
                                    .AlignRight()
                                    .Text(item.OrderQuantity.ToString());
                                table.Cell().Element(BodyCell)
                                    .Text("");
                            }
                        });

                        column.Item().PaddingTop(10).Text("Terms & Conditions")
                            .Bold().FontSize(11);

                        var activeTerms = terms?
    .Where(t => t.IsActive)
    .OrderBy(t => t.TermNumber)
    .ToList() ?? new List<EnquiryPdfTerms>();

                        foreach (var term in activeTerms)
                        {
                            column.Item().Row(row =>
                            {
                                row.ConstantItem(25)
                                    .Text($"{term.TermNumber}.");

                                row.RelativeItem()
                                    .Text(term.TermText ?? "");
                            });
                        }

                        column.Item().PaddingTop(20).AlignLeft()
                           .Text(enqConfig.EnclosureText).Bold();
                        column.Item().PaddingTop(20).AlignLeft()
                           .Text(enqConfig.ThankingText).Bold();


                        column.Item().PaddingTop(20).AlignRight()
                            .Text(enqConfig.ClosingText).Bold();
                        column.Item().PaddingTop(20).AlignRight()
                            .Text(enqConfig.SignatureCompanyText).Bold();

                        column.Item().PaddingTop(25).AlignRight()
                            .Text(enqConfig.SignatureDesignation);
                    });

                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.Span("Enquiry No: ");
                        text.Span(enquiryNo).Bold();
                        text.Span("  |  Page ");
                        text.CurrentPageNumber();
                        text.Span(" of ");
                        text.TotalPages();
                    });
                });
            }).GeneratePdf();
        }

        private static IContainer HeaderCell(IContainer container)
        {
            return container
                .Background(Colors.Grey.Lighten2)
                .Border(1)
                .Padding(5)
                .DefaultTextStyle(x => x.Bold());
        }

        private static IContainer BodyCell(IContainer container)
        {
            return container
                .Border(1)
                .Padding(4);
        }
    }
}
