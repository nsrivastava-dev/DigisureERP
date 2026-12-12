using DigisureERP.Application.DTOs.Gate.Activities;
using DigisureERP.Application.Interfaces.Gate.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Gate.Activities;

namespace DigisureERP.Application.Services.Gate.Activities
{
    public class Gate_TruckSlipService
    {
        private readonly Gate_ITruckSlipRepository _repo;

        public Gate_TruckSlipService(Gate_ITruckSlipRepository repo)
        {
            _repo = repo;
        }

        #region GetAllAsync

        public async Task<IEnumerable<Gate_TruckSlipDto>> GetAllAsync()
        {
            var data = await _repo.GetAllAsync();

            return data.Select(MapToDto);
        }

        #endregion

        #region GetByIdAsync

        public async Task<Gate_TruckSlipDto?> GetByIdAsync(int id)
        {
            var row = await _repo.GetByIdAsync(id);

            return row is null ? null : MapToDto(row);
        }

        #endregion

        #region CreateAsync

        public async Task<CommonResponse> CreateAsync(
            Gate_CreateTruckSlipDto dto)
        {
            var res = new CommonResponse();

            try
            {
                var entity = new Gate_TruckSlip
                {
                    SlipNumber = dto.SlipNumber,
                    SlipDate = dto.SlipDate,
                    Vehicle = dto.Vehicle,
                    Driver = dto.Driver,
                    SaleCode = dto.SaleCode,
                    ReturnDate = dto.ReturnDate,
                    UserCode = dto.UserCode,
                    DriverLicenseNo = dto.DriverLicenseNo,
                    GrossWeight = dto.GrossWeight,
                    TareWeight = dto.TareWeight,
                    GrossDate = dto.GrossDate,
                    TareDate = dto.TareDate,
                    DataPeriod = dto.DataPeriod
                };

                var result = await _repo.AddAsync(entity);

                if (result != null)
                {
                    res.Code = result.Code;
                    res.Success = result.Success;
                    res.Message = result.Message;
                }
            }
            catch (Exception ex)
            {
                res.Code = "999";
                res.Success = false;
                res.Message = ex.Message;
            }

            return res;
        }

        #endregion

        #region UpdateAsync

        public async Task<CommonResponse> UpdateAsync(
            int id,
            Gate_UpdateTruckSlipDto dto)
        {
            var res = new CommonResponse();

            try
            {
                var entity = await _repo.GetByIdAsync(id);

                if (entity == null)
                    throw new InvalidOperationException("Truck Slip not found.");

                entity.SlipNumber = dto.SlipNumber;
                entity.SlipDate = dto.SlipDate;
                entity.Vehicle = dto.Vehicle;
                entity.Driver = dto.Driver;

                if (dto.SaleCode.HasValue)
                    entity.SaleCode = dto.SaleCode.Value;

                entity.ReturnDate = dto.ReturnDate;
                entity.UserCode = dto.UserCode;
                entity.DriverLicenseNo = dto.DriverLicenseNo;
                entity.GrossWeight = dto.GrossWeight;
                entity.TareWeight = dto.TareWeight;
                entity.GrossDate = dto.GrossDate;
                entity.TareDate = dto.TareDate;
                entity.DataPeriod = dto.DataPeriod;

                var result = await _repo.UpdateAsync(entity);

                if (result != null)
                {
                    res.Code = result.Code;
                    res.Success = result.Success;
                    res.Message = result.Message;
                }
            }
            catch (Exception ex)
            {
                res.Code = "999";
                res.Success = false;
                res.Message = ex.Message;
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
                var result = await _repo.DeleteAsync(id);

                if (result != null)
                {
                    res.Code = result.Code;
                    res.Success = result.Success;
                    res.Message = result.Message;
                }
            }
            catch (Exception ex)
            {
                res.Code = "999";
                res.Success = false;
                res.Message = ex.Message;
            }

            return res;
        }

        #endregion

        #region MapToDto

        private static Gate_TruckSlipDto MapToDto(Gate_TruckSlip e)
        {
            return new Gate_TruckSlipDto
            {
                SlipNumber = e.SlipNumber,
                SlipDate = e.SlipDate,
                Vehicle = e.Vehicle,
                Driver = e.Driver,
                SaleCode = e.SaleCode,
                ReturnDate = e.ReturnDate,
                UserCode = e.UserCode,
                DriverLicenseNo = e.DriverLicenseNo,
                GrossWeight = e.GrossWeight,
                TareWeight = e.TareWeight,
                GrossDate = e.GrossDate,
                TareDate = e.TareDate,
                DataPeriod = e.DataPeriod
            };
        }

        #endregion

        public class Gate_TruckSlipDetailService
        {
            private readonly Gate_ITruckSlipDetailRepository _repo;

            public Gate_TruckSlipDetailService(
                Gate_ITruckSlipDetailRepository repo)
            {
                _repo = repo;
            }

            #region GetAllAsync

            public async Task<IEnumerable<Gate_TruckSlipDetailDto>> GetAllAsync()
            {
                var data = await _repo.GetAllAsync();

                return data.Select(MapToDto);
            }

            #endregion

            #region GetByIdAsync

            public async Task<Gate_TruckSlipDetailDto?> GetByIdAsync(
                int slipNo,
                int serialNo)
            {
                var row = await _repo.GetByIdAsync(
                    slipNo,
                    serialNo);

                return row is null
                    ? null
                    : MapToDto(row);
            }

            #endregion

            #region CreateAsync

            public async Task<CommonResponse> CreateAsync(
                Gate_CreateTruckSlipDetailDto dto)
            {
                var res = new CommonResponse();

                try
                {
                    var entity = new Gate_TruckSlipDetail
                    {
                        SlipNumber = dto.SlipNumber,
                        SerialNumber = dto.SerialNumber,
                        Supplier = dto.Supplier,
                        Grade = dto.Grade,
                        Qty = dto.Qty,
                        GPNo = dto.GPNo,
                        GPDate = dto.GPDate,
                        Remark = dto.Remark,
                        DataPeriod = dto.DataPeriod
                    };

                    var result = await _repo.AddAsync(entity);

                    if (result != null)
                    {
                        res.Code = result.Code;
                        res.Success = result.Success;
                        res.Message = result.Message;
                    }
                }
                catch (Exception ex)
                {
                    res.Code = "999";
                    res.Success = false;
                    res.Message = ex.Message;
                }

                return res;
            }

            #endregion

            #region UpdateAsync

            public async Task<CommonResponse> UpdateAsync(
                int slipNo,
                int serialNo,
                Gate_UpdateTruckSlipDetailDto dto)
            {
                var res = new CommonResponse();

                try
                {
                    var entity = await _repo.GetByIdAsync(
                        slipNo,
                        serialNo);

                    if (entity == null)
                        throw new InvalidOperationException(
                            "Truck Slip Detail not found.");

                    entity.Supplier = dto.Supplier;
                    entity.Grade = dto.Grade;
                    entity.Qty = dto.Qty;
                    entity.GPNo = dto.GPNo;
                    entity.GPDate = dto.GPDate;
                    entity.Remark = dto.Remark;
                    entity.DataPeriod = dto.DataPeriod;

                    var result = await _repo.UpdateAsync(entity);

                    if (result != null)
                    {
                        res.Code = result.Code;
                        res.Success = result.Success;
                        res.Message = result.Message;
                    }
                }
                catch (Exception ex)
                {
                    res.Code = "999";
                    res.Success = false;
                    res.Message = ex.Message;
                }

                return res;
            }

            #endregion

            #region DeleteAsync

            public async Task<CommonResponse> DeleteAsync(
                int slipNo,
                int serialNo)
            {
                var res = new CommonResponse();

                try
                {
                    var result = await _repo.DeleteAsync(
                        slipNo,
                        serialNo);

                    if (result != null)
                    {
                        res.Code = result.Code;
                        res.Success = result.Success;
                        res.Message = result.Message;
                    }
                }
                catch (Exception ex)
                {
                    res.Code = "999";
                    res.Success = false;
                    res.Message = ex.Message;
                }

                return res;
            }

            #endregion

            #region MapToDto

            private static Gate_TruckSlipDetailDto MapToDto(
                Gate_TruckSlipDetail e)
            {
                return new Gate_TruckSlipDetailDto
                {
                    SlipNumber = e.SlipNumber,
                    SerialNumber = e.SerialNumber,
                    Supplier = e.Supplier,
                    Grade = e.Grade,
                    Qty = e.Qty,
                    GPNo = e.GPNo,
                    GPDate = e.GPDate,
                    Remark = e.Remark,
                    DataPeriod = e.DataPeriod
                };
            }

            #endregion
        }

    }
}