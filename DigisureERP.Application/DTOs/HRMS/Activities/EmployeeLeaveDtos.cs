using DigisureERP.Application.Common.Export;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Application.DTOs.HRMS.Activities
{

    #region Export Rows 
    public class HRMS_EmployeeLeaveExportRow
    {
        //======= Row Number 1 ===========
        [Display(Name = "Employee Leave Code")]
        [ExportColumn(1)]
        public string ElCode { get; set; } = string.Empty;


        //======= Row Number 2 ===========
        [Display(Name = "ElHlHead")]
        [ExportColumn(2)]
        public string ElLhHead { get; set; } = string.Empty;

        //======= Row Number 3 ===========
        [Display(Name = "Employee Leave Dataperiod")]
        [ExportColumn(3)]
        public short ElDataperiod { get; set; }


        //======= Row Number 4 ===========
        [Display(Name = "Employee Leave Opening")]
        [ExportColumn(4)]
        public decimal? ElOpening { get; set; }


        //======= Row Number 5 ===========
        [Display(Name = "Employee Leave Used")]
        [ExportColumn(5)]
        public decimal? ElUsed { get; set; }


        //======= Row Number 6 ===========
        [Display(Name = "Employee Leave Encashed")]
        [ExportColumn(6)]
        public decimal? ElEncashed { get; set; }


        //======= Row Number 7 ===========
        [Display(Name = "Employee Leave Lapsed")]
        [ExportColumn(7)]
        public decimal? ElLapsed { get; set; }

    }
    #endregion


    #region Employee Leavel Dtos

    public class HRMS_EmployeeLeaveDtos
    {
        public string ElCode { get; set; } = string.Empty;

        public string ElLhHead { get; set; } = string.Empty;

        public short ElDataperiod { get; set; }

        public decimal? ElUsed { get; set; }

        public decimal? ElEncashed { get; set; }

        public decimal? ElLapsed { get; set; }

        public decimal? ElOpening { get; set; }
    }

    #endregion


    #region Create Employee Leavel Dtos

    public class HRMS_CreateEmployeeLeaveDtos
    {
        public string ElCode { get; set; } = string.Empty;

        public string ElLhHead { get; set; } = string.Empty;

        public short ElDataperiod { get; set; }

        public decimal? ElUsed { get; set; }

        public decimal? ElEncashed { get; set; }

        public decimal? ElLapsed { get; set; }

        public decimal? ElOpening { get; set; }
    }
    #endregion


    #region Update Employee Leavel Dtos

    public class HRMS_UpdateEmployeeLeaveDtos
    {
        public string ElCode { get; set; } = string.Empty;

        public string ElLhHead { get; set; } = string.Empty;

        public short ElDataperiod { get; set; }

        public decimal? ElUsed { get; set; }

        public decimal? ElEncashed { get; set; }

        public decimal? ElLapsed { get; set; }

        public decimal? ElOpening { get; set; }
    }
    #endregion

}
