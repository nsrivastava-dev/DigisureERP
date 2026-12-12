//==============================Domain@Entities===============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 11 Aug 2026
//============================================================================
namespace DigisureERP.Domain.Entities.MATERIAL.Activity;
public class Quality
{
        public string QcItem { get; set; } = string.Empty;
        public int QcParam { get; set; }
        public decimal? QcValue { get; set; }
}