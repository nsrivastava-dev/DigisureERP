using System.Data;
using Dapper;
using DigisureERP.Application.Interfaces.Material.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Material.Master;
using DigisureERP.Infrastructure.Persistence;
//==============================Infrastructure@Repositories===================
//== AUTHOR NAME : Gaurav Shukla
//== CREATE DATE : 28 Sep 2026
//============================================================================
namespace DigisureERP.Infrastructure.Repositories.Material.Master;

public class OrderTypeRepository : IOrderTypeRepository
{
    private readonly DapperContext _ctx;
    public OrderTypeRepository(DapperContext ctx) => _ctx = ctx;

    #region GetAllAsync
    public async Task<IEnumerable<OrderType>> GetAllAsync()
        => await _ctx.Connection.QueryAsync<OrderType>
        (
            "[Material].[Order_Type_GetAll]"
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );
    #endregion

    

    

    

    

}