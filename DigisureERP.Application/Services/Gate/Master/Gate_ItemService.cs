using DigisureERP.Application.DTOs.Gate.Master;
using DigisureERP.Application.Interfaces.Gate.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Gate.Master;

namespace DigisureERP.Application.Services.Gate.Master
{
    public class Gate_ItemService
    {
        private readonly Gate_IItemRepository _repo;

        public Gate_ItemService(Gate_IItemRepository repo)
        {
            _repo = repo;
        }

        #region GetAllAsync
        public async Task<IEnumerable<Gate_ItemDto>> GetAllAsync()
            => (await _repo.GetAllAsync()).Select(MapToDto);
        #endregion

        #region GetByIdAsync
        public async Task<Gate_ItemDto?> GetByIdAsync(string id)
        {
            var row = await _repo.GetByIdAsync(id);
            return row is null ? null : MapToDto(row);
        }
        #endregion

        #region CreateAsync
        public async Task<CommonResponse> CreateAsync(Gate_CreateItemDto dto)
        {
            var res = new CommonResponse();

            try
            {
                var entity = new Gate_Item
                {
                    ItemCode = dto.ItemCode,
                    ItemName = dto.ItemName,
                    UOM = dto.UOM,
                    Stock = dto.Stock,
                    StockValue = dto.StockValue,
                    OpeningBalance = dto.OpeningBalance,
                    OpeningValue = dto.OpeningValue,
                    AverageRate = dto.AverageRate,
                    Class = dto.Class,
                    ItemType = dto.ItemType,
                    Lock = dto.Lock,
                    Weightment = dto.Weightment,
                    Narration = dto.Narration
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
            Gate_UpdateItemDto dto)
        {
            var res = new CommonResponse();

            try
            {
                var entity = await _repo.GetByIdAsync(id)
                    ?? throw new InvalidOperationException("Item not found.");
                entity.ItemCode = dto.ItemCode;
                entity.ItemName = dto.ItemName;
                entity.UOM = dto.UOM;
                entity.Stock = dto.Stock;
                entity.StockValue = dto.StockValue;
                entity.OpeningBalance = dto.OpeningBalance;
                entity.OpeningValue = dto.OpeningValue;
                entity.AverageRate = dto.AverageRate;
                entity.Class = dto.Class;
                entity.ItemType = dto.ItemType;
                entity.Lock = dto.Lock;
                entity.Weightment = dto.Weightment;
                entity.Narration = dto.Narration;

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
        private static Gate_ItemDto MapToDto(Gate_Item e) => new()
        {
            ItemCode = e.ItemCode,
            ItemName = e.ItemName,
            UOM = e.UOM,
            Stock = e.Stock,
            StockValue = e.StockValue,
            OpeningBalance = e.OpeningBalance,
            OpeningValue = e.OpeningValue,
            AverageRate = e.AverageRate,
            Class = e.Class,
            ItemType = e.ItemType,
            Lock = e.Lock,
            Weightment = e.Weightment,
            Narration = e.Narration
        };
        #endregion
    }
}