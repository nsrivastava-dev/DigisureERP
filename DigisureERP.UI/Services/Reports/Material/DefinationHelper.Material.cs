
using DigisureERP.ReportRenderer;
namespace DigisureERP.UI.Services
{
    public partial class DefinationHelper
    {
        #region Material

        #region Material Purchase Order Details
        public ReportDefinition BuildPurchaseOrderDetailsReportDefinition()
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
                Text = "Purchase Order Details",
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

            def.Columns.AddRange(BuildPurchaseOrderDetailsColumns());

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

        private List<ReportColumn> BuildPurchaseOrderDetailsColumns()
        {
            int count = 1;
            return
            [

                ReportDefHelper.GetReportColumn("Purchase Number","PurchaseNumber",count++),
        ReportDefHelper.GetReportColumn("Purchase Date","PurchaseDate",count++),
        ReportDefHelper.GetReportColumn("Party Name","Party_Name",count++),
        ReportDefHelper.GetReportColumn("Purchase Order Amount","PurchaseOrderAmount",count++,isTotal:true),
        ReportDefHelper.GetReportColumn("Payment Term Condition","Payment_Term_Condition",count++),
        ReportDefHelper.GetReportColumn("Material Receipt Amount","Material_Receipt_Amount",count++,isTotal:true),
        ReportDefHelper.GetReportColumn("Bill Passed After GI","Bill_Passed_After_GI",count++,isTotal:true),

    ];
        }
        #endregion


        #region Material Purchase Order LOI
        public ReportDefinition BuildPurchaseOrderLOIReportDefinition()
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
                Text = "Purchase Order LOI",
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

            def.Columns.AddRange(BuildPurchaseOrderLOIColumns());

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

        private List<ReportColumn> BuildPurchaseOrderLOIColumns()
        {
            int count = 1;
            return
            [

             ReportDefHelper.GetReportColumn("Order Type Code", "Order_Type_Code", count++),
     ReportDefHelper.GetReportColumn("Order Type Name", "Order_Type_Name", count++),
     ReportDefHelper.GetReportColumn("Order Number", "Order_Number", count++),
     ReportDefHelper.GetReportColumn("Order Date", "Order_Date", count++),
     ReportDefHelper.GetReportColumn("LOI Ref", "LOI_Ref", count++),
     ReportDefHelper.GetReportColumn("Supplier Code", "Supplier_Code", count++),
     ReportDefHelper.GetReportColumn("Supplier Name", "Supplier_Name", count++),
     ReportDefHelper.GetReportColumn("Supplier Address", "Supplier_Address", count++),
     ReportDefHelper.GetReportColumn("Supplier Contact", "Supplier_Contact", count++)


            ];
        }
        #endregion


        #region Material Contractor Chargeable
        public ReportDefinition BuildContractorChargeableReportDefinition()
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
                Text = "Contractor Chargeable",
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

            def.Columns.AddRange(BuildContractorChargeableColumns());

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

        private List<ReportColumn> BuildContractorChargeableColumns()
        {
            int count = 1;
            return
            [
                  ReportDefHelper.GetReportColumn("Issue Date", "IssueDate", count++),
                  ReportDefHelper.GetReportColumn("Invoice No", "InvoiceNo", count++),
                  ReportDefHelper.GetReportColumn("Item Code", "ItemCode", count++),
                  ReportDefHelper.GetReportColumn("Item Name", "ItemName", count++),
                  ReportDefHelper.GetReportColumn("UOM", "UOM", count++),
                  ReportDefHelper.GetReportColumn("Quantity", "Quantity", count++, isTotal: true),
                  ReportDefHelper.GetReportColumn("Contactor Name", "ContactorName", count++),

    ];
        }
        #endregion


        #region Material Indent
        public ReportDefinition BuildIndentReportDefinition()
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
                Text = "Indent",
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

            def.Columns.AddRange(BuildIndentColumns());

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

        private List<ReportColumn> BuildIndentColumns()
        {
            int count = 1;
            return
            [
                  ReportDefHelper.GetReportColumn("Issue Date", "IssueDate", count++),
                  ReportDefHelper.GetReportColumn("Item Code", "ItemCode", count++),
                  ReportDefHelper.GetReportColumn("Item Name", "ItemName", count++),
                  ReportDefHelper.GetReportColumn("UOM", "UOM", count++),
                  ReportDefHelper.GetReportColumn("Issued Quantity", "IssuedQuantity", count++, isTotal: true),
                  ReportDefHelper.GetReportColumn("Rate", "Rate", count++, isTotal: true),
                  ReportDefHelper.GetReportColumn("Amount", "Amount", count++, isTotal: true),
                  ReportDefHelper.GetReportColumn("Cost Centre", "CostCentre", count++),
                  ReportDefHelper.GetReportColumn("Cost CentreName", "CostCentreName", count++),
                  ReportDefHelper.GetReportColumn("Expense Indent By", "ExpenseIndentBy", count++),
                  ReportDefHelper.GetReportColumn("Expense", "ExpenseName", count++),

    ];
        }
        #endregion


        #region Material NRGP_RGP
        public ReportDefinition BuildNRGP_RGPReportDefinition()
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
                Text = "NRGP_RGP",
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

            def.Columns.AddRange(BuildNRGP_RGPColumns());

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

        private List<ReportColumn> BuildNRGP_RGPColumns()
        {
            int count = 1;
            return
            [
                  ReportDefHelper.GetReportColumn("Challan No", "Challan_NO", count++),
                  ReportDefHelper.GetReportColumn("Chalan Date", "ChalanDate", count++),
                  ReportDefHelper.GetReportColumn("Vendor Code", "VendorCode", count++),
                  ReportDefHelper.GetReportColumn("Vendor Name", "VendorName", count++),
                  ReportDefHelper.GetReportColumn("Vendor GST No", "VendorGSTNo", count++),
                  ReportDefHelper.GetReportColumn("Quantity", "Quantity", count++, isTotal: true),
                  ReportDefHelper.GetReportColumn("Value", "Value", count++, isTotal: true),
                  ReportDefHelper.GetReportColumn("Receipt Qty", "ReceiptQty", count++),
                  ReportDefHelper.GetReportColumn("Balance", "Balance", count++),
                  ReportDefHelper.GetReportColumn("Received Date", "ReceivedDate", count++),
                  ReportDefHelper.GetReportColumn("Responsible Person", "ResponsiblePerson", count++),
                  ReportDefHelper.GetReportColumn("Nature Of Job", "NatureOfJob", count++),
                  ReportDefHelper.GetReportColumn("Remarks", "Remarks", count++),

    ];
        }
        #endregion


        #region Material Pending PO
        public ReportDefinition BuildPendingPOReportDefinition()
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
                Text = "PendingPO",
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

            def.Columns.AddRange(BuildPendingPOColumns());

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

        private List<ReportColumn> BuildPendingPOColumns()
        {
            int count = 1;
            return
            [
                 ReportDefHelper.GetReportColumn("Purchase Order Number", "PurchaseOrderNumber", count++),
                 ReportDefHelper.GetReportColumn("PO Type", "PoType", count++),
                 ReportDefHelper.GetReportColumn("Purchase Order Date", "PurchaseOrderDate", count++),
                 ReportDefHelper.GetReportColumn("Delivery Date", "DeliveryDate", count++),
                 ReportDefHelper.GetReportColumn("Vendor Code", "VendorCode", count++),
                 ReportDefHelper.GetReportColumn("Vendor Name", "VendorName", count++),
                 ReportDefHelper.GetReportColumn("Freight", "Freight", count++, isTotal: true),
                 ReportDefHelper.GetReportColumn("Item Code", "ItemCode", count++),
                 ReportDefHelper.GetReportColumn("Item Name", "ItemName", count++),
                 ReportDefHelper.GetReportColumn("UOM", "UOM", count++),
                 ReportDefHelper.GetReportColumn("Qty", "Qty", count++, isTotal: true),
                 ReportDefHelper.GetReportColumn("Basic Rate", "BasicRate", count++, isTotal: true),
                 ReportDefHelper.GetReportColumn("Basic Cost", "BasicCost", count++, isTotal: true),
                 ReportDefHelper.GetReportColumn("Receipt Qty", "ReceiptQty", count++, isTotal: true),
                 ReportDefHelper.GetReportColumn("Balance PO Qty", "BalancePOQty", count++, isTotal: true),
                 ReportDefHelper.GetReportColumn("Indent No", "Indent_No", count++),
                 ReportDefHelper.GetReportColumn("Indentor Code", "Indentor_Code", count++),
                 ReportDefHelper.GetReportColumn("Indentor Name", "Indentor_Name", count++),

    ];
        }
        #endregion


        #region Material Pending PR
        public ReportDefinition BuildPendingPRReportDefinition()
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
                Text = "PendingPR",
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

            def.Columns.AddRange(BuildPendingPRColumns());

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

        private List<ReportColumn> BuildPendingPRColumns()
        {
            int count = 1;
            return
            [
                 ReportDefHelper.GetReportColumn("Item No For Purchase Requisition", "ItemNoForPurchaseRequisition", count++),
                 ReportDefHelper.GetReportColumn("Purchase Requisition No", "PurchaseRequisitionNo", count++),
                 ReportDefHelper.GetReportColumn("Requisition Date", "RequisitionDate", count++),
                 ReportDefHelper.GetReportColumn("Indent Type", "IndentType", count++),
                 ReportDefHelper.GetReportColumn("PO No", "PONo", count++),
                 ReportDefHelper.GetReportColumn("Item Code", "ItemCode", count++),
                 ReportDefHelper.GetReportColumn("Item Description", "ItemDescription", count++),
                 ReportDefHelper.GetReportColumn("Receipt Qty", "ReceiptQty", count++, isTotal: true),
                 ReportDefHelper.GetReportColumn("Price In PR", "PriceInPR", count++, isTotal: true),
                 ReportDefHelper.GetReportColumn("Total Item Value", "TotalItemValue", count++, isTotal: true),
                 ReportDefHelper.GetReportColumn("In PO Qty", "InPoQty", count++, isTotal: true),
                 ReportDefHelper.GetReportColumn("Balance Item Qty", "BalanceItemQty", count++, isTotal: true),
                 ReportDefHelper.GetReportColumn("WBS Element", "WBSElement", count++),
                 ReportDefHelper.GetReportColumn("Item Delivery Date", "ItemDeliveryDate", count++),
                 ReportDefHelper.GetReportColumn("Category", "Category", count++),
                 ReportDefHelper.GetReportColumn("Requisitioner Name", "RequistionerName", count++),
                 ReportDefHelper.GetReportColumn("Release Status", "ReleaseStatus", count++),
                 ReportDefHelper.GetReportColumn("Release Date", "ReleaseDate", count++),

    ];
        }
        #endregion


        #region Material Receipt Register
        public ReportDefinition BuildReceiptRegisterReportDefinition()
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
                Text = "Receipt Register",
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

            def.Columns.AddRange(BuildReceiptRegisterColumns());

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

        private List<ReportColumn> BuildReceiptRegisterColumns()
        {
            int count = 1;
            return
            [
                 ReportDefHelper.GetReportColumn("Receipt Date", "ReceiptDate", count++),
                 ReportDefHelper.GetReportColumn("Material Code", "MaterialCode", count++),
                 ReportDefHelper.GetReportColumn("Material Description", "MaterialDescription", count++),
                 ReportDefHelper.GetReportColumn("UOM", "UOM", count++),
                 ReportDefHelper.GetReportColumn("Quantity", "Quantity", count++, isTotal: true),
                 ReportDefHelper.GetReportColumn("Purchase Order", "PurchaseOrder", count++),
                 ReportDefHelper.GetReportColumn("Vendor Code", "VendorCode", count++),
                 ReportDefHelper.GetReportColumn("Vendor Name", "VendorName", count++),
                 ReportDefHelper.GetReportColumn("Bill No", "BillNo", count++),
                 ReportDefHelper.GetReportColumn("Bill Date", "BillDate", count++),
                 ReportDefHelper.GetReportColumn("Department", "Department", count++),
                 ReportDefHelper.GetReportColumn("Remarks", "Remarks", count++),

    ];
        }
        #endregion


        #region Material Stock Inventory
        public ReportDefinition BuildStockInventoryReportDefinition()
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
                Text = "Stock Inventory",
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

            def.Columns.AddRange(BuildStockInventoryColumns());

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

        private List<ReportColumn> BuildStockInventoryColumns()
        {
            int count = 1;
            return
            [           
                 ReportDefHelper.GetReportColumn("Plant", "Plant", count++),
                 ReportDefHelper.GetReportColumn("Material", "Material", count++),
                 ReportDefHelper.GetReportColumn("Material Description", "MaterialDescription", count++),
                 ReportDefHelper.GetReportColumn("Location", "Loc", count++),
                 ReportDefHelper.GetReportColumn("Category Name", "CategoryName", count++),
                 ReportDefHelper.GetReportColumn("Description Of Storage Location", "DescrOfStorageLoc", count++),
    ];
        }
        #endregion


        #region Material  Stock Ledger Summary
        public ReportDefinition BuildStockLedgerSummaryReportDefinition()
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
                Text = "Stock Ledger Summary",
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

            def.Columns.AddRange(BuildStockLedgerSummaryColumns());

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

        private List<ReportColumn> BuildStockLedgerSummaryColumns()
        {
            int count = 1;
            return
            [
                 ReportDefHelper.GetReportColumn("Date", "Date", count++),
                 ReportDefHelper.GetReportColumn("Opening Stock", "OpeningStock", count++),
                 ReportDefHelper.GetReportColumn("Opening Value", "OpeningValue", count++),              
                 ReportDefHelper.GetReportColumn("Item Code", "ItemCode", count++),
                 ReportDefHelper.GetReportColumn("Item Name", "ItemName", count++),                
                 ReportDefHelper.GetReportColumn("Received Quantity", "ReceivedQuantity", count++, isTotal: true),
                 ReportDefHelper.GetReportColumn("Received Value", "ReceivedValue", count++, isTotal: true),                 
                 ReportDefHelper.GetReportColumn("Issue Quantity", "IssueQuantity", count++, isTotal: true),
                 ReportDefHelper.GetReportColumn("Issue Value", "IssueValue", count++, isTotal: true),               
                 ReportDefHelper.GetReportColumn("Balance Quantity", "BalanceQuantity", count++),
                 ReportDefHelper.GetReportColumn("Balance Value", "BalanceValue", count++),
    ];
        }
        #endregion



        #region Material Purchase Order Register
        public ReportDefinition BuildPurchaseOrderRegisterReportDefinition()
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
                Text = "Purchase Order Register",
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

            def.Columns.AddRange(BuildPurchaseOrderRegisterColumns());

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

        private List<ReportColumn> BuildPurchaseOrderRegisterColumns()
        {
            int count = 1;
            return
            [

                ReportDefHelper.GetReportColumn("Purchase Order Date","PoDate",count++),
                ReportDefHelper.GetReportColumn("Purchase Order Number","PoNumber",count++),
                ReportDefHelper.GetReportColumn("Indent Number","IndentNumber",count++),
                ReportDefHelper.GetReportColumn("Vendor Code","VendorCode",count++),
                ReportDefHelper.GetReportColumn("Vendor Name","VendorName",count++),
                ReportDefHelper.GetReportColumn("Item Code","ItemCode",count++),
                ReportDefHelper.GetReportColumn("Item Name","ItemName",count++),
                ReportDefHelper.GetReportColumn("Uom","Uom",count++),
                ReportDefHelper.GetReportColumn("Quantity","Quantity",count++,isTotal:true),
                ReportDefHelper.GetReportColumn("Rate","Rate",count++,isTotal:true),
                ReportDefHelper.GetReportColumn("Discount","Discount",count++,isTotal:true),
                ReportDefHelper.GetReportColumn("Value","Value",count++,isTotal:true),
                ReportDefHelper.GetReportColumn("Delivery Date","DeliveryDate",count++),

    ];
        }
        #endregion


        #region Stock Position Receipt Issue Report
        public ReportDefinition BuildStockPositionReportDefinition()
        {
            var def = new ReportDefinition
            {
                Headers =
                [
                    new ReportTextLine { Text = _clientName, Align = TextAlign.Center },
                    new ReportTextLine { Text = "Stock Position (Receipt / Issue)", Align = TextAlign.Center }
                ],

                DetailLinesPerRecord = 1,

                PageSettings = new PageSettings
                {
                    PageLength = 67,
                    PageWidth = 180,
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

            int count = 1;
            def.Columns.AddRange([
                ReportDefHelper.GetReportColumn("Sr No",          "SrNo",          count++),
                ReportDefHelper.GetReportColumn("Item Code",      "ItemCode",      count++),
                ReportDefHelper.GetReportColumn("Item Name",      "ItemName",      count++),
                ReportDefHelper.GetReportColumn("UOM",            "ItemUom",       count++),
                ReportDefHelper.GetReportColumn("Category",       "CategoryName",  count++),
                ReportDefHelper.GetReportColumn("Main Group",     "MainGroupName", count++),
                ReportDefHelper.GetReportColumn("Opening Qty",    "OpeningQty",    count++, isTotal: true),
                ReportDefHelper.GetReportColumn("Opening Amt",    "OpeningAmt",    count++, isTotal: true),
                ReportDefHelper.GetReportColumn("Receipt Qty",    "ReceiptQty",    count++, isTotal: true),
                ReportDefHelper.GetReportColumn("Receipt Amt",    "ReceiptAmt",    count++, isTotal: true),
                ReportDefHelper.GetReportColumn("Issue Qty",      "IssueQty",      count++, isTotal: true),
                ReportDefHelper.GetReportColumn("Issue Amt",      "IssueAmt",      count++, isTotal: true),
                ReportDefHelper.GetReportColumn("Closing Qty",    "ClosingQty",    count++, isTotal: true),
                ReportDefHelper.GetReportColumn("Closing Amt",    "ClosingAmt",    count++, isTotal: true),
            ]);

            return def;
        }
        #endregion

        #endregion
    }
}
