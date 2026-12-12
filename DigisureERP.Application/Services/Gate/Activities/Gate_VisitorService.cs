using DigisureERP.Application.DTOs.Gate.Activities;
using DigisureERP.Application.Interfaces.Gate.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Gate.Activities;

namespace DigisureERP.Application.Services.Gate.Activities
{
    public class Gate_VisitorService
    {
        private readonly Gate_IVisitorRepository _repo;


    public Gate_VisitorService(Gate_IVisitorRepository repo)
        {
            _repo = repo;
        }

        #region GetAllAsync

        public async Task<IEnumerable<Gate_VisitorDto>> GetAllAsync()
        {
            var data = await _repo.GetAllAsync();

            return data.Select(MapToDto);
        }

        #endregion

        #region GetByIdAsync

        public async Task<Gate_VisitorDto?> GetByIdAsync(decimal id)
        {
            var row = await _repo.GetByIdAsync(id);

            return row is null ? null : MapToDto(row);
        }

        #endregion

        #region CreateAsync

        public async Task<CommonResponse> CreateAsync(
            Gate_CreateVisitorDto dto)
        {
            var res = new CommonResponse();

            try
            {
                var entity = new Gate_Visitor
                {
                    VisitorNumber = dto.VisitorNumber,
                    VisitDate = dto.VisitDate,
                    VisitorName = dto.VisitorName,
                    VisitedEmployee = dto.VisitedEmployee,
                    Purpose = dto.Purpose,
                    Vehicle = dto.Vehicle,
                    ReturnDate = dto.ReturnDate,
                    UserCode = dto.UserCode,
                    Belongings = dto.Belongings,
                 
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
            decimal id,
            Gate_UpdateVisitorDto dto)
        {
            var res = new CommonResponse();

            try
            {
                var entity = await _repo.GetByIdAsync(id);

                if (entity == null)
                    throw new InvalidOperationException("Visitor not found.");

                entity.VisitorNumber = dto.VisitorNumber;
                entity.VisitDate = dto.VisitDate;
                entity.VisitorName = dto.VisitorName;
                entity.VisitedEmployee = dto.VisitedEmployee;

                if (dto.Purpose.HasValue)
                    entity.Purpose = dto.Purpose.Value;

                entity.Vehicle = dto.Vehicle;
                entity.ReturnDate = dto.ReturnDate;
                entity.UserCode = dto.UserCode;
                entity.Belongings = dto.Belongings;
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

        public async Task<CommonResponse> DeleteAsync(decimal id)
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

        private static Gate_VisitorDto MapToDto(Gate_Visitor e)
        {
            return new Gate_VisitorDto
            {
                VisitorNumber = e.VisitorNumber,
                VisitDate = e.VisitDate,
                VisitorName = e.VisitorName,
                VisitedEmployee = e.VisitedEmployee,
                Purpose = e.Purpose,
                Vehicle = e.Vehicle,
                ReturnDate = e.ReturnDate,            
                UserCode = e.UserCode,
                Belongings = e.Belongings,
               
            };
        }

        #endregion
    }


}
