using DigisureERP.ReportRenderer;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace DigisureERP.UI.Services
{
    public partial class DefinationHelper
    {

        #region Finance Reports

        #region Direct Purchase
        public ReportDefinition BuildDirectPurchaseReportDefinition()
        {
            var def = new ReportDefinition
            {
                Headers =
                [
                    new ReportTextLine
                    {
                        Text = _clientName,
                        Align = TextAlign.Center
                    },
                    new ReportTextLine
                    {
                        Text = "Direct Purchase",
                        Align = TextAlign.Center
                    }
                ],

                DetailLinesPerRecord = 1,

                PageSettings = new PageSettings
                {
                    PageLength = 67,
                    PageWidth = 125,
                    TopMargin = 2,
                    BottomMargin = 2,

                    ShowColumnSeparator = true,
                    ShowRowSeparator = false,
                    ShowColumnHeaderSeparator = true,

                    ShowPageTotal = false,
                    ShowRecordCount = true,
                    ShowGroupTotal = false,
                    ShowGrandTotal = true
                }
            };

            def.Columns.AddRange(BuildDirectPurchaseColumns());

            //def.GroupBy.Add(new GroupDefinition
            //{
            //    GroupName = "Account Ledger",
            //    KeySelector = row =>
            //    {
            //        var dr = (DataRow)row;

            //        return $"{dr["AccountLedgerCode"]} - {dr["AccountLedgerCodeName"]}";
            //    }
            //});
            return def;
        }

        public List<ReportColumn> BuildDirectPurchaseColumns()
        {
            int count = 1;
            return
            [
                ReportDefHelper.GetReportColumn("Voucher Number","VoucherNumber",count++),
                ReportDefHelper.GetReportColumn("Voucher Date","VoucherDate",count++),
                ReportDefHelper.GetReportColumn("Voucher Type","VoucherType",count++),
                ReportDefHelper.GetReportColumn("Vendor Code","VendorCode",count++),
                ReportDefHelper.GetReportColumn("Vendor Name","VendorName",count++),
                ReportDefHelper.GetReportColumn("Gst No","GSTNo",count++),
                ReportDefHelper.GetReportColumn("Bill No","BillNo",count++),
                ReportDefHelper.GetReportColumn("Bill Date","BillDate",count++),
                ReportDefHelper.GetReportColumn("Ledger Code","LedgerCode",count++),
                ReportDefHelper.GetReportColumn("Ledger Name","LedgerName",count++),
                ReportDefHelper.GetReportColumn("Taxable Value","TaxableValue",count++,isTotal:true),
                ReportDefHelper.GetReportColumn("Cgst Value","CGSTValue",count++,isTotal:true),
                ReportDefHelper.GetReportColumn("Sgst Value","SGSTValue",count++,isTotal:true),
                ReportDefHelper.GetReportColumn("Igst Value","IGSTValue",count++,isTotal:true),
                ReportDefHelper.GetReportColumn("Total Value","TotalValue",count++,isTotal:true),
                ReportDefHelper.GetReportColumn("Narration Line-1","NarrationLine1",count++),
                ReportDefHelper.GetReportColumn("Narration Line-2","NarrationLine2",count++),
                ReportDefHelper.GetReportColumn("Narration Line-3","NarrationLine3",count++),


            ];
        }

        #endregion

        #region Sale Register
        public ReportDefinition BuildSalesRegisterReportDefinition()
        {
            var def = new ReportDefinition
            {
                Headers =
                [
                    new ReportTextLine
                    {
                        Text = _clientName,
                        Align = TextAlign.Center
                    },
                    new ReportTextLine
                    {
                        Text = "Sale Register",
                        Align = TextAlign.Center
                    }
                ],

                DetailLinesPerRecord = 1,

                PageSettings = new PageSettings
                {
                    PageLength = 67,
                    PageWidth = 125,
                    TopMargin = 2,
                    BottomMargin = 2,

                    ShowColumnSeparator = true,
                    ShowRowSeparator = false,
                    ShowColumnHeaderSeparator = true,

                    ShowPageTotal = false,
                    ShowRecordCount = true,
                    ShowGroupTotal = false,
                    ShowGrandTotal = true
                }
            };

            def.Columns.AddRange(BuildSalesRegisterColumns());

            //def.GroupBy.Add(new GroupDefinition
            //{
            //    GroupName = "Account Ledger",
            //    KeySelector = row =>
            //    {
            //        var dr = (DataRow)row;

            //        return $"{dr["AccountLedgerCode"]} - {dr["AccountLedgerCodeName"]}";
            //    }
            //});
            return def;
        }

        private List<ReportColumn> BuildSalesRegisterColumns()
        {
            int count = 1;
            return
            [
               ReportDefHelper.GetReportColumn("Month", "Month", count++),
               ReportDefHelper.GetReportColumn("Inv Type", "InvType", count++),
               ReportDefHelper.GetReportColumn("Loading Slip No.", "LoadingSlipNo", count++ , Align:TextAlign.Center),
               ReportDefHelper.GetReportColumn("Invoice Number", "InvoiceNumber", count++),
               ReportDefHelper.GetReportColumn("Inv Date", "InvDate", count++),
               ReportDefHelper.GetReportColumn("Inv Time", "InvTime", count++),
               
               ReportDefHelper.GetReportColumn("Accounting Doc No", "AccountingDocNo", count++),
               ReportDefHelper.GetReportColumn("Accounting Doc Date", "AccountingDocDate", count++),
               
               ReportDefHelper.GetReportColumn("Customer Code", "CustomerCode", count++),
               ReportDefHelper.GetReportColumn("Customer Name", "CustomerName", count++),
               ReportDefHelper.GetReportColumn("Ship To Party (Name)", "ShipToPartyName", count++),
               ReportDefHelper.GetReportColumn("City", "City", count++),
               ReportDefHelper.GetReportColumn("State", "State", count++),
               ReportDefHelper.GetReportColumn("Customer GSTIN", "CustomerGSTIN", count++),
               
               ReportDefHelper.GetReportColumn("Mat Code(Inv)", "MatCodeInv", count++),
               ReportDefHelper.GetReportColumn("Mat Des(Inv)", "MatDesInv", count++),
               ReportDefHelper.GetReportColumn("HSN Code", "HSNCODE", count++),
               
               ReportDefHelper.GetReportColumn("Delivery Qty.", "DeliveryQty", count++, isTotal: true , Align:TextAlign.Right),
               ReportDefHelper.GetReportColumn("Invoice Rate", "InvoiceRate", count++),
               ReportDefHelper.GetReportColumn("Assbl Value(Inv)", "AssblValueInv", count++, isTotal: true, Align:TextAlign.Right),
               ReportDefHelper.GetReportColumn("Insurance", "Insurance", count++, isTotal: true, Align:TextAlign.Right),
               
               ReportDefHelper.GetReportColumn("CGST RATE", "CGSTRate", count++),
               ReportDefHelper.GetReportColumn("CGST Amount", "CGSTAmount", count++, isTotal: true, Align:TextAlign.Right),
               
               ReportDefHelper.GetReportColumn("SGST RATE", "SGSTRate", count++),
               ReportDefHelper.GetReportColumn("SGST Amount", "SGSTAmount", count++, isTotal: true, Align:TextAlign.Right),
               
               ReportDefHelper.GetReportColumn("IGST RATE", "IGSTRate", count++),
               ReportDefHelper.GetReportColumn("IGST Amount", "IGSTAmount", count++, isTotal: true, Align:TextAlign.Right),
               
               ReportDefHelper.GetReportColumn("TCS Rate", "TCSRate", count++),
               ReportDefHelper.GetReportColumn("TCS Amt", "TCSAmt", count++),
               ReportDefHelper.GetReportColumn("TCS 26H", "TCS26H", count++, isTotal: true, Align:TextAlign.Right),
               
               ReportDefHelper.GetReportColumn("Net Value / inv amt", "NetValueInvAmt", count++, isTotal: true, Align:TextAlign.Right),
               ReportDefHelper.GetReportColumn("Total INV With TCS", "TotalINVWithTCS", count++, isTotal: true, Align:TextAlign.Right),
               
               ReportDefHelper.GetReportColumn("Delivery Vehicle No", "DeliveryVehicleNo", count++),
               ReportDefHelper.GetReportColumn("Storage Location", "StorageLocation", count++),
               ReportDefHelper.GetReportColumn("Batch", "Batch", count++),
               
               ReportDefHelper.GetReportColumn("Sales Order Number", "SalesOrderNumber", count++),
               //ReportDefHelper.GetReportColumn("Order Qty", "OrderQty", count++, isTotal: true),
               
               ReportDefHelper.GetReportColumn("Master Agent Name", "MasterAgentName", count++),
               ReportDefHelper.GetReportColumn("GL ACCOUNT", "GLAccount", count++),
               ReportDefHelper.GetReportColumn("GL Description", "GLDescription", count++),

            ];
        }

        #endregion

        #region Purchase Register
        public ReportDefinition BuildPurchaseRegisterReportDefinition()
        {
            var def = new ReportDefinition
            {
                Headers =
                [
                    new ReportTextLine
                    {
                        Text = _clientName,
                        Align = TextAlign.Center
                    },
                    new ReportTextLine
                    {
                        Text = "Purchase Register",
                        Align = TextAlign.Center
                    }
                ],

                DetailLinesPerRecord = 1,

                PageSettings = new PageSettings
                {
                    PageLength = 67,
                    PageWidth = 125,
                    TopMargin = 2,
                    BottomMargin = 2,

                    ShowColumnSeparator = true,
                    ShowRowSeparator = false,
                    ShowColumnHeaderSeparator = true,

                    ShowPageTotal = false,
                    ShowRecordCount = true,
                    ShowGroupTotal = false,
                    ShowGrandTotal = true
                }
            };

            def.Columns.AddRange(BuildPurchaseRegisterColumns());

            //def.GroupBy.Add(new GroupDefinition
            //{
            //    GroupName = "Account Ledger",
            //    KeySelector = row =>
            //    {
            //        var dr = (DataRow)row;

            //        return $"{dr["AccountLedgerCode"]} - {dr["AccountLedgerCodeName"]}";
            //    }
            //});
            return def;
        }

        private List<ReportColumn> BuildPurchaseRegisterColumns()
        {
            int count = 1;
            return
            [
             ReportDefHelper.GetReportColumn("Return Month", "ReturnMonth", count++),
                ReportDefHelper.GetReportColumn("Document Type", "DocumentType", count++),
                ReportDefHelper.GetReportColumn("GI No", "GINo", count++),
                ReportDefHelper.GetReportColumn("GI Date", "GIDate", count++),
                ReportDefHelper.GetReportColumn("Accounting Document Number", "AccountingDocumentNumber", count++),
                ReportDefHelper.GetReportColumn("Accounting Document Date", "AccountingDocumentDate", count++),
                ReportDefHelper.GetReportColumn("PO No", "PONo", count++),
                ReportDefHelper.GetReportColumn("PO Date", "PODate", count++),
                ReportDefHelper.GetReportColumn("Vendor/Invoicing Party Code", "VendorInvoicingPartyCode", count++),
                ReportDefHelper.GetReportColumn("Vendor/Invoicing Party Name", "VendorInvoicingPartyName", count++),
                ReportDefHelper.GetReportColumn("Vendor Invoice Number", "VendorInvoiceNumber", count++),
                ReportDefHelper.GetReportColumn("Vendor Invoice Date", "VendorInvoiceDate", count++),
                ReportDefHelper.GetReportColumn("Material", "Material", count++),
                ReportDefHelper.GetReportColumn("Material Description", "MaterialDescription", count++),
                ReportDefHelper.GetReportColumn("Quantity", "Quantity", count++, isTotal: true),
                ReportDefHelper.GetReportColumn("UoM", "UoM", count++),
                ReportDefHelper.GetReportColumn("Gross Amount", "GrossAmount", count++),
                ReportDefHelper.GetReportColumn("Freight", "Freight", count++),
                ReportDefHelper.GetReportColumn("Packing Forwarding", "PackingForwarding", count++),
                ReportDefHelper.GetReportColumn("Taxable Value", "TaxableValue", count++),
                ReportDefHelper.GetReportColumn("GST Rate", "GSTRate", count++),
                ReportDefHelper.GetReportColumn("CGST", "CGST", count++),
                ReportDefHelper.GetReportColumn("SGST", "SGST", count++),
                ReportDefHelper.GetReportColumn("IGST", "IGST", count++),
                ReportDefHelper.GetReportColumn("CGST RCM", "CGSTRCM", count++),
                ReportDefHelper.GetReportColumn("SGST RCM", "SGSTRCM", count++),
                ReportDefHelper.GetReportColumn("IGST RCM", "IGSTRCM", count++),
                ReportDefHelper.GetReportColumn("CESS Amount", "CESSAMOUNT", count++),
                ReportDefHelper.GetReportColumn("Total Invoice Amount", "TotalInvoiceAmount", count++, isTotal: true),
                ReportDefHelper.GetReportColumn("Vendor GSTIN", "VendorGSTINO", count++),
                ReportDefHelper.GetReportColumn("GST Vendor Classification Description", "GSTVenClassificationDescription", count++),
                ReportDefHelper.GetReportColumn("State", "State", count++),
                ReportDefHelper.GetReportColumn("HSN/SAC", "HSN_SAC", count++),
                ReportDefHelper.GetReportColumn("MSME Indicator", "MSMEINDICATOR", count++),
                ReportDefHelper.GetReportColumn("BP Role Text", "BPROLEText", count++),
                ReportDefHelper.GetReportColumn("GL Code", "GLCode", count++),
                ReportDefHelper.GetReportColumn("GL Description", "GLDescription", count++),
                ReportDefHelper.GetReportColumn("Payment Document", "PaymentDocument", count++),
                ReportDefHelper.GetReportColumn("Payment Date", "PaymentDate", count++),
                ReportDefHelper.GetReportColumn("Payment Amount", "PaymentAmount", count++, isTotal: true),
                ReportDefHelper.GetReportColumn("Advance Document", "AdvanceDocument", count++),
                ReportDefHelper.GetReportColumn("Advance Date", "AdvanceDate", count++),
                ReportDefHelper.GetReportColumn("Advance Amount", "AdvanceAmount", count++),


            ];
        }
        #endregion


    
//      #region Freight Register

//    public ReportDefinition BuildFreightRegisterReportDefinition()
//        {
//            var def = new ReportDefinition
//            {
//                Headers =
//                [
//                    new ReportTextLine
//            {
//                Text = _clientName,
//                Align = TextAlign.Center
//            },
//            new ReportTextLine
//            {
//                Text = "Freight Register",
//                Align = TextAlign.Center
//            }
//                ],

//                DetailLinesPerRecord = 1,

//                PageSettings = new PageSettings
//                {
//                    PageLength = 67,
//                    PageWidth = 125,
//                    TopMargin = 2,
//                    BottomMargin = 2,

//                    ShowColumnSeparator = true,
//                    ShowRowSeparator = false,
//                    ShowColumnHeaderSeparator = true,

//                    ShowPageTotal = false,
//                    ShowRecordCount = true,
//                    ShowGroupTotal = false,
//                    ShowGrandTotal = true
//                }
//            };

//            def.Columns.AddRange(BuildFreightRegisterColumns());

//            return def;
//        }

//        private List<ReportColumn> BuildFreightRegisterColumns()
//        {
//            int count = 1;

//            return
//            [
//                ReportDefHelper.GetReportColumn("Return Month", "ReturnMonth", count++),
//        ReportDefHelper.GetReportColumn("Document Type", "DocumentType", count++),

//        ReportDefHelper.GetReportColumn("GI No", "GINo", count++),
//        ReportDefHelper.GetReportColumn("GI Date", "GIDate", count++),

//        ReportDefHelper.GetReportColumn("Accounting Document Number", "AccountingDocumentNumber", count++),
//        ReportDefHelper.GetReportColumn("Accounting Document Date", "AccountingDocumentDate", count++),

//        ReportDefHelper.GetReportColumn("PO No", "PONo", count++),
//        ReportDefHelper.GetReportColumn("PO Date", "PODate", count++),

//        ReportDefHelper.GetReportColumn("Vendor/Invoicing Party Code", "VendorInvoicingPartyCode", count++),
//        ReportDefHelper.GetReportColumn("Vendor/Invoicing Party Name", "VendorInvoicingPartyName", count++),

//        ReportDefHelper.GetReportColumn("Vendor Invoice Number", "VendorInvoiceNumber", count++),
//        ReportDefHelper.GetReportColumn("Vendor Invoice Date", "VendorInvoiceDate", count++),

//        ReportDefHelper.GetReportColumn("Material", "Material", count++),
//        ReportDefHelper.GetReportColumn("Material Description", "MaterialDescription", count++),

//        ReportDefHelper.GetReportColumn("Quantity", "Quantity", count++, isTotal: true),
//        ReportDefHelper.GetReportColumn("UoM", "UoM", count++),

//        ReportDefHelper.GetReportColumn("Gross Amount", "GrossAmount", count++, isTotal: true),
//        ReportDefHelper.GetReportColumn("Freight", "Freight", count++, isTotal: true),
//        ReportDefHelper.GetReportColumn("Packing Forwarding", "PackingForwarding", count++, isTotal: true),
//        ReportDefHelper.GetReportColumn("Taxable Value", "TaxableValue", count++, isTotal: true),

//        ReportDefHelper.GetReportColumn("GST Rate", "GSTRate", count++),

//        ReportDefHelper.GetReportColumn("CGST", "CGST", count++, isTotal: true),
//        ReportDefHelper.GetReportColumn("SGST", "SGST", count++, isTotal: true),
//        ReportDefHelper.GetReportColumn("IGST", "IGST", count++, isTotal: true),

//        ReportDefHelper.GetReportColumn("CGST RCM", "CGSTRCM", count++, isTotal: true),
//        ReportDefHelper.GetReportColumn("SGST RCM", "SGSTRCM", count++, isTotal: true),
//        ReportDefHelper.GetReportColumn("IGST RCM", "IGSTRCM", count++, isTotal: true),

//        ReportDefHelper.GetReportColumn("CESS Amount", "CESSAMOUNT", count++, isTotal: true),

//        ReportDefHelper.GetReportColumn("Total Invoice Amount", "TotalInvoiceAmount", count++, isTotal: true),

//        ReportDefHelper.GetReportColumn("Vendor GSTIN", "VendorGSTINO", count++),
//        ReportDefHelper.GetReportColumn("GST Vendor Classification Description", "GSTVenClassificationDescription", count++),

//        ReportDefHelper.GetReportColumn("State", "State", count++),
//        ReportDefHelper.GetReportColumn("HSN/SAC", "HSN_SAC", count++),

//        ReportDefHelper.GetReportColumn("MSME Indicator", "MSMEINDICATOR", count++),
//        ReportDefHelper.GetReportColumn("BP Role Text", "BPROLEText", count++),

//        ReportDefHelper.GetReportColumn("GL Code", "GLCode", count++),
//        ReportDefHelper.GetReportColumn("GL Description", "GLDescription", count++),

//        ReportDefHelper.GetReportColumn("Payment Document", "PaymentDocument", count++),
//        ReportDefHelper.GetReportColumn("Payment Date", "PaymentDate", count++),
//        ReportDefHelper.GetReportColumn("Payment Amount", "PaymentAmount", count++, isTotal: true),

//        ReportDefHelper.GetReportColumn("Advance Document", "AdvanceDocument", count++),
//        ReportDefHelper.GetReportColumn("Advance Date", "AdvanceDate", count++),
//        ReportDefHelper.GetReportColumn("Advance Amount", "AdvanceAmount", count++, isTotal: true)
//            ];
//        }

//#endregion


      #region Freight Register1

public ReportDefinition BuildFreightRegisterReport1Definition()
        {
            var def = new ReportDefinition
            {
                Headers =
                [
                    new ReportTextLine
            {
                Text = _clientName,
                Align = TextAlign.Center
            },
            new ReportTextLine
            {
                Text = "Freight Register ",
                Align = TextAlign.Center
            }
                ],

                DetailLinesPerRecord = 1,

                PageSettings = new PageSettings
                {
                    PageLength = 67,
                    PageWidth = 125,
                    TopMargin = 2,
                    BottomMargin = 2,

                    ShowColumnSeparator = true,
                    ShowRowSeparator = false,
                    ShowColumnHeaderSeparator = true,

                    ShowPageTotal = false,
                    ShowRecordCount = true,
                    ShowGroupTotal = false,
                    ShowGrandTotal = true
                }
            };

            def.Columns.AddRange(BuildFreightRegister1Columns());

            return def;
        }

        private List<ReportColumn> BuildFreightRegister1Columns()
        {
            int count = 1;

            return
            [
                ReportDefHelper.GetReportColumn("Sr. No.", "Srno", count++),

        ReportDefHelper.GetReportColumn("Bill Verification Date", "BILL_VERIFICATION_DT", count++),
        ReportDefHelper.GetReportColumn("GI Date", "GI_DATE", count++),

        ReportDefHelper.GetReportColumn("GI No.", "GI_NO", count++),
        ReportDefHelper.GetReportColumn("Code", "CODE", count++),
        ReportDefHelper.GetReportColumn("Party Name", "PARTY_NAME", count++),

        ReportDefHelper.GetReportColumn("Bill Number", "BILL_NUMBER", count++),
        ReportDefHelper.GetReportColumn("Bill Date", "BILL_DATE", count++),

        ReportDefHelper.GetReportColumn("Voucher No.", "VOUCHER_NO", count++),

        ReportDefHelper.GetReportColumn("Amount", "AMOUNT", count++, isTotal: true),
        ReportDefHelper.GetReportColumn("CGST", "CGST", count++, isTotal: true),
        ReportDefHelper.GetReportColumn("SGST", "SGST", count++, isTotal: true),
        ReportDefHelper.GetReportColumn("IGST", "IGST", count++, isTotal: true),
        ReportDefHelper.GetReportColumn("Total", "TOTAL", count++, isTotal: true)
            ];
        }

#endregion


        #endregion
    }
}
