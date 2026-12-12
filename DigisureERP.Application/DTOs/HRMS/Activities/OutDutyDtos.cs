using DigisureERP.Application.Common.Export;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Application.DTOs.HRMS.Activities
{
    
    #region HRMS_OutDutyExportRow
    public class HRMS_OutDutyExportRow
    {
        //======= Row Number 1 ===========
        [Display(Name = "OdNumber")]
        [ExportColumn(1)]
        public int OdNumber { get; set; }


        //======= Row Number 2 ===========
        [Display(Name = "OdEmployee")]
        [ExportColumn(2)]
        public string OdEmployee { get; set; }


        //======= Row Number 3 ===========
        [Display(Name = "OdStastDate")]
        [ExportColumn(3)]
        public DateTime OdStastDate { get; set; }


        //======= Row Number 4 ===========
        [Display(Name = "OdDuration")]
        [ExportColumn(4)]
        public decimal? OdDuration { get; set; }


        //======= Row Number 5 ===========
        [Display(Name = "OdAppRover")]
        [ExportColumn(5)]
        public string? OdAppRover { get; set; }


        //======= Row Number 6 ===========
        [Display(Name = "OdCancle")]
        [ExportColumn(6)]
        public bool? OdCancle { get; set; }

        //======= Row Number 7 ===========
        [Display(Name = "OdFsHalf")]
        [ExportColumn(7)]
        public bool? OdFsHalf { get; set; }
    }
    #endregion

    #region Out Duty Dtos
    public class HRMS_OutDutyDtos
    {
        public int OdNumber { get; set; }
        public string OdEmployee { get; set; }
        public DateTime OdStastDate { get; set; }
        public decimal? OdDuration { get; set; }
        public string? OdAppRover { get; set; }
        public bool? OdCancle { get; set; }
        public bool? OdFsHalf { get; set; }
    }
    #endregion

    #region Create Out Duty Dtos
    public class HRMS_CreateOutDutyDtos
    {
        public int OdNumber { get; set; }
        public string OdEmployee { get; set; }
        public DateTime OdStastDate { get; set; }
        public decimal? OdDuration { get; set; }
        public string? OdAppRover { get; set; }
        public bool? OdCancle { get; set; }
        public bool? OdFsHalf { get; set; }
    }

    #endregion

    #region Update Out Duty Dtos
    public class HRMS_UpdateOutDutyDtos
    {
        public int OdNumber { get; set; }
        public string OdEmployee { get; set; }
        public DateTime OdStastDate { get; set; }
        public decimal? OdDuration { get; set; }
        public string? OdAppRover { get; set; }
        public bool? OdCancle { get; set; }
        public bool? OdFsHalf { get; set; }
    }

    #endregion

}
