using DigisureERP.Application.Common.Export;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Application.DTOs.HRMS.Activities
{

    #region HRMS_EmployeeAccountsExportRow
    public class HRMS_EmployeeAccountsExportRow
    {
        //======= Row Number 1 ===========
        [Display(Name = "Employee Code")]
        [ExportColumn(1)]
        public string Eacode { get; set; }


        //======= Row Number 2 ===========
        [Display(Name = "Employee Sr. No.")]
        [ExportColumn(2)]
        public byte EaSrNo { get; set; }

        //======= Row Number 3 ===========
        [Display(Name = "Employee Account Type")]
        [ExportColumn(3)]
        public byte EaType { get; set; }

        //======= Row Number 4 ===========
        [Display(Name = "Employee Account Code")]
        [ExportColumn(4)]
        public string? EaAccountCode { get; set; }

        //======= Row Number 5 ===========
        [Display(Name = "Employee Amount")]
        [ExportColumn(5)]
        public decimal? EaAmount { get; set; }

        //======= Row Number 6 ===========
        [Display(Name = "Employee Start DedDate")]
        [ExportColumn(6)]
        public DateTime? EaStartDedDate { get; set; }

        //======= Row Number 7 ===========
        [Display(Name = "Employee End DedDate")]
        [ExportColumn(7)]
        public DateTime? EaEndDedDate { get; set; }

    }
    #endregion


    #region HRMS_EmployeeAccountsDtos  
    public class HRMS_EmployeeAccountsDtos
    {
        public string EaCode { get; set; }
        public byte EaSrNo { get; set; }
        public byte EaType { get; set; }
        public string? EaAccountCode { get; set; }
        public decimal? EaAmount { get; set; }
        public DateTime? EaStartDedDate { get; set; }
        public DateTime? EaEndDedDate { get; set; }
    }

    #endregion


    #region CreateHRMS_EmployeeAccountsDtos  
    public class CreateHRMS_EmployeeAccountsDtos
    {
        public string EaCode { get; set; }
        public byte EaSrNo { get; set; }
        public byte EaType { get; set; }
        public string? EaAccountCode { get; set; }
        public decimal? EaAmount { get; set; }
        public DateTime? EaStartDedDate { get; set; }
        public DateTime? EaEndDedDate { get; set; }
    }

    #endregion


    #region UpdateHRMS_EmployeeAccountsDtos  
    public class UpdateHRMS_EmployeeAccountsDtos
    {
        public string EaCode { get; set; }
        public byte EaSrNo { get; set; }
        public byte EaType { get; set; }
        public string? EaAccountCode { get; set; }
        public decimal? EaAmount { get; set; }
        public DateTime? EaStartDedDate { get; set; }
        public DateTime? EaEndDedDate { get; set; }
    }

    #endregion

}
