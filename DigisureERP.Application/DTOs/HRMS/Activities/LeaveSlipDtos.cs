using DigisureERP.Application.Common.Export;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Application.DTOs.HRMS.Activities
{

    #region HRMS Export LeaveSlipDtos
    public class HRMS_LeaveSlipExportRowDtos
    {
        //======= Row Number 1 ===========
        [Display(Name = "LsNumber")]
        [ExportColumn(1)]
        public int LsNumber { get; set; }


        //======= Row Number 2 ===========
        [Display(Name = "LsLhCode")]
        [ExportColumn(2)]
        public string LsLhCode { get; set; } = string.Empty;


        //======= Row Number 3 ===========
        [Display(Name = "LsEmployee")]
        [ExportColumn(3)]
        public string LsEmployee { get; set; } = string.Empty;


        //======= Row Number 4 ===========
        [Display(Name = "LsStartDate")]
        [ExportColumn(4)]
        public DateTime LsStartDate { get; set; }


        //======= Row Number 5 ===========
        [Display(Name = "LsDuration")]
        [ExportColumn(5)]
        public decimal? LsDuration { get; set; }


        //======= Row Number 6 ===========
        [Display(Name = "LsApprover")]
        [ExportColumn(6)]
        public string? LsApprover { get; set; }


        //======= Row Number 7 ===========
        [Display(Name = "LsExcess")]
        [ExportColumn(7)]
        public bool? LsExcess { get; set; }


        //======= Row Number 8 ===========
        [Display(Name = "LsFsHalf")]
        [ExportColumn(8)]
        public bool? LsFsHalf { get; set; }


        //======= Row Number 9 ===========
        [Display(Name = "LsCancel")]
        [ExportColumn(9)]
        public bool? LsCancel { get; set; }


        //======= Row Number 10 ===========
        [Display(Name = "LsLeaveAsAbsent")]
        [ExportColumn(10)]
        public bool? LsLeaveAsAbsent { get; set; }
    }

    #endregion


    #region HRMS LeaveSlipDtos
        public class HRMS_LeaveSlipDtos
    {
        public int LsNumber { get; set; }

        public string LsLhCode { get; set; } = string.Empty;

        public string LsEmployee { get; set; } = string.Empty;

        public DateTime LsStartDate { get; set; }

        public decimal? LsDuration { get; set; }

        public string? LsApprover { get; set; }

        public bool? LsExcess { get; set; }

        public bool? LsFsHalf { get; set; }

        public bool? LsCancel { get; set; }

        public bool? LsLeaveAsAbsent { get; set; }
    }

    #endregion


    #region HRMS Create LeaveSlipDtos
    public class HRMS_CreateLeaveSlipDtos
    {
        public int LsNumber { get; set; }

        public string LsLhCode { get; set; } = string.Empty;

        public string LsEmployee { get; set; } = string.Empty;

        public DateTime LsStartDate { get; set; }

        public decimal? LsDuration { get; set; }

        public string? LsApprover { get; set; }

        public bool? LsExcess { get; set; }

        public bool? LsFsHalf { get; set; }

        public bool? LsCancel { get; set; }

        public bool? LsLeaveAsAbsent { get; set; }
    }

    #endregion


    #region HRMS Update LeaveSlipDtos
    public class HRMS_UpdateLeaveSlipDtos
    {
        public int LsNumber { get; set; }

        public string LsLhCode { get; set; } = string.Empty;

        public string LsEmployee { get; set; } = string.Empty;

        public DateTime LsStartDate { get; set; }

        public decimal? LsDuration { get; set; }

        public string? LsApprover { get; set; }

        public bool? LsExcess { get; set; }

        public bool? LsFsHalf { get; set; }

        public bool? LsCancel { get; set; }

        public bool? LsLeaveAsAbsent { get; set; }
    }

    #endregion
}
