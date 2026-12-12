using DigisureERP.ReportRenderer;

namespace DigisureERP.UI.Services { 
    public partial class DefinationHelper
    {
        #region Report Defintion  HRMS

        #region Employee Regsiter Report Definition
        public ReportDefinition BuildEmployeeRegsiterReportDefinition()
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
                        Text = "Employee Register",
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

            def.Columns.AddRange(BuildColumns());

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

        private List<ReportColumn> BuildColumns()
        {
            int count = 1;

            return
            [
                ReportDefHelper.GetReportColumn("Employee Code", "E_CODE", count++),
                        ReportDefHelper.GetReportColumn("Employee Name", "E_NAME", count++),
                        ReportDefHelper.GetReportColumn("First Name", "E_FIRST_NAME", count++),
                        ReportDefHelper.GetReportColumn("Middle Name", "E_MIDDLE_NAME", count++),
                        ReportDefHelper.GetReportColumn("Last Name", "E_LAST_NAME", count++),
                        ReportDefHelper.GetReportColumn("Father Name", "E_FATHER", count++),
                        ReportDefHelper.GetReportColumn("Date of Birth", "E_DOB", count++),
                        ReportDefHelper.GetReportColumn("Date of Joining", "E_DOJ", count++),
                        ReportDefHelper.GetReportColumn("Confirmation Date", "E_CON_DATE", count++),
                        ReportDefHelper.GetReportColumn("Date of Retirement", "E_DOR", count++),
                        ReportDefHelper.GetReportColumn("Permanent Address", "E_PADD", count++),
                        ReportDefHelper.GetReportColumn("Correspondence Address", "E_CADD", count++),
                        ReportDefHelper.GetReportColumn("Section", "E_SECTION", count++),
                        ReportDefHelper.GetReportColumn("Grade", "E_GRADE", count++),
                        ReportDefHelper.GetReportColumn("Basic", "E_BASIC", count++),
                        ReportDefHelper.GetReportColumn("PAN No", "E_PAN_NO", count++),
                        ReportDefHelper.GetReportColumn("Account No", "E_ACCOUNT", count++),
                        ReportDefHelper.GetReportColumn("Category", "E_CATEGORY", count++),
                        ReportDefHelper.GetReportColumn("Designation", "E_DESIG", count++),
                        ReportDefHelper.GetReportColumn("Pay Mode", "E_PAY_MODE", count++),
                        ReportDefHelper.GetReportColumn("Sex", "E_SEX", count++),
                        ReportDefHelper.GetReportColumn("Weekly Off", "E_WEEKLY_OFF", count++),
                        ReportDefHelper.GetReportColumn("Over Time", "E_OVER_TIME", count++),
                        ReportDefHelper.GetReportColumn("Over Time Rate", "E_OVER_TIME_RATE", count++),
                        ReportDefHelper.GetReportColumn("Married", "E_MARRIED", count++),
                        ReportDefHelper.GetReportColumn("Blood Group", "E_BLOOD_GROUP", count++),
                        ReportDefHelper.GetReportColumn("Card Number", "E_CARD_NUMBER", count++),
                        ReportDefHelper.GetReportColumn("Seasonal", "E_SEASONAL", count++),
                        ReportDefHelper.GetReportColumn("Skill Type", "E_SKILL_TYPE", count++),
                        ReportDefHelper.GetReportColumn("Class", "E_CLASS", count++),
                        ReportDefHelper.GetReportColumn("Non PF", "E_NON_PF", count++),
                        ReportDefHelper.GetReportColumn("Shift Start", "E_Shift_Start", count++),
                        ReportDefHelper.GetReportColumn("PF No", "e_pfno", count++),
                        ReportDefHelper.GetReportColumn("Bank", "e_bank", count++),
                        ReportDefHelper.GetReportColumn("Off Season Basic", "E_OF_Season_Basic", count++),
                        ReportDefHelper.GetReportColumn("Department", "E_DEPARTMENT", count++),
                        ReportDefHelper.GetReportColumn("Club Member", "E_Club_Member", count++),
                        ReportDefHelper.GetReportColumn("Guardian Name", "E_Guardian_Name", count++),
                        ReportDefHelper.GetReportColumn("Guardian Address", "E_Guardian_Add", count++),
                        ReportDefHelper.GetReportColumn("Guardian Relation", "E_Guardian_Relation", count++),
                        ReportDefHelper.GetReportColumn("Off Season Shift", "E_Shift_Start_OffSeason", count++),
                        ReportDefHelper.GetReportColumn("Off Season Weekly Off", "E_WEEKLY_OFF_OffSeason", count++),
                        ReportDefHelper.GetReportColumn("Leave CF Not Applicable", "E_LeaveCF_Not_Applicable", count++),
                        ReportDefHelper.GetReportColumn("Mobile No", "E_Mobile_No", count++),
                        ReportDefHelper.GetReportColumn("IFSC Code", "E_IFSC_CODE", count++),
                        ReportDefHelper.GetReportColumn("Card Type", "E_Card_type", count++),
                        ReportDefHelper.GetReportColumn("Email", "EmailAddress", count++),
                        ReportDefHelper.GetReportColumn("UAN Number", "E_UAN_Number", count++),
                        ReportDefHelper.GetReportColumn("Aadhar No", "E_Aadhar_No", count++),
                        ReportDefHelper.GetReportColumn("Location", "E_Location", count++),
                        ReportDefHelper.GetReportColumn("Manager Code", "ManagerCode", count++),
                        ReportDefHelper.GetReportColumn("Is Manager", "IsManager", count++),
                        ReportDefHelper.GetReportColumn("ER Code", "E_ER_CODE", count++),
                        ReportDefHelper.GetReportColumn("Time Office User", "IsTimeOfficeUser", count++),
                        ReportDefHelper.GetReportColumn("Shift Code", "ST_CODE", count++),
                        ReportDefHelper.GetReportColumn("Shift Name", "ST_NAME", count++),
                        ReportDefHelper.GetReportColumn("Shift Start", "ST_START", count++),
                        ReportDefHelper.GetReportColumn("Shift End", "ST_END", count++),
                        ReportDefHelper.GetReportColumn("Break Start", "ST_BREAK_START", count++),
                        ReportDefHelper.GetReportColumn("Break End", "ST_BREAK_END", count++),
                        ReportDefHelper.GetReportColumn("General Shift", "ST_GENERAL_SHIFT", count++),
                        ReportDefHelper.GetReportColumn("Next Shift", "st_next_shift", count++),
                        ReportDefHelper.GetReportColumn("Break Applicable", "ST_Break_Applicable", count++)
            ];
        }

        #endregion

        #region Employee CTC Report Definition
        public ReportDefinition BuildEmployeeCTCReportDefinition()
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
                        Text = "Employee CTC",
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

            def.Columns.AddRange(BuildEmployeeCTCColumns());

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

        private List<ReportColumn> BuildEmployeeCTCColumns()
        {
            int count = 1;

            return
            [
                ReportDefHelper.GetReportColumn("Employee Code", "Employee_Code", count++),
        ReportDefHelper.GetReportColumn("Employee Name", "Employee_Name", count++),
        ReportDefHelper.GetReportColumn("Date of Joining", "Date_Of_Joining", count++),

        // Shift
        ReportDefHelper.GetReportColumn("Shift Code", "Shift_Code", count++),
        ReportDefHelper.GetReportColumn("Shift Name", "Shift_Name", count++),
        ReportDefHelper.GetReportColumn("Shift Start Time", "Shift_Start_Time", count++),
        ReportDefHelper.GetReportColumn("Shift End Time", "Shift_End_Time", count++),

        // Grade
        ReportDefHelper.GetReportColumn("Grade Code", "Grade_Code", count++),
        ReportDefHelper.GetReportColumn("Grade Name", "Grade_Name", count++),

        // Category
        ReportDefHelper.GetReportColumn("Category Code", "Category_Code", count++),
        ReportDefHelper.GetReportColumn("Category Name", "Category_Name", count++),

        // Location
        ReportDefHelper.GetReportColumn("Location Code", "Location_Code", count++),
        ReportDefHelper.GetReportColumn("Location Name", "Location_Name", count++),

        // Department
        ReportDefHelper.GetReportColumn("Department Code", "Department_Code", count++),
        ReportDefHelper.GetReportColumn("Department Name", "Department_Name", count++),

        // Designation
        ReportDefHelper.GetReportColumn("Designation Code", "Designation_Code", count++),
        ReportDefHelper.GetReportColumn("Designation Name", "Designation_Name", count++),

        // Section
        ReportDefHelper.GetReportColumn("Section Code", "Section_Code", count++),
        ReportDefHelper.GetReportColumn("Section Name", "Section_Name", count++),

        ReportDefHelper.GetReportColumn("Job Role", "Job_Role", count++),

        // Salary
        ReportDefHelper.GetReportColumn("Basic Salary", "Basic_Salary", count++),
        ReportDefHelper.GetReportColumn(
            "Variable Dearness Allowance",
            "Variable_Dearness_Allowance",
            count++),

        ReportDefHelper.GetReportColumn(
            "Fixed DA",
            "Fixed_DA",
            count++),

        ReportDefHelper.GetReportColumn(
            "House Rent Allowance",
            "House_Rent_Allowance",
            count++),

        ReportDefHelper.GetReportColumn(
            "Medical Allowance",
            "Medical_Allowance",
            count++),

        ReportDefHelper.GetReportColumn(
            "Transport Allowance",
            "Transport_Allowance",
            count++),

        ReportDefHelper.GetReportColumn(
            "Special Allowance",
            "Special_Allowance",
            count++),

        ReportDefHelper.GetReportColumn(
            "Employer PF Contribution",
            "Employer_PF_Contribution",
            count++),

        ReportDefHelper.GetReportColumn(
            "Monthly CTC",
            "Monthly_CTC",
            count++)
            ];
        }

        #endregion

        #region Employee Salary Register
        public ReportDefinition BuildSalaryRegisterReportDefinition()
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
                        Text = "Employee Salary Register",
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

            def.Columns.AddRange(BuildSalaryRegisterColumns());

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

        private List<ReportColumn> BuildSalaryRegisterColumns()
        {
            int count = 1;

            return
            [
                // Employee
                ReportDefHelper.GetReportColumn("Employee Code", "EmployeeCode", count++),
        ReportDefHelper.GetReportColumn("Employee Name", "EmployeeName", count++),

        // Organization
        ReportDefHelper.GetReportColumn("Grade", "Grade", count++),
        ReportDefHelper.GetReportColumn("Designation", "Designation", count++),
        ReportDefHelper.GetReportColumn("Category", "Category", count++),
        ReportDefHelper.GetReportColumn("Location", "Location", count++),
        ReportDefHelper.GetReportColumn("Department", "Department", count++),
        ReportDefHelper.GetReportColumn("Section", "Section", count++),

        // Attendance / Days
        ReportDefHelper.GetReportColumn("CTC Per Monthly", "CTCPerMonthly", count++),
        ReportDefHelper.GetReportColumn("Calendar Days", "CalanderDays", count++),
        ReportDefHelper.GetReportColumn("LWP Days", "LWPDays", count++),
        ReportDefHelper.GetReportColumn("Paid Off Days", "PaidOffDays", count++),
        ReportDefHelper.GetReportColumn("Payable Days", "PayableDays", count++),
        ReportDefHelper.GetReportColumn("Arrear Days", "ArrearDays", count++),

        // Earnings
        ReportDefHelper.GetReportColumn("Basic Salary", "BasicSalary", count++),
        ReportDefHelper.GetReportColumn("VDA", "VDA", count++),
        ReportDefHelper.GetReportColumn("FA", "FA", count++),
        ReportDefHelper.GetReportColumn("Arrear", "Arrear", count++),
        ReportDefHelper.GetReportColumn("Special Allowance", "SpecialAllowance", count++),
        ReportDefHelper.GetReportColumn("Transport Allowance", "TransportAllowance", count++),
        ReportDefHelper.GetReportColumn("HRA", "HRA", count++),
        ReportDefHelper.GetReportColumn("Gross Salary", "GrossSalary", count++),

        // Deductions
        ReportDefHelper.GetReportColumn("Canteen", "Canteen", count++),
        ReportDefHelper.GetReportColumn("Charity", "Charity", count++),
        ReportDefHelper.GetReportColumn("Electricity", "Electricity", count++),
        ReportDefHelper.GetReportColumn("Misc Recovery", "MiscRecovery", count++),
        ReportDefHelper.GetReportColumn("Bus", "Bus", count++),
        ReportDefHelper.GetReportColumn("Vehicle", "Vehicle", count++),
        ReportDefHelper.GetReportColumn("Club", "Club", count++),
        ReportDefHelper.GetReportColumn("LIC", "LIC", count++),
        ReportDefHelper.GetReportColumn("House Rent Deduction", "HouseRentDeduction", count++),
        ReportDefHelper.GetReportColumn("Medical", "Medical", count++),
        ReportDefHelper.GetReportColumn("Income Tax", "IncomeTax", count++),
        ReportDefHelper.GetReportColumn("EPF", "EPF", count++),
        ReportDefHelper.GetReportColumn("Voluntary PF", "VolPF", count++),

        // Final
        ReportDefHelper.GetReportColumn("Total Deduction", "TotalDeduction", count++),
        ReportDefHelper.GetReportColumn("Net Payable", "NetPayable", count++)
            ];
        }
        #endregion

        #region Provisional Monthly Salary Register

        public ReportDefinition BuildProvisionalMonthlySalaryRegisterReportDefinition()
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
                Text = "Provisional Monthly Salary Register",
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

            def.Columns.AddRange(BuildProvisionalMonthlySalaryRegisterColumns());

            return def;
        }

        private List<ReportColumn> BuildProvisionalMonthlySalaryRegisterColumns()
        {
            int count = 1;

            return
            [
                ReportDefHelper.GetReportColumn("Employee Code", "EmployeeCode", count++),
        ReportDefHelper.GetReportColumn("Employee Name", "Employee_Name", count++),
        ReportDefHelper.GetReportColumn("Designation", "Designation", count++),
        ReportDefHelper.GetReportColumn("Category", "Category", count++),
        ReportDefHelper.GetReportColumn("Rate", "Rate", count++),

        ReportDefHelper.GetReportColumn("Calendar Days", "Calendar_Days", count++),
        ReportDefHelper.GetReportColumn("LOP Days", "Salary_Current_Month_LOP_Days", count++),
        ReportDefHelper.GetReportColumn("Paid Off Days", "Current_Month_Paid_Off_Days", count++),
        ReportDefHelper.GetReportColumn("Payable Days", "Salary_Current_Month_Payable_Days", count++),

        ReportDefHelper.GetReportColumn("Basic+VDA+FA Actual", "Basic_VDA_FDA_Actual", count++),
        ReportDefHelper.GetReportColumn("Basic Salary", "Basic_Salary_M", count++),
        ReportDefHelper.GetReportColumn("VDA", "VDA", count++),
        ReportDefHelper.GetReportColumn("FA", "FA", count++),

        ReportDefHelper.GetReportColumn("Earning", "Earning", count++),
        ReportDefHelper.GetReportColumn("Total Retaining Earning", "Total_Amount_Retaining_Earning", count++),

        ReportDefHelper.GetReportColumn("Bonus 8.33%", "Bonus_8_33_Percent", count++),
        ReportDefHelper.GetReportColumn("Bonus 20%", "Bonus_20_Percent", count++),
        ReportDefHelper.GetReportColumn("Gratuity Provision", "Gratuity_Provision", count++),
        ReportDefHelper.GetReportColumn("PL Provision", "PL_Provision", count++),
        ReportDefHelper.GetReportColumn("Retaining Provision", "Retaining_Provision", count++)
            ];
        }

        #endregion

        #region Employee Shift Report Definition

        public ReportDefinition BuildEmployeeShiftReportDefinition()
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
                Text = "Employee Shift",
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

            def.Columns.AddRange(BuildEmployeeShiftColumns());

            return def;
        }

        private List<ReportColumn> BuildEmployeeShiftColumns()
        {
            int count = 1;

            return
            [
                ReportDefHelper.GetReportColumn("Employee Code", "E_CODE", count++),
        ReportDefHelper.GetReportColumn("Employee Name", "E_NAME", count++),
        ReportDefHelper.GetReportColumn("First Name", "E_FIRST_NAME", count++),
        ReportDefHelper.GetReportColumn("Middle Name", "E_MIDDLE_NAME", count++),
        ReportDefHelper.GetReportColumn("Last Name", "E_LAST_NAME", count++),
        ReportDefHelper.GetReportColumn("Father Name", "E_FATHER", count++),
        ReportDefHelper.GetReportColumn("Date of Joining", "E_DOJ", count++),
        ReportDefHelper.GetReportColumn("Grade", "E_GRADE", count++),
        ReportDefHelper.GetReportColumn("Basic", "E_BASIC", count++),
        ReportDefHelper.GetReportColumn("PAN No", "E_PAN_NO", count++),

        // Shift Details
        ReportDefHelper.GetReportColumn("Shift Code", "ST_CODE", count++),
        ReportDefHelper.GetReportColumn("Shift Name", "ST_NAME", count++),
        ReportDefHelper.GetReportColumn("Shift Start", "ST_START", count++),
        ReportDefHelper.GetReportColumn("Shift End", "ST_END", count++),
        ReportDefHelper.GetReportColumn("Break Start", "ST_BREAK_START", count++),
        ReportDefHelper.GetReportColumn("Break End", "ST_BREAK_END", count++),
        ReportDefHelper.GetReportColumn("General Shift", "ST_GENERAL_SHIFT", count++),
        ReportDefHelper.GetReportColumn("Next Shift", "st_next_shift", count++),
        ReportDefHelper.GetReportColumn("Break Applicable", "ST_Break_Applicable", count++)
            ];
        }

        #endregion

        #region Employee Basic Details Report Definition

        public ReportDefinition BuildEmployeeBasicDetailsReportDefinition()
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
                Text = "Employee Basic Details",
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

            def.Columns.AddRange(BuildEmployeeBasicDetailsColumns());

            return def;
        }

        private List<ReportColumn> BuildEmployeeBasicDetailsColumns()
        {
            int count = 1;

            return
            [
                ReportDefHelper.GetReportColumn("Emp. Code", "E_CODE", count++),
        ReportDefHelper.GetReportColumn("Emp. Name", "E_NAME", count++),
        ReportDefHelper.GetReportColumn("E FIRST NAME", "E_FIRST_NAME", count++),
        ReportDefHelper.GetReportColumn("E MIDDLE NAME", "E_MIDDLE_NAME", count++),
        ReportDefHelper.GetReportColumn("E LAST NAME", "E_LAST_NAME", count++),
        ReportDefHelper.GetReportColumn("Father Name", "E_FATHER", count++),
        ReportDefHelper.GetReportColumn("Date of Birth", "E_DOB", count++),
        ReportDefHelper.GetReportColumn("E DOJ", "E_DOJ", count++),
        ReportDefHelper.GetReportColumn("E CON DATE", "E_CON_DATE", count++),
        ReportDefHelper.GetReportColumn("E DOR", "E_DOR", count++),
        ReportDefHelper.GetReportColumn("E PADD", "E_PADD", count++),
        ReportDefHelper.GetReportColumn("E CADD", "E_CADD", count++),
        ReportDefHelper.GetReportColumn("Section", "E_SECTION", count++),
        ReportDefHelper.GetReportColumn("E GRADE", "E_GRADE", count++),
        ReportDefHelper.GetReportColumn("E DESIG", "E_DESIG", count++),
        ReportDefHelper.GetReportColumn("E Mobile No", "E_Mobile_No", count++),
        ReportDefHelper.GetReportColumn("EmailAddress", "EmailAddress", count++),
        ReportDefHelper.GetReportColumn("E UAN Number", "E_UAN_Number", count++),
        ReportDefHelper.GetReportColumn("E Aadhar No", "E_Aadhar_No", count++)
            ];
        }

        #endregion


        #region Attendance Report Definition

        public ReportDefinition     BuildAttendanceReportDefinition()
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
                Text = "Monthly Attendance Report",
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

            def.Columns.AddRange(BuildAttendanceColumns());

            return def;
        }

        private List<ReportColumn> BuildAttendanceColumns()
        {
            int count = 1;

            return
            [
                ReportDefHelper.GetReportColumn(
            "Emp. Code",
            "EMP_CODE",
            count++),

        ReportDefHelper.GetReportColumn(
            "Emp. Name",
            "EMP_NAME",
            count++),

        ReportDefHelper.GetReportColumn(
            "Department",
            "DEPARTMENT",
            count++),

        ReportDefHelper.GetReportColumn(
            "Designation",
            "DESIGNATION",
            count++),

        ReportDefHelper.GetReportColumn(
            "Total Working Hours",
            "TOTAL_WORKING_HOURS",
            count++),

        ReportDefHelper.GetReportColumn(
            "Description",
            "Description",
            count++),

        ReportDefHelper.GetReportColumn(
            "1",
            "Day_1",
            count++),

        ReportDefHelper.GetReportColumn(
            "2",
            "Day_2",
            count++),

        ReportDefHelper.GetReportColumn(
            "3",
            "Day_3",
            count++),

        ReportDefHelper.GetReportColumn(
            "4",
            "Day_4",
            count++),

        ReportDefHelper.GetReportColumn(
            "5",
            "Day_5",
            count++),

        ReportDefHelper.GetReportColumn(
            "6",
            "Day_6",
            count++),

        ReportDefHelper.GetReportColumn(
            "7",
            "Day_7",
            count++),

        ReportDefHelper.GetReportColumn(
            "8",
            "Day_8",
            count++),

        ReportDefHelper.GetReportColumn(
            "9",
            "Day_9",
            count++),

        ReportDefHelper.GetReportColumn(
            "10",
            "Day_10",
            count++),

        ReportDefHelper.GetReportColumn(
            "11",
            "Day_11",
            count++),

        ReportDefHelper.GetReportColumn(
            "12",
            "Day_12",
            count++),

        ReportDefHelper.GetReportColumn(
            "13",
            "Day_13",
            count++),

        ReportDefHelper.GetReportColumn(
            "14",
            "Day_14",
            count++),

        ReportDefHelper.GetReportColumn(
            "15",
            "Day_15",
            count++),

        ReportDefHelper.GetReportColumn(
            "16",
            "Day_16",
            count++),

        ReportDefHelper.GetReportColumn(
            "17",
            "Day_17",
            count++),

        ReportDefHelper.GetReportColumn(
            "18",
            "Day_18",
            count++),

        ReportDefHelper.GetReportColumn(
            "19",
            "Day_19",
            count++),

        ReportDefHelper.GetReportColumn(
            "20",
            "Day_20",
            count++),

        ReportDefHelper.GetReportColumn(
            "21",
            "Day_21",
            count++),

        ReportDefHelper.GetReportColumn(
            "22",
            "Day_22",
            count++),

        ReportDefHelper.GetReportColumn(
            "23",
            "Day_23",
            count++),

        ReportDefHelper.GetReportColumn(
            "24",
            "Day_24",
            count++),

        ReportDefHelper.GetReportColumn(
            "25",
            "Day_25",
            count++),

        ReportDefHelper.GetReportColumn(
            "26",
            "Day_26",
            count++),

        ReportDefHelper.GetReportColumn(
            "27",
            "Day_27",
            count++),

        ReportDefHelper.GetReportColumn(
            "28",
            "Day_28",
            count++),

        ReportDefHelper.GetReportColumn(
            "29",
            "Day_29",
            count++),

        ReportDefHelper.GetReportColumn(
            "30",
            "Day_30",
            count++),

        ReportDefHelper.GetReportColumn(
            "31",
            "Day_31",
            count++)
            ];
        }

        #endregion


        #region Attendance Register Report Definition

        public ReportDefinition BuildAttendanceRegisterReportDefinition()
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
                Text = "Monthly Attendance Report",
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

            def.Columns.AddRange(BuildAttendanceRegisterColumns());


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

        private List<ReportColumn> BuildAttendanceRegisterColumns()
        {
            int count = 1;

            return
            [
               ReportDefHelper.GetReportColumn("Emp. Code", "ECode", count++),
               ReportDefHelper.GetReportColumn("Emp. Name", "EName", count++),
               ReportDefHelper.GetReportColumn("Emp. Father Name", "EFather", count++),
               ReportDefHelper.GetReportColumn("Emp. PfNo.", "EPfNo", count++),
               ReportDefHelper.GetReportColumn("Department Code", "DepartmentCode", count++),
               ReportDefHelper.GetReportColumn("Department Code", "DepartmentName", count++),
               ReportDefHelper.GetReportColumn("Designation", "DESIGNATION", count++),
               ReportDefHelper.GetReportColumn("Total Working Hours", "TOTAL_WORKING_HOURS", count++),
               ReportDefHelper.GetReportColumn("Description", "Description", count++),
               ReportDefHelper.GetReportColumn("1", "Day_1", count++),
               ReportDefHelper.GetReportColumn("2", "Day_2", count++),
               ReportDefHelper.GetReportColumn("3", "Day_3", count++),
               ReportDefHelper.GetReportColumn("4", "Day_4", count++),
               ReportDefHelper.GetReportColumn("5", "Day_5", count++),
               ReportDefHelper.GetReportColumn("6", "Day_6", count++),
               ReportDefHelper.GetReportColumn("7", "Day_7", count++),
               ReportDefHelper.GetReportColumn("8", "Day_8", count++),
               ReportDefHelper.GetReportColumn("9", "Day_9", count++),
               ReportDefHelper.GetReportColumn("10", "Day_10", count++),
               ReportDefHelper.GetReportColumn("11", "Day_11", count++),
               ReportDefHelper.GetReportColumn("12", "Day_12", count++),
               ReportDefHelper.GetReportColumn("13", "Day_13", count++),
               ReportDefHelper.GetReportColumn("14", "Day_14", count++),
               ReportDefHelper.GetReportColumn("15", "Day_15", count++),
               ReportDefHelper.GetReportColumn( "16", "Day_16", count++),
               ReportDefHelper.GetReportColumn("17", "Day_17", count++),
               ReportDefHelper.GetReportColumn("18", "Day_18", count++),
               ReportDefHelper.GetReportColumn("19", "Day_19", count++),
               ReportDefHelper.GetReportColumn("20", "Day_20", count++),
               ReportDefHelper.GetReportColumn("21","Day_21", count++),
               ReportDefHelper.GetReportColumn("22", "Day_22", count++),
               ReportDefHelper.GetReportColumn("23", "Day_23", count++),
               ReportDefHelper.GetReportColumn("24", "Day_24", count++),
               ReportDefHelper.GetReportColumn("25", "Day_25", count++),
               ReportDefHelper.GetReportColumn("26", "Day_26", count++),
               ReportDefHelper.GetReportColumn("27", "Day_27", count++),
               ReportDefHelper.GetReportColumn("28", "Day_28", count++),
               ReportDefHelper.GetReportColumn("29", "Day_29", count++),
               ReportDefHelper.GetReportColumn("30", "Day_30", count++),
               ReportDefHelper.GetReportColumn("31", "Day_31", count++)];
        }

        #endregion

        #endregion
    }
}
