using DigisureERP.Application.DTOs.Gate.Master;
using DigisureERP.Application.Interfaces.Gate.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Gate.Master;

namespace DigisureERP.Application.Services.Gate.Master
{
    public class Gate_TransactionTypeService
    {
        private readonly Gate_ITransactionTypeRepository _repo;

        public Gate_TransactionTypeService(Gate_ITransactionTypeRepository repo)
        {
            _repo = repo;
        }

        #region GetAllAsync
        public async Task<IEnumerable<Gate_TransactionTypeDto>> GetAllAsync()
            => (await _repo.GetAllAsync()).Select(MapToDto);
        #endregion

        #region GetByIdAsync
        public async Task<Gate_TransactionTypeDto?> GetByIdAsync(string id)
        {
            var row = await _repo.GetByIdAsync(id);
            return row is null ? null : MapToDto(row);
        }
        #endregion

        #region CreateAsync
        public async Task<CommonResponse> CreateAsync(Gate_CreateTransactionTypeDto dto)
        {
            var res = new CommonResponse();

            try
            {
                var entity = new Gate_TransactionType
                {
                    TranTypeCode = dto.TranTypeCode,
                    TranTypeName = dto.TranTypeName,
                    InNumber = dto.InNumber,
                    OutNumber = dto.OutNumber,
                    TranType = dto.TranType,
                    CheckInNumber = dto.CheckInNumber,
                    CheckOutNumber = dto.CheckOutNumber,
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
            string id,
            Gate_UpdateTransactionTypeDto dto)
        {
            var res = new CommonResponse();

            try
            {
                var entity = await _repo.GetByIdAsync(id)
                    ?? throw new InvalidOperationException("Transaction Type not found.");

                entity.TranTypeCode = dto.TranTypeCode;
                entity.TranTypeName = dto.TranTypeName;
                entity.InNumber = dto.InNumber;
                entity.OutNumber = dto.OutNumber;
                entity.TranType = dto.TranType;
                entity.CheckInNumber = dto.CheckInNumber;
                entity.CheckOutNumber = dto.CheckOutNumber;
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
        public async Task<CommonResponse> DeleteAsync(string id)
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
        private static Gate_TransactionTypeDto MapToDto(Gate_TransactionType e) => new()
        {
            TranTypeCode = e.TranTypeCode,
            TranTypeName = e.TranTypeName,
            InNumber = e.InNumber ?? 0,
            OutNumber = e.OutNumber ?? 0,
            TranType = e.TranType ?? 0,
            CheckInNumber = e.CheckInNumber,
            CheckOutNumber = e.CheckOutNumber,
            DataPeriod = e.DataPeriod
        };
        #endregion
    }
}