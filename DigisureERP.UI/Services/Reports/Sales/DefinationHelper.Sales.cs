using DigisureERP.ReportRenderer;
using System.Data;
using System.Runtime.InteropServices;

namespace DigisureERP.UI.Services
{
    public partial class DefinationHelper
    {
        #region Sales

        #region SIR Register
        public ReportDefinition BuildSIRRegisterReportDefinition()
        {
            var def = new ReportDefinition
            {
                Headers =
                [
                    new ReportTextLine
                    {
                        Text =_clientName,
                        Align = TextAlign.Center
                    },
                    new ReportTextLine
                    {
                        Text = "SIR Register",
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
                    ShowRowSeparator = true,
                    ShowColumnHeaderSeparator = true,

                    ShowPageTotal = false,
                    ShowRecordCount = true,
                    ShowGroupTotal = false,
                    ShowGrandTotal = true

                }
            };

            def.Columns.AddRange(BuildSIRRegisterColumns());
            def.GroupBy.Add(new GroupDefinition
            {
                GroupName = "Tax Invoice Number",
                KeySelector = row =>
                {
                    var dr = (DataRow)row;

                    return $"{dr["TaxInvoiceNumber"]}";
                }
            });
            return def;
        }
        private List<ReportColumn> BuildSIRRegisterColumns()
        {
            int count = 1;
            return
            [
                ReportDefHelper.GetReportColumn("Plant Name", "PlantName", count++),
                ReportDefHelper.GetReportColumn("Data Period", "DataPeriodName", count++),
                
              
                ReportDefHelper.GetReportColumn("Product Code", "ProductCode", count++),
                ReportDefHelper.GetReportColumn("Loading Slip No", "InvoiceNo", count++, Align:TextAlign.Right),
                ReportDefHelper.GetReportColumn("Tax Invoice Number", "TaxInvoiceNumber", count++),
                //ReportDefHelper.GetReportColumn("Loading Slip No", "LoadingSlipNo", count++),
               //ReportDefHelper.GetReportColumn("PRENUM", "PRENUM", count++),
                
                ReportDefHelper.GetReportColumn("Invoice Date", "InvoiceDate", count++),
                ReportDefHelper.GetReportColumn("Invoice Month", "InvoiceMonth", count++),
                
                //ReportDefHelper.GetReportColumn("Party Type", "PartyType", count++),
                //ReportDefHelper.GetReportColumn("Party Type Name", "PartyTypeName", count++),
                
                ReportDefHelper.GetReportColumn("Agent Code", "AgentCode", count++, Align:TextAlign.Right),
                ReportDefHelper.GetReportColumn("Agent Name", "AgentName", count++),

                ReportDefHelper.GetReportColumn("Sale Advice No", "SaleAdviceNo", count++, Align:TextAlign.Right),
                ReportDefHelper.GetReportColumn("Sale Advice Valid From", "SaleAdviceDueDateFrom", count++),
                ReportDefHelper.GetReportColumn("Sale Advice Valid To", "SaleAdviceDueDateTo", count++),

                ReportDefHelper.GetReportColumn("Party Code", "PartyCode", count++),
                ReportDefHelper.GetReportColumn("Party Name", "PartyName", count++),
                ReportDefHelper.GetReportColumn("Party City", "PartyCity", count++),
                ReportDefHelper.GetReportColumn("State Code", "StateCode", count++, Align:TextAlign.Right),
                ReportDefHelper.GetReportColumn("Party State", "PartyState", count++),
                ReportDefHelper.GetReportColumn("Party GSTIN", "PartyGSTIN", count++),
                ReportDefHelper.GetReportColumn("Party Pan No", "PartyPanNo", count++),
                ReportDefHelper.GetReportColumn("Country", "Country", count++),

                ReportDefHelper.GetReportColumn("RTGS Date", "RTGSDate", count++),
                //ReportDefHelper.GetReportColumn("Payment Receipt No", "PaymentReceiptNo", count++),
                ReportDefHelper.GetReportColumn("PO No", "PONo", count++),
                
                //ReportDefHelper.GetReportColumn("Payment Received", "PaymentReceived", count++, isTotal: true),
                //ReportDefHelper.GetReportColumn("Party Balance", "PartyBalance", count++, isTotal: true),
                
                ReportDefHelper.GetReportColumn("Ship To Party Code", "ShipToPartyCode", count++, Align:TextAlign.Right),
                ReportDefHelper.GetReportColumn("Ship To Party Name", "ShipToPartyName", count++),
                ReportDefHelper.GetReportColumn("Ship City", "ShipCity", count++),

                ReportDefHelper.GetReportColumn("Season", "Season", count++),

                ReportDefHelper.GetReportColumn("Total Tax", "TotalTax", count++,isTotal:true, Align:TextAlign.Right),

                ReportDefHelper.GetReportColumn("Penalty", "Penalty", count++,isTotal:true, Align:TextAlign.Right),
                ReportDefHelper.GetReportColumn("Insurance", "Insurance", count++,isTotal:true, Align:TextAlign.Right),

                ReportDefHelper.GetReportColumn("TCS Rate", "TCSRate", count++, Align:TextAlign.Right),
                ReportDefHelper.GetReportColumn("TCS Amount", "TCSAmount", count++,isTotal:true, Align:TextAlign.Right),

                ReportDefHelper.GetReportColumn("Freight", "Freight", count++, Align:TextAlign.Right),
                ReportDefHelper.GetReportColumn("Net Value", "NetValue", count++,isTotal:true, Align:TextAlign.Right),
                
                //ReportDefHelper.GetReportColumn("Product Group", "ProductGroup", count++),
                ReportDefHelper.GetReportColumn("Product Grade", "ProductGrade", count++),
                ReportDefHelper.GetReportColumn("UOM", "UOM", count++),

                ReportDefHelper.GetReportColumn("Packet Quantity", "PacketQuantity", count++, isTotal: true, Align:TextAlign.Right),

                ReportDefHelper.GetReportColumn("Product Quantity", "ProductQuantity", count++, isTotal: true, Align:TextAlign.Right),
                ReportDefHelper.GetReportColumn("Product Rate", "ProductRate", count++, Align:TextAlign.Right),
                ReportDefHelper.GetReportColumn("Product Amount", "ProductAmount", count++, isTotal: true, Align:TextAlign.Right),

                ReportDefHelper.GetReportColumn("CGST Rate", "CGSTRate", count++, Align:TextAlign.Right),
                ReportDefHelper.GetReportColumn("CGST Amount", "CGSTAmount", count++, isTotal: true, Align:TextAlign.Right),

                ReportDefHelper.GetReportColumn("SGST Rate", "SGSTRate", count++, Align:TextAlign.Right),
                ReportDefHelper.GetReportColumn("SGST Amount", "SGSTAmount", count++, isTotal: true, Align:TextAlign.Right),

                ReportDefHelper.GetReportColumn("IGST Rate", "IGSTRate", count++, Align:TextAlign.Right),
                ReportDefHelper.GetReportColumn("IGST Amount", "IGSTAmount", count++, isTotal: true, Align:TextAlign.Right),

                ReportDefHelper.GetReportColumn("Actual Rate", "ActualRate", count++, Align:TextAlign.Right),

                ReportDefHelper.GetReportColumn("Location", "Location", count++),
                ReportDefHelper.GetReportColumn("Vehicle No", "VehicleNo", count++),
                ReportDefHelper.GetReportColumn("GR No", "GRNo", count++),

                ReportDefHelper.GetReportColumn("Transport Mode", "TransportMode", count++),
                ReportDefHelper.GetReportColumn("Transporter Name", "TransporterName", count++),

                ReportDefHelper.GetReportColumn("Gross Weight Date", "GrossWeightDate", count++),
                ReportDefHelper.GetReportColumn("Tare Weight Date", "TareWeightDate", count++),

                ReportDefHelper.GetReportColumn("Gross Weight", "GrossWeight", count++, isTotal: true, Align:TextAlign.Right),
                ReportDefHelper.GetReportColumn("Tare Weight", "TareWeight", count++, isTotal: true, Align:TextAlign.Right),
                ReportDefHelper.GetReportColumn("Net Weight", "NetWeight", count++, isTotal: true, Align:TextAlign.Right),
                
                //ReportDefHelper.GetReportColumn("Entry Gate Pass No", "EntryGatePassNo", count++),
                ReportDefHelper.GetReportColumn("EWAY Bill No", "EWAYBillNo", count++),
                ReportDefHelper.GetReportColumn("MF4 No", "MF4No", count++),
            ];
        }

        #endregion


        //#region SIR Register 1
        //public ReportDefinition BuildSIRRegisterReportDefinition1()
        //{
        //    var def = new ReportDefinition
        //    {
        //        Headers =
        //        [
        //            new ReportTextLine
        //            {
        //                Text =_clientName,
        //                Align = TextAlign.Center
        //            },
        //            new ReportTextLine
        //            {
        //                Text = "SIR Register1",
        //                Align = TextAlign.Center
        //            }
        //        ],

        //        DetailLinesPerRecord = 1,

        //        PageSettings = new PageSettings
        //        {
        //            PageLength = 67,
        //            PageWidth = 125,
        //            TopMargin = 2,
        //            BottomMargin = 2,

        //            ShowColumnSeparator = true,
        //            ShowRowSeparator = false,
        //            ShowColumnHeaderSeparator = true,

        //            ShowPageTotal = false,
        //            ShowRecordCount = true,
        //            ShowGroupTotal = false,
        //            ShowGrandTotal = true
        //        }
        //    };

        //    def.Columns.AddRange(BuildSIRRegisterColumns1());

        //    def.GroupBy.Add(new GroupDefinition
        //    {
        //        GroupName = "Tax Invoice Number",
        //        KeySelector = row =>
        //        {
        //            var dr = (DataRow)row;

        //            return $"{dr["TaxInvoiceNumber"]}";
        //        }
        //    });
        //    return def;
        //}
        //private List<ReportColumn> BuildSIRRegisterColumns1()
        //{
        //    int count = 1;
        //    return
        //    [
        //        ReportDefHelper.GetReportColumn("Plant Name", "PlantName", count++),
        //        ReportDefHelper.GetReportColumn("Data Period", "DataPeriodName", count++),
                
        //        //ReportDefHelper.GetReportColumn("Invoice No", "InvoiceNo", count++),
        //        ReportDefHelper.GetReportColumn("Product Code", "ProductCode", count++),

        //        ReportDefHelper.GetReportColumn("Tax Invoice Number", "TaxInvoiceNumber", count++),
        //       //ReportDefHelper.GetReportColumn("PRENUM", "PRENUM", count++),
                
        //        ReportDefHelper.GetReportColumn("Invoice Date", "InvoiceDate", count++),
        //        ReportDefHelper.GetReportColumn("Invoice Month", "InvoiceMonth", count++),
                
        //        //ReportDefHelper.GetReportColumn("Party Type", "PartyType", count++),
        //        //ReportDefHelper.GetReportColumn("Party Type Name", "PartyTypeName", count++),
                
        //        ReportDefHelper.GetReportColumn("Agent Code", "AgentCode", count++),
        //        ReportDefHelper.GetReportColumn("Agent Name", "AgentName", count++),

        //        ReportDefHelper.GetReportColumn("Sale Advice No", "SaleAdviceNo", count++),
        //        ReportDefHelper.GetReportColumn("Sale Advice Valid From", "SaleAdviceDueDateFrom", count++),
        //        ReportDefHelper.GetReportColumn("Sale Advice Valid To", "SaleAdviceDueDateTo", count++),

        //        ReportDefHelper.GetReportColumn("Party Code", "PartyCode", count++),
        //        ReportDefHelper.GetReportColumn("Party Name", "PartyName", count++),
        //        ReportDefHelper.GetReportColumn("Party City", "PartyCity", count++),
        //        ReportDefHelper.GetReportColumn("State Code", "StateCode", count++),
        //        ReportDefHelper.GetReportColumn("Party State", "PartyState", count++),
        //        ReportDefHelper.GetReportColumn("Party GSTIN", "PartyGSTIN", count++),
        //        ReportDefHelper.GetReportColumn("Party Pan No", "PartyPanNo", count++),
        //        ReportDefHelper.GetReportColumn("Country", "Country", count++),

        //        ReportDefHelper.GetReportColumn("RTGS Date", "RTGSDate", count++),
        //        //ReportDefHelper.GetReportColumn("Payment Receipt No", "PaymentReceiptNo", count++),
        //        ReportDefHelper.GetReportColumn("PO No", "PONo", count++),
                
        //        //ReportDefHelper.GetReportColumn("Payment Received", "PaymentReceived", count++, isTotal: true),
        //        //ReportDefHelper.GetReportColumn("Party Balance", "PartyBalance", count++, isTotal: true),
                
        //        ReportDefHelper.GetReportColumn("Ship To Party Code", "ShipToPartyCode", count++),
        //        ReportDefHelper.GetReportColumn("Ship To Party Name", "ShipToPartyName", count++),
        //        ReportDefHelper.GetReportColumn("Ship City", "ShipCity", count++),

        //        ReportDefHelper.GetReportColumn("Season", "Season", count++),

        //        ReportDefHelper.GetReportColumn("Total Tax", "TotalTax", count++, isTotal: true),

        //        ReportDefHelper.GetReportColumn("Penalty", "Penalty", count++),
        //        ReportDefHelper.GetReportColumn("Insurance", "Insurance", count++),

        //        ReportDefHelper.GetReportColumn("TCS Rate", "TCSRate", count++),
        //        ReportDefHelper.GetReportColumn("TCS Amount", "TCSAmount", count++),

        //        ReportDefHelper.GetReportColumn("Freight", "Freight", count++, isTotal: true),
        //        ReportDefHelper.GetReportColumn("Net Value", "NetValue", count++, isTotal: true),
                
        //        //ReportDefHelper.GetReportColumn("Product Group", "ProductGroup", count++),
        //        ReportDefHelper.GetReportColumn("Product Grade", "ProductGrade", count++),
        //        ReportDefHelper.GetReportColumn("UOM", "UOM", count++),

        //        ReportDefHelper.GetReportColumn("Packet Quantity", "PacketQuantity", count++, isTotal: true),

        //        ReportDefHelper.GetReportColumn("Product Quantity", "ProductQuantity", count++, isTotal: true),
        //        ReportDefHelper.GetReportColumn("Product Rate", "ProductRate", count++),
        //        ReportDefHelper.GetReportColumn("Product Amount", "ProductAmount", count++, isTotal: true),

        //        ReportDefHelper.GetReportColumn("CGST Rate", "CGSTRate", count++),
        //        ReportDefHelper.GetReportColumn("CGST Amount", "CGSTAmount", count++, isTotal: true),

        //        ReportDefHelper.GetReportColumn("SGST Rate", "SGSTRate", count++),
        //        ReportDefHelper.GetReportColumn("SGST Amount", "SGSTAmount", count++, isTotal: true),

        //        ReportDefHelper.GetReportColumn("IGST Rate", "IGSTRate", count++),
        //        ReportDefHelper.GetReportColumn("IGST Amount", "IGSTAmount", count++, isTotal: true),

        //        ReportDefHelper.GetReportColumn("Actual Rate", "ActualRate", count++),

        //        ReportDefHelper.GetReportColumn("Location", "Location", count++),
        //        ReportDefHelper.GetReportColumn("Loading Slip No", "LoadingSlipNo", count++),
        //        ReportDefHelper.GetReportColumn("Vehicle No", "VehicleNo", count++),
        //        ReportDefHelper.GetReportColumn("GR No", "GRNo", count++),

        //        ReportDefHelper.GetReportColumn("Transport Mode", "TransportMode", count++),
        //        ReportDefHelper.GetReportColumn("Transporter Name", "TransporterName", count++),

        //        ReportDefHelper.GetReportColumn("Gross Weight Date", "GrossWeightDate", count++),
        //        ReportDefHelper.GetReportColumn("Tare Weight Date", "TareWeightDate", count++),

        //        ReportDefHelper.GetReportColumn("Gross Weight", "GrossWeight", count++, isTotal: true),
        //        ReportDefHelper.GetReportColumn("Tare Weight", "TareWeight", count++, isTotal: true),
        //        ReportDefHelper.GetReportColumn("Net Weight", "NetWeight", count++, isTotal: true),
                
        //        //ReportDefHelper.GetReportColumn("Entry Gate Pass No", "EntryGatePassNo", count++),
        //        ReportDefHelper.GetReportColumn("EWAY Bill No", "EWAYBillNo", count++),
        //        ReportDefHelper.GetReportColumn("MF4 No", "MF4No", count++),
        //    ];
        //}

        //#endregion


        #region Sugar Sale Account Register
        public ReportDefinition BuildSugarSaleAccountRegisterReportDefinition()
        {
            var def = new ReportDefinition
            {
                Headers =
                [
                    new ReportTextLine
                    {
                        Text =_clientName,
                        Align = TextAlign.Center
                    },
                    new ReportTextLine
                    {
                        Text = "Sugar Sale Account Register",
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

            def.Columns.AddRange(BuildSugarSaleAccountRegisterColumns());

            return def;
        }

        private List<ReportColumn> BuildSugarSaleAccountRegisterColumns()
        {
            int count = 1;
            return
            [
                ReportDefHelper.GetReportColumn("Invoice Number","Invoice_Number",count++),
                ReportDefHelper.GetReportColumn("Invoice Date","Invoice_Date",count++),
                ReportDefHelper.GetReportColumn("PRENUM","PRENUM",count++),
                ReportDefHelper.GetReportColumn("PRENUM Date","PRENUM_DATE",count++),
                ReportDefHelper.GetReportColumn("DO Number","DO_NUMBER",count++, Align:TextAlign.Right),

                ReportDefHelper.GetReportColumn("Party Code","Party_Code",count++),
                ReportDefHelper.GetReportColumn("Party Name","Party_Name",count++),
                ReportDefHelper.GetReportColumn("Party City","Party_City",count++),
                ReportDefHelper.GetReportColumn("Party ECC No","Party_ECC_NO",count++),

                ReportDefHelper.GetReportColumn("Vehicle Number","Vehicle_Number",count++, Align:TextAlign.Right),
                ReportDefHelper.GetReportColumn("Destination","Destination",count++),
                ReportDefHelper.GetReportColumn("Sale Type","Sale_Type",count++),
                ReportDefHelper.GetReportColumn("Commission","Commison",count++,isTotal:true),

                ReportDefHelper.GetReportColumn("PR Number","PR_Number",count++),
                ReportDefHelper.GetReportColumn("PR Date","PR_DATE",count++),

                ReportDefHelper.GetReportColumn("Draft Amount","DraftAmount",count++,isTotal:true, Align:TextAlign.Right),
                ReportDefHelper.GetReportColumn("Cash Amount","CashAmount",count++,isTotal:true, Align:TextAlign.Right),
                ReportDefHelper.GetReportColumn("Invoice Amount","Invoice_Amount",count++,isTotal:true, Align:TextAlign.Right),
                ReportDefHelper.GetReportColumn("TCS Value","TCS_Value",count++,isTotal:true, Align:TextAlign.Right),

                ReportDefHelper.GetReportColumn("Agent Code","Agent_Code",count++, Align:TextAlign.Right),
                ReportDefHelper.GetReportColumn("Agent Name","Agent_Name",count++),

                ReportDefHelper.GetReportColumn("Product Name","Product_Name",count++),
                ReportDefHelper.GetReportColumn("Product Grade","Product_Grade",count++),
                ReportDefHelper.GetReportColumn("Product Units","Product_Units",count++),
                ReportDefHelper.GetReportColumn("Product Qty","Product_Qty",count++,isTotal:true, Align:TextAlign.Right),
                ReportDefHelper.GetReportColumn("Product Rate","Product_Rate",count++, Align:TextAlign.Right),
            ];
        }
        #endregion

        #region Stock Status

        public ReportDefinition BuildStockStatusReportDefinition()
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
                        Text = "Stock Status",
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

            def.Columns.AddRange(BuildStockStatusColumns());

            return def;
        }

        private List<ReportColumn> BuildStockStatusColumns()
        {
            int count = 1;
            return
            [
                ReportDefHelper.GetReportColumn("Plant Name","PlantName",count++),
                ReportDefHelper.GetReportColumn("Season","Season",count++),
                ReportDefHelper.GetReportColumn("Product Code","Product_Code",count++),
                ReportDefHelper.GetReportColumn("Product Name","Product_Name",count++),
                ReportDefHelper.GetReportColumn("Grade Code","Grade_Code",count++),
                ReportDefHelper.GetReportColumn("Grade Name","Grade_Name",count++),
                ReportDefHelper.GetReportColumn("Stock Name","Stock_Name",count++),
                ReportDefHelper.GetReportColumn("Godown","Godown",count++),
                ReportDefHelper.GetReportColumn("Storage Location","StorageLocation",count++),
                ReportDefHelper.GetReportColumn("Tank Type","Tank_Type",count++),
                ReportDefHelper.GetReportColumn("HSN Code","HSN_Code",count++),
                ReportDefHelper.GetReportColumn("Product Units","Product_Units",count++,isTotal:true, Align:TextAlign.Right),
                ReportDefHelper.GetReportColumn("Op Stock Qty","Op_Stock_Qty",count++,isTotal:true, Align:TextAlign.Right),
                ReportDefHelper.GetReportColumn("Production Qty","Prodction_Qty",count++,isTotal:true, Align:TextAlign.Right),
                ReportDefHelper.GetReportColumn("Product Dispatch Qty","Product_Dispatch_Qty",count++,isTotal:true, Align:TextAlign.Right),
                ReportDefHelper.GetReportColumn("Closing Stock","ClosingStock",count++,isTotal:true, Align:TextAlign.Right),
            ];
        }
        #endregion

        #region Sugar Sale Register

        public ReportDefinition BuildSugarSaleRegisterReportDefinition()
        {
            var def = new ReportDefinition
            {
                Headers =
                [
                    new ReportTextLine { Text = _clientName, Align = TextAlign.Center },
            new ReportTextLine { Text = "Sugar Sale Register", Align = TextAlign.Center }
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
                    ShowGroupTotal = true,
                    ShowGrandTotal = true
                }
            };

            def.Columns.AddRange(BuildSugarSaleRegisterColumns());

            //   grouping on Date
            def.GroupBy.Add(new GroupDefinition
            {
                GroupName = "Invoice Date",
                KeySelector = row =>
                {
                    var dr = (DataRow)row;

                    return $"{dr["Invoice_Date"]}";
                }
            });

            return def;
        }

        private List<ReportColumn> BuildSugarSaleRegisterColumns()
        {
            int count = 1;
            return
            [
                ReportDefHelper.GetReportColumn("Invoice Number","Invoice_Number",count++),
        ReportDefHelper.GetReportColumn("Invoice Date","Invoice_Date",count++),
        ReportDefHelper.GetReportColumn("PRENUM","PRENUM",count++),
        ReportDefHelper.GetReportColumn("PRENUM Date","PRENUM_DATE",count++),
        ReportDefHelper.GetReportColumn("DO Number","DO_NUMBER",count++),

        ReportDefHelper.GetReportColumn("Party Code","Party_Code",count++),
        ReportDefHelper.GetReportColumn("Party Name","Party_Name",count++),
        ReportDefHelper.GetReportColumn("Party City","Party_City",count++),
        ReportDefHelper.GetReportColumn("Party ECC No","Party_ECC_NO",count++),

        ReportDefHelper.GetReportColumn("Vehicle Number","Vehicle_Number",count++),

        ReportDefHelper.GetReportColumn("Assable Value","Assessable_Value",count++,isTotal:true, Align:TextAlign.Right),
        ReportDefHelper.GetReportColumn("SGST","SGST",count++,isTotal:true, Align:TextAlign.Right),
        ReportDefHelper.GetReportColumn("CGST","CGST",count++,isTotal:true, Align:TextAlign.Right),
        ReportDefHelper.GetReportColumn("IGST","IGST",count++,isTotal:true, Align:TextAlign.Right),
        ReportDefHelper.GetReportColumn("TDS Value","TDS_Value",count++,isTotal:true, Align:TextAlign.Right),
        ReportDefHelper.GetReportColumn("TCS Value","TCS_Value",count++,isTotal:true, Align:TextAlign.Right),
        ReportDefHelper.GetReportColumn("Penalty Amt","Penalty_Amt",count++,isTotal:true, Align:TextAlign.Right),
        ReportDefHelper.GetReportColumn("Total Value","Total_Value",count++,isTotal:true, Align:TextAlign.Right),

        ReportDefHelper.GetReportColumn("Agent Code","Agent_Code",count++),
        ReportDefHelper.GetReportColumn("Agent Name","Agent_Name",count++),

        ReportDefHelper.GetReportColumn("Product Name","Product_Name",count++),
        ReportDefHelper.GetReportColumn("Product Grade Name","Product_Grade",count++),
        ReportDefHelper.GetReportColumn("Product Units","Product_Units",count++,isTotal:true, Align:TextAlign.Right),
        ReportDefHelper.GetReportColumn("Product Qty","Product_Qty",count++,isTotal:true, Align:TextAlign.Right),
        ReportDefHelper.GetReportColumn("Product Rate","Product_Rate",count++, Align:TextAlign.Right)
    ];
        }

        #endregion

        #region Sales Advice Report Definition
        public ReportDefinition BuildSalesAdviceReportDefinition()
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
                Text = $"Sugar Sales Advice Register Report As On {DateTime.Now.ToString("dd/MMM/yyyy hh:mm tt")}",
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

            def.Columns.AddRange(BuildSalesAdviceColumns());

            def.GroupBy.Add(new GroupDefinition
            {
                GroupName = "Deal Number",
                KeySelector = row =>
                {
                    var dr = (DataRow)row;

                    return $"{dr["AgentAdviceNumber"]}";
                }
            });

            return def;
        }

        private List<ReportColumn> BuildSalesAdviceColumns()
        {
            int count = 1;

            return
            [
               // ReportDefHelper.GetReportColumn("Deal Number", "AgentAdviceNumber", count++),
                ReportDefHelper.GetReportColumn("Approval Status", "ApprovalStatus", count++),
                ReportDefHelper.GetReportColumn("Agent Name", "AgentName", count++),
                ReportDefHelper.GetReportColumn("Agent Code", "SA_AGENT", count++),
                ReportDefHelper.GetReportColumn("Valid From", "DateFrom", count++),
                ReportDefHelper.GetReportColumn("Valid Till", "DateTill", count++),
                ReportDefHelper.GetReportColumn("Product", "Product", count++),
                ReportDefHelper.GetReportColumn("Product Grade", "ProductGrade", count++),
                ReportDefHelper.GetReportColumn("Season", "Season", count++),
                ReportDefHelper.GetReportColumn("Deal Qtl.", "QuantityInQTL", count++,isTotal:true,Align:TextAlign.Right),
                ReportDefHelper.GetReportColumn("Rate", "Rate", count++,Align:TextAlign.Right),
                ReportDefHelper.GetReportColumn("LD. SL. Qty.", "Dispatch", count++,isTotal:true,Align:TextAlign.Right),
                ReportDefHelper.GetReportColumn("Inv. Qty.", "InvoiceQuantity", count++,isTotal:true,Align:TextAlign.Right),
                ReportDefHelper.GetReportColumn("Bal. Deal Qty.", "BalanceQuantityInQTL", count++,isTotal:true,Align:TextAlign.Right),
                ReportDefHelper.GetReportColumn("Deal Reference", "Remark", count++),
                ReportDefHelper.GetReportColumn("Created By", "CreatedBy", count++,Align:TextAlign.Right),
                ReportDefHelper.GetReportColumn("Created At", "CreatedAt", count++),
                //ReportDefHelper.GetReportColumn("Plant Name", "PlantName", count++),
                ReportDefHelper.GetReportColumn("Approved By", "ApprovedBy", count++),
                ReportDefHelper.GetReportColumn("HO Approval Date", "HOApprovalDate", count++),
        
               //ReportDefHelper.GetReportColumn("Advice Date", "AgentAdviceDate", count++),
               //ReportDefHelper.GetReportColumn("Advice Due Date", "SaletAdviceDueDate", count++),
               //ReportDefHelper.GetReportColumn("Amendment", "Amemdent", count++),
               //ReportDefHelper.GetReportColumn("Version", "Version", count++),   
               //ReportDefHelper.GetReportColumn("Dispatch", "Dispatch", count++),
       
            ];
        }

        #endregion

        #region Sales Party Ledger Balance Report Definition

        public ReportDefinition BuildPartyLedgerReportDefinition()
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
                Text = "Sales Party Ledger Balance",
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

            def.Columns.AddRange(BuildSalesPartyLedgerBalanceColumns());

            return def;
        }

        private List<ReportColumn> BuildSalesPartyLedgerBalanceColumns()
        {
            int count = 1;

            return
            [
          
        ReportDefHelper.GetReportColumn("Party Code", "PartyCode", count++),
        ReportDefHelper.GetReportColumn("Party Name", "PartyName", count++),
        ReportDefHelper.GetReportColumn("A/C Code", "PartyAcCode", count++),
        ReportDefHelper.GetReportColumn("Transaction Date", "TransactionDate", count++),
        ReportDefHelper.GetReportColumn("Transaction Type", "TransactionType", count++),
        ReportDefHelper.GetReportColumn("Transaction Number", "TransactionNumber", count++),
        ReportDefHelper.GetReportColumn("Opening Dr", "OpeningDr", count++, isTotal: true, Align:TextAlign.Right),
        ReportDefHelper.GetReportColumn("Opening Cr", "OpeningCr", count++, isTotal: true, Align:TextAlign.Right),
        ReportDefHelper.GetReportColumn("Debit Amount", "DebitAmount", count++, isTotal: true, Align:TextAlign.Right),
        ReportDefHelper.GetReportColumn("Credit Amount", "CreditAmount", count++, isTotal: true, Align:TextAlign.Right),
        ReportDefHelper.GetReportColumn("Balance Amount", "BalanceAmount", count++),
        ReportDefHelper.GetReportColumn("TDS Amount", "TDSAmount", count++),
        ReportDefHelper.GetReportColumn("Mode", "Mode", count++),
        ReportDefHelper.GetReportColumn("Plant Name", "PlantName", count++),
            ];
        }

        #endregion

        #region Sales Closing Sugar Stock
        public ReportDefinition BuildSalesClosingSugarStockReportDefinition(DateTime stockDate, string season)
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
                         Text = $"Closing Sugar Stock as on {stockDate:dd.MM.yyyy}    Season :- {season} (Qty. in Qtls.)",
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

            def.Columns.AddRange(BuildSalesClosingSugarStockColumns());

            return def;
        }

        private List<ReportColumn> BuildSalesClosingSugarStockColumns()
        {
            int count = 1;
            return
            [
                ReportDefHelper.GetReportColumn("Godown", "ST_GODOWN", count++),
                ReportDefHelper.GetReportColumn("Stock Name", "ST_NAME", count++),
                ReportDefHelper.GetReportColumn("Product Grade", "PG_NAME", count++),

                ReportDefHelper.GetReportColumn("Opening Stock", "OpeningQty", count++, isTotal: true, Align:TextAlign.Right),
                ReportDefHelper.GetReportColumn("Production", "Production", count++, isTotal: true, Align:TextAlign.Right),
                ReportDefHelper.GetReportColumn("Dispatch", "Dispatch", count++, isTotal: true, Align:TextAlign.Right),
                ReportDefHelper.GetReportColumn("Closing Stock", "ClosingStock", count++, isTotal: true, Align:TextAlign.Right),
                ReportDefHelper.GetReportColumn("Grade Wise Total", "GradeWiseTotal", count++)
            ];
        }

        #endregion

        #region Agent Wise Despatch Free Sale Sugar
        public ReportDefinition BuildAgentWiseDespatchFreeSaleSugarReportDefinition(string? DateFrom,string? DateTill)
        {
            var def = new ReportDefinition
            {
                Headers =
                [
                    new ReportTextLine
                    {
                        Text =_clientName,
                        Align = TextAlign.Center
                    },
                    new ReportTextLine
                    {
                        Text = $"Agent Wise Despatch Free Sale Sugar For {DateFrom} - {DateTill}",
                        Align = TextAlign.Center
                    }
                ],

                DetailLinesPerRecord = 1,

                PageSettings = new PageSettings
                {
                    PageLength = 67,
                    PageWidth = 165,
                    TopMargin = 2,
                    BottomMargin = 2,

                    ShowColumnSeparator = false,
                    ShowRowSeparator = false,
                    ShowColumnHeaderSeparator = true,

                    ShowPageTotal = false,
                    ShowRecordCount = true,
                    ShowGroupTotal = true,
                    ShowGrandTotal = true
                }
            };

            def.Columns.AddRange(BuildAgentWiseDespatchFreeSaleSugarColumns());

            def.GroupBy.Add(new GroupDefinition
            {
                GroupName = "Agent Name",
                KeySelector = row =>
                {
                    var dr = (DataRow)row;

                    return $"{dr["AgentName"]}";
                }
            });
            return def;
        }

        private List<ReportColumn> BuildAgentWiseDespatchFreeSaleSugarColumns()
        {
            int count = 1;

            var columns = new List<ReportColumn>
    {
        ReportDefHelper.GetReportColumn("Advice No.", "AdviceNo", count++,Width:10),
        ReportDefHelper.GetReportColumn("Date", "Date", count++,Width:13),

        ReportDefHelper.GetReportColumn("Qty", "Qty", count++,isTotal:true,Width:10, Align:TextAlign.Right),
        ReportDefHelper.GetReportColumn("Grd.", "Grade", count++,Width:30),

        ReportDefHelper.GetReportColumn("Rate", "Rate", count++,Width:20),

        ReportDefHelper.GetReportColumn("Today", "TodayLift", count++,isTotal:true,Width:10, Align:TextAlign.Right),
        ReportDefHelper.GetReportColumn("Todate", "TodateLift", count++,isTotal:true,Width:10, Align:TextAlign.Right),

        ReportDefHelper.GetReportColumn("Balance Qty", "BalanceQty", count++,isTotal:true,Width:13, Align:TextAlign.Right),
        ReportDefHelper.GetReportColumn("Val. Period", "Validity", count++,Width:12),
        ReportDefHelper.GetReportColumn("DO Recd.", "DoRecd", count++,isTotal:true,Width:15, Align:TextAlign.Right),
        ReportDefHelper.GetReportColumn("DO Reqd.", "DoReqd", count++,isTotal:true,Width:15, Align:TextAlign.Right)
    };

            // Today Lifted
            columns[5].IsMultiLineHeader = true;
            columns[5].MultiLineHeader = new MultiLineHeader
            {
                HeaderLines = 2,
                HeaderTexts = new List<MultiLineHeaderText>
    {
        new MultiLineHeaderText
        {
            LineNumber = 1,
            Text = "Lifted",
            MergeColumnCount = 2,
            Align = TextAlign.Center
        },
        new MultiLineHeaderText
        {
            LineNumber = 2,
            Text = "Today",
            MergeColumnCount = 1,
            Align = TextAlign.Center
        }
    }
            };

            // Todate Lifted
            columns[6].IsMultiLineHeader = true;
            columns[6].MultiLineHeader = new MultiLineHeader
            {
                HeaderLines = 2,
                HeaderTexts = new List<MultiLineHeaderText>
    {
        new MultiLineHeaderText
        {
            LineNumber = 2,
            Text = "Todate",
            MergeColumnCount = 1,
            Align = TextAlign.Center
        }
    }
            };

            return columns;
        }

        #endregion

        #region Release Order Sales Summary
        public ReportDefinition BuildReleaseOrderSalesSummaryReportDefinition(string? InvoiceDate)
        {
            var def = new ReportDefinition
            {
                Headers =
                [
                    new ReportTextLine
                    {
                        Text =_clientName,
                        Align = TextAlign.Left
                    },
                    new ReportTextLine
                    {
                        Text = $"Release Order Sales Summary",
                        Align = TextAlign.Center
                    },
                    new ReportTextLine
                    {
                        Text = $" Date :  {InvoiceDate}",
                        Align = TextAlign.Right
                    }
                ],

                DetailLinesPerRecord = 1,

                PageSettings = new PageSettings
                {
                    PageLength = 67,
                    PageWidth = 165,
                    TopMargin = 2,
                    BottomMargin = 2,

                    ShowColumnSeparator = false,
                    ShowRowSeparator = false,
                    ShowColumnHeaderSeparator = true,

                    ShowPageTotal = false,
                    ShowRecordCount = true,
                    ShowGroupTotal = true,
                    ShowGrandTotal = true
                }
            };

            def.Columns.AddRange(BuildReleaseOrderSalesSummaryColumns());

            //def.GroupBy.Add(new GroupDefinition
            //{
            //    GroupName = "Agent Name",
            //    KeySelector = row =>
            //    {
            //        var dr = (DataRow)row;

            //        return $"{dr["AgentName"]}";
            //    }
            //});
            return def;
        }

        private List<ReportColumn> BuildReleaseOrderSalesSummaryColumns()
        {
            int count = 1;

            var columns = new List<ReportColumn>
    {
        ReportDefHelper.GetReportColumn(" Type .", "FREE", count++,Width:10),
        ReportDefHelper.GetReportColumn("Release Order No.", "RONUMBER", count++,Width:13),

        ReportDefHelper.GetReportColumn("Normal", "Normal", count++,Width:10),
        ReportDefHelper.GetReportColumn("Addl.", "Addl", count++,Width:30),

        ReportDefHelper.GetReportColumn("Today", "DispatchToday", count++,Width:10),
        ReportDefHelper.GetReportColumn("Todate", "DispatchTodate", count++,Width:10),

        ReportDefHelper.GetReportColumn("Return Stock ", "ReturnStock", count++, Width:13),
        ReportDefHelper.GetReportColumn("Balance ", "Balance", count++,Width:12)
    };

            // Today Lifted
            columns[4].IsMultiLineHeader = true;
            columns[4].MultiLineHeader = new MultiLineHeader
            {
                HeaderLines = 2,
                HeaderTexts = new List<MultiLineHeaderText>
    {
        new MultiLineHeaderText
        {
            LineNumber = 1,
            Text = "Despatch",
            MergeColumnCount = 2,
            Align = TextAlign.Center
        },
        new MultiLineHeaderText
        {
            LineNumber = 2,
            Text = "Today",
            MergeColumnCount = 1,
            Align = TextAlign.Center
        }
    }
            };

            // Todate Lifted
            columns[5].IsMultiLineHeader = true;
            columns[5].MultiLineHeader = new MultiLineHeader
            {
                HeaderLines = 2,
                HeaderTexts = new List<MultiLineHeaderText>
    {
        new MultiLineHeaderText
        {
            LineNumber = 2,
            Text = "Todate",
            MergeColumnCount = 1,
            Align = TextAlign.Center
        }
    }
            };

            return columns;
        }

        #endregion

        #region Agent Sale Summary
        public ReportDefinition BuildAgentSaleSummaryReportDefinition(string season , string Product)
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
                         Text = $"Season :- {season} {Product}",
                        Align = TextAlign.Left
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

            def.Columns.AddRange(BuildAgentSaleSummaryColumns());

            return def;
        }

        private List<ReportColumn> BuildAgentSaleSummaryColumns()
        {
            int count = 1;

            var columns = new List<ReportColumn>
         {
            ReportDefHelper.GetReportColumn("Advice Code", "AdviceNumber", count++),
            ReportDefHelper.GetReportColumn("Agent Name", "AgentName", count++),
            ReportDefHelper.GetReportColumn("Grade", "Grade", count++),
            
            ReportDefHelper.GetReportColumn("Rate", "Rate", count++),
            ReportDefHelper.GetReportColumn("Validity", "Validity", count++),
            ReportDefHelper.GetReportColumn("Sold", "Sold", count++, isTotal: true, Align:TextAlign.Right),
            
            ReportDefHelper.GetReportColumn("Today", "TodayLift", count++, isTotal: true, Align:TextAlign.Right),
            ReportDefHelper.GetReportColumn("Todate", "TodateLift", count++, isTotal: true, Align:TextAlign.Right),
            
            ReportDefHelper.GetReportColumn("Return Stock", "ReturnStock", count++, isTotal: true, Align:TextAlign.Right),
            ReportDefHelper.GetReportColumn("Balance", "Balance", count++, isTotal: true, Align:TextAlign.Right)
    };

            // Today Lifted
            columns[6].IsMultiLineHeader = true;
            columns[6].MultiLineHeader = new MultiLineHeader
            {
                HeaderLines = 2,
                HeaderTexts = new List<MultiLineHeaderText>
    {
        new MultiLineHeaderText
        {
            LineNumber = 1,
            Text = "Lifted",
            MergeColumnCount = 2,
            Align = TextAlign.Center
        },
        new MultiLineHeaderText
        {
            LineNumber = 2,
            Text = "Today",
            MergeColumnCount = 1,
            Align = TextAlign.Center
        }
    }
            };

            // Todate Lifted
            columns[7].IsMultiLineHeader = true;
            columns[7].MultiLineHeader = new MultiLineHeader
            {
                HeaderLines = 2,
                HeaderTexts = new List<MultiLineHeaderText>
    {
        new MultiLineHeaderText
        {
            LineNumber = 2,
            Text = "Todate",
            MergeColumnCount = 1,
            Align = TextAlign.Center
        }
    }
            };

            return columns;
        }

        #endregion

        #region Product Type Sale Summary
        public ReportDefinition BuildProductTypeSaleSummaryReportDefinition()
        {
            var def = new ReportDefinition
            {
                Headers =
                [
                    new ReportTextLine
                    {
                        Text =_clientName,
                        Align = TextAlign.Center
                    },
                    new ReportTextLine
                    {
                        Text = $"Product Type Sale Summary",
                        Align = TextAlign.Center
                    }
                ],

                DetailLinesPerRecord = 1,

                PageSettings = new PageSettings
                {
                    PageLength = 67,
                    PageWidth = 165,
                    TopMargin = 2,
                    BottomMargin = 2,

                    ShowColumnSeparator = false,
                    ShowRowSeparator = false,
                    ShowColumnHeaderSeparator = true,

                    ShowPageTotal = false,
                    ShowRecordCount = true,
                    ShowGroupTotal = true,
                    ShowGrandTotal = true
                }
            };

            def.Columns.AddRange(BuildProductTypeSaleSummaryColumns());

            def.GroupBy.Add(new GroupDefinition
            {
                GroupName = "Product Name",
                KeySelector = row =>
                {
                    var dr = (DataRow)row;

                    return $"{dr["PdName"]}";
                }
            });
            return def;
        }

        private List<ReportColumn> BuildProductTypeSaleSummaryColumns()
        {
            int count = 1;

            var columns = new List<ReportColumn>
    {
         ReportDefHelper.GetReportColumn("Season", "StSeason", count++, Width: 15),
         ReportDefHelper.GetReportColumn("Godown", "StGodown", count++, Width: 20),
         ReportDefHelper.GetReportColumn("Stock Name", "StName", count++, Width:30),
         ReportDefHelper.GetReportColumn("Grade", "PgName", count++, Width: 25),
         
         ReportDefHelper.GetReportColumn("Opening Qty", "OpeningQty", count++, isTotal: true, Width: 15, Align:TextAlign.Right),
         ReportDefHelper.GetReportColumn("Today", "ProductionToday", count++, isTotal: true, Width: 15, Align:TextAlign.Right),
         ReportDefHelper.GetReportColumn("Todate", "ProductionTodate", count++, isTotal: true, Width: 15, Align:TextAlign.Right),
         
         ReportDefHelper.GetReportColumn("Today", "DispatchToday", count++, isTotal: true, Width: 15, Align:TextAlign.Right),
         ReportDefHelper.GetReportColumn("Todate", "DispatchTodate", count++, isTotal: true, Width: 15, Align:TextAlign.Right),
         
         ReportDefHelper.GetReportColumn("Closing Stock", "ClosingStock", count++, isTotal: true, Width: 15, Align:TextAlign.Right)
    };

            // Today Production
            columns[5].IsMultiLineHeader = true;
            columns[5].MultiLineHeader = new MultiLineHeader
            {
                HeaderLines = 2,
                HeaderTexts = new List<MultiLineHeaderText>
    {
        new MultiLineHeaderText
        {
            LineNumber = 1,
            Text = "Production",
            MergeColumnCount = 2,
            Align = TextAlign.Center
        },
        new MultiLineHeaderText
        {
            LineNumber = 2,
            Text = "Today",
            MergeColumnCount = 1,
            Align = TextAlign.Center
        }
    }
            };

            // Todate Production
            columns[6].IsMultiLineHeader = true;
            columns[6].MultiLineHeader = new MultiLineHeader
            {
                HeaderLines = 2,
                HeaderTexts = new List<MultiLineHeaderText>
    {
        new MultiLineHeaderText
        {
            LineNumber = 2,
            Text = "Todate",
            MergeColumnCount = 1,
            Align = TextAlign.Center
        }
    }
            };

            // Today Dispatch
            columns[7].IsMultiLineHeader = true;
            columns[7].MultiLineHeader = new MultiLineHeader
            {
                HeaderLines = 2,
                HeaderTexts = new List<MultiLineHeaderText>
    {
        new MultiLineHeaderText
        {
            LineNumber = 1,
            Text = "Dispatch",
            MergeColumnCount = 2,
            Align = TextAlign.Center
        },
        new MultiLineHeaderText
        {
            LineNumber = 2,
            Text = "Today",
            MergeColumnCount = 1,
            Align = TextAlign.Center
        }
    }
            };

            // Todate Dispatch
            columns[8].IsMultiLineHeader = true;
            columns[8].MultiLineHeader = new MultiLineHeader
            {
                HeaderLines = 2,
                HeaderTexts = new List<MultiLineHeaderText>
    {
        new MultiLineHeaderText
        {
            LineNumber = 2,
            Text = "Todate",
            MergeColumnCount = 1,
            Align = TextAlign.Center
        }
    }
            };

            return columns;
        }

        #endregion


        #region Sale Order Report
        public ReportDefinition BuildSaleOrderReportDefinition()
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
                Text = $"Sale Order Report As On {DateTime.Now.ToString("dd/MMM/yyyy hh:mm tt")}",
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

            def.Columns.AddRange(BuildSaleOrderColumns());

            def.GroupBy.Add(new GroupDefinition
            {
                GroupName = "Sale Order Number",
                KeySelector = row =>
                {
                    var dr = (DataRow)row;

                    return $"{dr["PartySaleOrderNumber"]}";
                }
            });

            return def;
        }

        private List<ReportColumn> BuildSaleOrderColumns()
        {
            int count = 1;

            return
            [

               ReportDefHelper.GetReportColumn("Approval Status", "ApprovalStatus", count++),
               ReportDefHelper.GetReportColumn("Party Name", "PartyName", count++),
               ReportDefHelper.GetReportColumn("Party Order", "SO_PARTY", count++),     
               ReportDefHelper.GetReportColumn("Valid From", "DateFrom", count++),
               ReportDefHelper.GetReportColumn("Valid Till", "DateTill", count++),
               ReportDefHelper.GetReportColumn("Product", "Product", count++),
               ReportDefHelper.GetReportColumn("Product Grade", "ProductGrade", count++),
               ReportDefHelper.GetReportColumn("Season", "Season", count++),
               ReportDefHelper.GetReportColumn("Deal Qtl.", "QuantityInQTL", count++, isTotal: true,  Align:TextAlign.Right),
               ReportDefHelper.GetReportColumn("Rate", "Rate", count++, Align: TextAlign.Right),
               ReportDefHelper.GetReportColumn("LD. SL. Qty.", "Dispatch", count++, isTotal: true, Align:     TextAlign.Right),
               ReportDefHelper.GetReportColumn("Inv. Qty.", "InvoiceQuantity", count++, isTotal:true,      Align:TextAlign.Right),
               ReportDefHelper.GetReportColumn("Bal. Deal Qty.", "BalanceQuantityInQTL", count++,isTotal:       true,Align:TextAlign.Right),
               ReportDefHelper.GetReportColumn("Deal Reference", "Remark", count++),
               ReportDefHelper.GetReportColumn("Created By", "CreatedBy", count++),
               ReportDefHelper.GetReportColumn("Created At", "CreatedAt", count++),
               ReportDefHelper.GetReportColumn("Approved By", "ApprovedBy", count++),
               ReportDefHelper.GetReportColumn("HO Approval Date", "HOApprovalDate", count++)
            ];
        }

        #endregion

        #region Daily Production Report
        public ReportDefinition BuildDailyProductionReportDefinition()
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
                Text = "Sugar Daily Production Report",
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

            def.Columns.AddRange(BuildDailyProductionReportColumns());


            return def;
        }

        private List<ReportColumn> BuildDailyProductionReportColumns()
        {
            int count = 1;

            return
            [

               ReportDefHelper.GetReportColumn("Date", "date", count++),
               ReportDefHelper.GetReportColumn("Season", "SeasonName", count++),
               ReportDefHelper.GetReportColumn("Product", "Product", count++),     
               ReportDefHelper.GetReportColumn("Grade", "Grade", count++, Align:TextAlign.Right),
               ReportDefHelper.GetReportColumn("Product Grade Name", "ProductGradeName", count++),
               ReportDefHelper.GetReportColumn("Godown", "Godown", count++),
               ReportDefHelper.GetReportColumn("Qty. In. Qtl.", "QuantityInQuintal", count++ ,isTotal:true, Align:TextAlign.Right),
               
            ];
        }

        #endregion

        #endregion
    }
}
    