using DigisureERP.Application.DTOs.Gate.Master;
using DigisureERP.Application.Interfaces.Gate.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Gate.Master;

namespace DigisureERP.Application.Services.Gate.Master
{
    public class Gate_SupplierService
    {
        private readonly Gate_ISupplierRepository _repo;

        public Gate_SupplierService(Gate_ISupplierRepository repo)
        {
            _repo = repo;
        }

        #region GetAllAsync
        public async Task<IEnumerable<Gate_SupplierDto>> GetAllAsync()
            => (await _repo.GetAllAsync()).Select(MapToDto);
        #endregion

        #region GetByIdAsync
        public async Task<Gate_SupplierDto?> GetByIdAsync(string id)
        {
            var row = await _repo.GetByIdAsync(id);
            return row is null ? null : MapToDto(row);
        }
        #endregion

        #region CreateAsync
        public async Task<CommonResponse> CreateAsync(Gate_CreateSupplierDto dto)
        {
            var res = new CommonResponse();

            try
            {
                var entity = new Gate_Supplier
                {
                    SupplierCode = dto.SupplierCode,
                    SupplierName = dto.SupplierName,
                    Address = dto.Address,
                    City = dto.City,
                    State = dto.State,
                    Phone = dto.Phone,
                    SupplierType = dto.SupplierType,
                    Lock = dto.Lock,
                    CompanyTinNumber = dto.CompanyTinNumber,
                    SupplierPinCode = dto.SupplierPinCode,
                    GSTIN = dto.GSTIN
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
            Gate_UpdateSupplierDto dto)
        {
            var res = new CommonResponse();

            try
            {
                var entity = await _repo.GetByIdAsync(id)
                    ?? throw new InvalidOperationException("Supplier not found.");

                entity.SupplierCode = dto.SupplierCode;
                entity.SupplierName = dto.SupplierName;
                entity.Address = dto.Address;
                entity.City = dto.City;
                entity.State = dto.State;
                entity.Phone = dto.Phone;
                entity.SupplierType = dto.SupplierType;
                entity.Lock = dto.Lock;
                entity.CompanyTinNumber = dto.CompanyTinNumber;
                entity.SupplierPinCode = dto.SupplierPinCode;
                entity.GSTIN = dto.GSTIN;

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
        private static Gate_SupplierDto MapToDto(Gate_Supplier e) => new()
        {
            SupplierCode = e.SupplierCode,
            SupplierName = e.SupplierName,
            Address = e.Address,
            City = e.City,
            State = e.State,
            Phone = e.Phone,
            SupplierType = e.SupplierType,
            Lock = e.Lock,
            CompanyTinNumber = e.CompanyTinNumber,
            SupplierPinCode = e.SupplierPinCode,
            GSTIN = e.GSTIN
        };
        #endregion
    }
}