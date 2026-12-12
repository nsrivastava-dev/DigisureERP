using DigisureERP.Application.Common.Export;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Application.DTOs.HRMS.Activities
{
    #region HRMS_LoansExportRow
    public class HRMS_LoansExportRow
    {

        //======= Row Number 1 ===========
        [Display(Name = "LNumber")]
        [ExportColumn(1)]
        public string? LNumber { get; set; }


        //======= Row Number 2 ===========
        [Display(Name = "LDate")]
        [ExportColumn(2)]
        public string? LDate { get; set; }


        //======= Row Number 3 ===========
        [Display(Name = "LEmployee")]
        [ExportColumn(3)]
        public string? LEmployee { get; set; }


        //======= Row Number 4 ===========
        [Display(Name = "LType")]
        [ExportColumn(4)]
        public string LType { get; set; } = string.Empty;


        //======= Row Number 5 ===========
        [Display(Name = "LApprover")]
        [ExportColumn(5)]
        public string? LApprover { get; set; }


        //======= Row Number 6 ===========
        [Display(Name = "LAmount")]
        [ExportColumn(6)]
        public decimal LAmount { get; set; }


        //======= Row Number 7 ===========
        [Display(Name = "LInterest")]
        [ExportColumn(7)]
        public decimal? LInterest { get; set; }


        //======= Row Number 8 ===========
        [Display(Name = "LInstallAmount")]
        [ExportColumn(8)]
        public decimal LInstallAmount { get; set; }


        //======= Row Number 9 ===========
        [Display(Name = "LNoOfInstall")]
        [ExportColumn(9)]
        public byte? LNoOfInstall { get; set; }


        //======= Row Number 10 ===========
        [Display(Name = "LCycle")]
        [ExportColumn(10)]
        public byte? LCycle { get; set; }


        //======= Row Number 11 ===========
        [Display(Name = "LRecAmount")]
        [ExportColumn(11)]
        public decimal? LRecAmount { get; set; }


        //======= Row Number 12 ===========
        [Display(Name = "LVchType")]
        [ExportColumn(12)]
        public string? LVchType { get; set; }


        //======= Row Number 13 ===========
        [Display(Name = "LVchNumber")]
        [ExportColumn(13)]
        public int? LVchNumber { get; set; }

    }
    #endregion

    #region HRMS_LoansDtos
    public class HRMS_LoansDtos
    {
        public int LNumber { get; set; }

        public DateTime LDate { get; set; }

        public string LEmployee { get; set; } = string.Empty;

        public string LType { get; set; } = string.Empty;

        public string? LApprover { get; set; }

        public decimal LAmount { get; set; }

        public decimal? LInterest { get; set; }

        public decimal LInstallAmount { get; set; }

        public byte? LNoOfInstall { get; set; }

        public byte? LCycle { get; set; }

        public decimal? LRecAmount { get; set; }

        public string? LVchType { get; set; }

        public int? LVchNumber { get; set; }
    }
    #endregion

    #region HRMS_CreateLoansDtos
    public class HRMS_CreateLoansDtos
    {
        public int LNumber { get; set; }

        public DateTime LDate { get; set; }

        public string LEmployee { get; set; } = string.Empty;

        public string LType { get; set; } = string.Empty;

        public string? LApprover { get; set; }

        public decimal LAmount { get; set; }

        public decimal? LInterest { get; set; }

        public decimal LInstallAmount { get; set; }

        public byte? LNoOfInstall { get; set; }

        public byte? LCycle { get; set; }

        public decimal? LRecAmount { get; set; }

        public string? LVchType { get; set; }

        public int? LVchNumber { get; set; }
    }
    #endregion

    #region HRMS_UpdateLoansDtos
    public class HRMS_UpdateLoansDtos
    {
        public int LNumber { get; set; }

        public DateTime LDate { get; set; }

        public string LEmployee { get; set; } = string.Empty;

        public string LType { get; set; } = string.Empty;

        public string? LApprover { get; set; }

        public decimal LAmount { get; set; }

        public decimal? LInterest { get; set; }

        public decimal LInstallAmount { get; set; }

        public byte? LNoOfInstall { get; set; }

        public byte? LCycle { get; set; }

        public decimal? LRecAmount { get; set; }

        public string? LVchType { get; set; }

        public int? LVchNumber { get; set; }
    }
    #endregion
}
