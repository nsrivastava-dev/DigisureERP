using Dapper;
using DigisureERP.Application.Interfaces.Gate.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Gate.Activities;
using DigisureERP.Infrastructure.Persistence;
using System.Data;

namespace DigisureERP.Infrastructure.Repositories.Gate.Activities
{
    public class Gate_TruckSlipRepository : Gate_ITruckSlipRepository
    {
        private readonly DapperContext _ctx;

        public Gate_TruckSlipRepository(DapperContext ctx)
            => _ctx = ctx;

        #region GetAllAsync

        public async Task<IEnumerable<Gate_TruckSlip>> GetAllAsync()
        {
            return await _ctx.Connection.QueryAsync<Gate_TruckSlip>(
                "[Gate].[TruckSlip_GetAll]",
                commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction);
        }

        #endregion

        #region GetByIdAsync

        public async Task<Gate_TruckSlip?> GetByIdAsync(int id)
        {
            return await _ctx.Connection.QueryFirstOrDefaultAsync<Gate_TruckSlip>(
                "[Gate].[TruckSlip_Get]",
                new
                {
                    SlipNo = id
                },
                commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction);
        }

        #endregion

        #region AddAsync

        public async Task<CommonResponse> AddAsync(Gate_TruckSlip entity)
        {
            var res = new CommonResponse();

            try
            {
                var resData =
                    await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                        "[Gate].[TruckSlip_Insert]",
                        new
                        {
                            SlipNo = entity.SlipNumber,
                            SlipDate = entity.SlipDate,
                            Vehicle = entity.Vehicle,
                            Driver = entity.Driver,
                            SaleCode = entity.SaleCode,
                            ReturnDate = entity.ReturnDate,
                            UCode = entity.UserCode,
                            DriverLicenseNo = entity.DriverLicenseNo,
                            GrossWeight = entity.GrossWeight,
                            TareWeight = entity.TareWeight,
                            GrossDate = entity.GrossDate,
                            TareDate = entity.TareDate,
                            Dataperiod = entity.DataPeriod
                        },
                        commandType: CommandType.StoredProcedure,
                        transaction: _ctx.Transaction);

                if (resData != null)
                {
                    res.Success = resData.Success;
                    res.Message = resData.Message;
                    res.Code = resData.Code;
                }
            }
            catch (Exception ex)
            {
                res.Success = false;
                res.Message = ex.Message;
                res.Code = "999";
            }

            return res;
        }

        #endregion

        #region UpdateAsync

        public async Task<CommonResponse> UpdateAsync(Gate_TruckSlip entity)
        {
            var res = new CommonResponse();

            try
            {
                var resData =
                    await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                        "[Gate].[TruckSlip_Update]",
                        new
                        {
                            SlipNo = entity.SlipNumber,
                            SlipDate = entity.SlipDate,
                            Vehicle = entity.Vehicle,
                            Driver = entity.Driver,
                            SaleCode = entity.SaleCode,
                            ReturnDate = entity.ReturnDate,
                            UCode = entity.UserCode,
                            DriverLicenseNo = entity.DriverLicenseNo,
                            GrossWeight = entity.GrossWeight,
                            TareWeight = entity.TareWeight,
                            GrossDate = entity.GrossDate,
                            TareDate = entity.TareDate,
                            Dataperiod = entity.DataPeriod
                        },
                        commandType: CommandType.StoredProcedure,
                        transaction: _ctx.Transaction);

                if (resData != null)
                {
                    res.Success = resData.Success;
                    res.Message = resData.Message;
                    res.Code = resData.Code;
                }
            }
            catch (Exception ex)
            {
                res.Success = false;
                res.Message = ex.Message;
                res.Code = "999";
            }

            return res;
        }

        #endregion

        #region DeleteAsync

        public async Task<CommonResponse> DeleteAsync(int id)
        {
            var res = new CommonResponse();

            try
            {
                var resData =
                    await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                        "[Gate].[TruckSlip_Delete]",
                        new
                        {
                            SlipNo = id
                        },
                        commandType: CommandType.StoredProcedure,
                        transaction: _ctx.Transaction);

                if (resData != null)
                {
                    res.Success = resData.Success;
                    res.Message = resData.Message;
                    res.Code = resData.Code;
                }
            }
            catch (Exception ex)
            {
                res.Success = false;
                res.Message = ex.Message;
                res.Code = "999";
            }

            return res;
        }

        #endregion
    }

    public class Gate_TruckSlipDetailRepository : Gate_ITruckSlipDetailRepository
    {
        private readonly DapperContext _ctx;

        public Gate_TruckSlipDetailRepository(DapperContext ctx)
            => _ctx = ctx;

        #region GetAllAsync

        public async Task<IEnumerable<Gate_TruckSlipDetail>> GetAllAsync()
        {
            return await _ctx.Connection.QueryAsync<Gate_TruckSlipDetail>(
                "[Gate].[TruckSlipDetail_GetAll]",
                commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction);
        }

        #endregion

        #region GetByIdAsync

        public async Task<Gate_TruckSlipDetail?> GetByIdAsync(int slipNo, int serialNo)
        {
            return await _ctx.Connection.QueryFirstOrDefaultAsync<Gate_TruckSlipDetail>(
                "[Gate].[TruckSlipDetail_Get]",
                new
                {
                    SlipNo = slipNo,
                    SerialNo = serialNo
                },
                commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction);
        }

        #endregion

        #region AddAsync

        public async Task<CommonResponse> AddAsync(Gate_TruckSlipDetail entity)
        {
            var res = new CommonResponse();

            try
            {
                var resData =
                    await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                        "[Gate].[TruckSlipDetail_Insert]",
                        new
                        {
                            SlipNo = entity.SlipNumber,
                            SerialNo = entity.SerialNumber,
                            Supplier = entity.Supplier,
                            Grade = entity.Grade,
                            Qty = entity.Qty,
                            GPNo = entity.GPNo,
                            GPDate = entity.GPDate,
                            Remark = entity.Remark,
                            Dataperiod = entity.DataPeriod
                        },
                        commandType: CommandType.StoredProcedure,
                        transaction: _ctx.Transaction);

                if (resData != null)
                {
                    res.Success = resData.Success;
                    res.Message = resData.Message;
                    res.Code = resData.Code;
                }
            }
            catch (Exception ex)
            {
                res.Success = false;
                res.Message = ex.Message;
                res.Code = "999";
            }

            return res;
        }

        #endregion

        #region UpdateAsync

        public async Task<CommonResponse> UpdateAsync(Gate_TruckSlipDetail entity)
        {
            var res = new CommonResponse();

            try
            {
                var resData =
                    await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                        "[Gate].[TruckSlipDetail_Update]",
                        new
                        {
                            SlipNo = entity.SlipNumber,
                            SerialNo = entity.SerialNumber,
                            Supplier = entity.Supplier,
                            Grade = entity.Grade,
                            Qty = entity.Qty,
                            GPNo = entity.GPNo,
                            GPDate = entity.GPDate,
                            Remark = entity.Remark,
                            Dataperiod = entity.DataPeriod
                        },
                        commandType: CommandType.StoredProcedure,
                        transaction: _ctx.Transaction);

                if (resData != null)
                {
                    res.Success = resData.Success;
                    res.Message = resData.Message;
                    res.Code = resData.Code;
                }
            }
            catch (Exception ex)
            {
                res.Success = false;
                res.Message = ex.Message;
                res.Code = "999";
            }

            return res;
        }

        #endregion

        #region DeleteAsync

        public async Task<CommonResponse> DeleteAsync(int slipNo, int serialNo)
        {
            var res = new CommonResponse();

            try
            {
                var resData =
                    await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                        "[Gate].[TruckSlipDetail_Delete]",
                        new
                        {
                            SlipNo = slipNo,
                            SerialNo = serialNo
                        },
                        commandType: CommandType.StoredProcedure,
                        transaction: _ctx.Transaction);

                if (resData != null)
                {
                    res.Success = resData.Success;
                    res.Message = resData.Message;
                    res.Code = resData.Code;
                }
            }
            catch (Exception ex)
            {
                res.Success = false;
                res.Message = ex.Message;
                res.Code = "999";
            }

            return res;
        }

        #endregion
    }
}