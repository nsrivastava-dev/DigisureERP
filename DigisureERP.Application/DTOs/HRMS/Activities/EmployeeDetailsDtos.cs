using DigisureERP.Application.Common.Export;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Application.DTOs.HRMS.Activities
{

    #region HRMS_EmpDetailsExportRow

    public class HRMS_EmpDetailsExportRow
    {
        [Display(Name = "Employee Code")]
        [ExportColumn(1)]
        public string? EdCode { get; set; }

        [Display(Name = "Salary Head")]
        [ExportColumn(2)]
        public string? EdSlHead { get; set; }

        [Display(Name = "Percent")]
        [ExportColumn(3)]
        public decimal? EdPercent { get; set; }

        [Display(Name = "Amount")]
        [ExportColumn(4)]
        public decimal? EdAmount { get; set; }

        [Display(Name = "Of Season Amount")]
        [ExportColumn(5)]
        public decimal? EdOfSeasonAmount { get; set; }

        [Display(Name = "Lock")]
        [ExportColumn(6)]
        public bool? EdLock { get; set; }
    }

    #endregion


    #region HRMS_EmpDetailsLookupDto

    public class HRMS_EmpDetailsLookupDto
    {
        public string? id { get; set; }
        public string? name { get; set; } = "";
    }

    #endregion


    #region HRMS_EmpDetailsDto

    public class HRMS_EmpDetailsDto
    {
        public string EdCode { get; set; } = string.Empty;

        public string EdSlHead { get; set; } = string.Empty;

        public decimal? EdPercent { get; set; }

        public decimal? EdAmount { get; set; }

        public decimal? EdOfSeasonAmount { get; set; }

        public bool? EdLock { get; set; }
    }

    #endregion


    #region HRMS_CreateEmpDetailsDto

    public class HRMS_CreateEmpDetailsDto
    {
        public string EdCode { get; set; } = string.Empty;

        public string EdSlHead { get; set; } = string.Empty;

        public decimal? EdPercent { get; set; }

        public decimal? EdAmount { get; set; }

        public decimal? EdOfSeasonAmount { get; set; }

        public bool? EdLock { get; set; }
    }

    #endregion


    #region HRMS_UpdateEmpDetailsDto

    public class HRMS_UpdateEmpDetailsDto
    {
        public string EdCode { get; set; } = string.Empty;

        public string EdSlHead { get; set; } = string.Empty;

        public decimal? EdPercent { get; set; }

        public decimal? EdAmount { get; set; }

        public decimal? EdOfSeasonAmount { get; set; }

        public bool? EdLock { get; set; }
    }

    #endregion


}
