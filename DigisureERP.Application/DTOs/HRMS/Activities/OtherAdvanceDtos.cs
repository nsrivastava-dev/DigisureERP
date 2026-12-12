using DigisureERP.Application.Common.Export;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Application.DTOs.HRMS.Activities
{

    #region HRMS_OtherAdvanceExportRow
    public class HRMS_OtherAdvanceExportRow
    {
        //======= Row Number 1 ===========
        [Display(Name = "OaEmployee")]
        [ExportColumn(1)]
        public string OaEmployee { get; set; }


        //======= Row Number 2 ===========
        [Display(Name = "OaType")]
        [ExportColumn(2)]
        public byte OaType { get; set; }


        //======= Row Number 3 ===========
        [Display(Name = "OaYear")]
        [ExportColumn(3)]
        public short OaYear { get; set; }


        //======= Row Number 4 ===========
        [Display(Name = "OaHead")]
        [ExportColumn(4)]
        public string OaHead { get; set; }


        //======= Row Number 5 ===========
        [Display(Name = "LApprover")]
        [ExportColumn(5)]
        public decimal? OaAmount { get; set; }


        //======= Row Number 6 ===========
        [Display(Name = "LAmount")]
        [ExportColumn(6)]
        public int OaMonth { get; set; }
    }
    #endregion


    #region HRMS_OtherAdvanceDtos
    public class HRMS_OtherAdvanceDtos
    {
        public string OaEmployee { get; set; }
        public byte OaType { get; set; }
        public short OaYear { get; set; }
        public string OaHead { get; set; }
        public decimal? OaAmount { get; set; }
        public int OaMonth { get; set; }
    }

    #endregion


    #region HRMS_CreateOtherAdvanceDtos
    public class HRMS_CreateOtherAdvanceDtos
    {
        public string OaEmployee { get; set; }
        public byte OaType { get; set; }
        public short OaYear { get; set; }
        public string OaHead { get; set; }
        public decimal? OaAmount { get; set; }
        public int OaMonth { get; set; }
    }
    #endregion


    #region HRMS_UpdateOtherAdvanceDtos
    public class HRMS_UpdateOtherAdvanceDtos
    {
        public string OaEmployee { get; set; }
        public byte OaType { get; set; }
        public short OaYear { get; set; }
        public string OaHead { get; set; }
        public decimal? OaAmount { get; set; }
        public int OaMonth { get; set; }
    }

    #endregion
}
