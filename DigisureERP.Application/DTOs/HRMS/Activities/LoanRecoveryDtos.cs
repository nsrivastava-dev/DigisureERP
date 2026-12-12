using DigisureERP.Application.Common.Export;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Application.DTOs.HRMS.Activities
{

    #region Export Rows of Loan Recovery
    public class HRMS_LoanRecoveryExportRow
    {

        //======= Row Number 1 ===========
        [Display(Name = "LrNumber")]
        [ExportColumn(1)]
        public int LrNumber { get; set; }
       


        //======= Row Number 2 ===========
        [Display(Name = "LrInstall")]
        [ExportColumn(2)]
        public byte LrInstall { get; set; }

        //======= Row Number 3 ===========
        [Display(Name = "LrDate")]
        [ExportColumn(3)]
        public DateTime LrDate { get; set; }


        //======= Row Number 4 ===========
        [Display(Name = "LrSheetNo")]
        [ExportColumn(4)]
        public int? LrSheetNo { get; set; }


        //======= Row Number 5 ===========
        [Display(Name = "LrAmount")]
        [ExportColumn(5)]
        public decimal? LrAmount { get; set; }

        //======= Row Number 6 ===========
        [Display(Name = "LrInterest")]
        [ExportColumn(6)]
        public decimal? LrInterest { get; set; }


        //======= Row Number 7 ===========
        [Display(Name = "LrType")]
        [ExportColumn(7)]
        public int? LrType { get; set; }
    }
    #endregion

    #region Loan Recovery
    public class HRMS_LoanRecoveryDtos
    {
        public int LrNumber { get; set; }
        public byte LrInstall { get; set; }
        public DateTime LrDate { get; set; }
        public int? LrSheetNo { get; set; }
        public decimal? LrAmount { get; set; }
        public decimal? LrInterest { get; set; }
        public int? LrType { get; set; }
    }

    #endregion

    #region Create Loan Recovery
    public class HRMS_CreateLoanRecoveryDtos
    {
        public int LrNumber { get; set; }
        public byte LrInstall { get; set; }
        public DateTime LrDate { get; set; }
        public int? LrSheetNo { get; set; }
        public decimal? LrAmount { get; set; }
        public decimal? LrInterest { get; set; }
        public int? LrType { get; set; }
    }
    #endregion

    #region Update Loan Recovery
    public class HRMS_UpdateLoanRecoveryDtos
    {
        public int LrNumber { get; set; }
        public byte LrInstall { get; set; }
        public DateTime LrDate { get; set; }
        public int? LrSheetNo { get; set; }
        public decimal? LrAmount { get; set; }
        public decimal? LrInterest { get; set; }
        public int? LrType { get; set; }
    }
    #endregion

}