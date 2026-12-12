using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Application.Interfaces.Material.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Material.Master;

//==============================Application@Services==========================
//== AUTHOR NAME : GAURAV SHUKLA
//== CREATE DATE : 28 Sep 2026
//============================================================================
namespace DigisureERP.Application.Services.Material.Master;

public class OrderTypeService
{
    #region Initialization

    private readonly IOrderTypeRepository _repo;

    public OrderTypeService(IOrderTypeRepository repo) => _repo = repo;

    #endregion


    #region GetAllAsync

    public async Task<IEnumerable<Material_OrderTypeDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);

    #endregion


    #region MapToDto

    private static Material_OrderTypeDto MapToDto(OrderType e) => new()
    {
        OtCode = e.OtCode,
        OtName = e.OtName,
        OtLNumber = e.OtLNumber,
        OtPrefix = e.OtPrefix,
        OtType = e.OtType
    };

    #endregion
}