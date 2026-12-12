using DigisureERP.Application.DTOs.Gate.Master;
using DigisureERP.Application.Interfaces.Gate.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Gate.Master;

namespace DigisureERP.Application.Services.Gate.Master
{
    public class Gate_UserService
    {
        private readonly Gate_IUsersRepository _repo;

        public Gate_UserService(Gate_IUsersRepository repo)
        {
            _repo = repo;
        }

        #region GetAllAsync
        public async Task<IEnumerable<Gate_UserDto>> GetAllAsync()
            => (await _repo.GetAllAsync()).Select(MapToDto);
        #endregion

        #region GetByIdAsync
        public async Task<Gate_UserDto?> GetByIdAsync(string id)
        {
            var row = await _repo.GetByIdAsync(id);
            return row is null ? null : MapToDto(row);
        }
        #endregion

        #region CreateAsync
        public async Task<CommonResponse> CreateAsync(Gate_CreateUserDto dto)
        {
            var res = new CommonResponse();

            try
            {
                var entity = new Gate_Users
                {
                    UserCode = dto.UserCode,
                    UserName = dto.UserName,
                    UserPassword = dto.UserPassword,
                    UserLevel = dto.UserLevel,
                    UserGroup = dto.UserGroup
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
            Gate_UpdateUserDto dto)
        {
            var res = new CommonResponse();

            try
            {
                var entity = await _repo.GetByIdAsync(id)
                    ?? throw new InvalidOperationException("User not found.");

                entity.UserCode = dto.UserCode;
                entity.UserName = dto.UserName;
                entity.UserPassword = dto.UserPassword;
                entity.UserLevel = dto.UserLevel;
                entity.UserGroup = dto.UserGroup;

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
        private static Gate_UserDto MapToDto(Gate_Users e) => new()
        {
            UserCode = e.UserCode,
            UserName = e.UserName,
            UserPassword = e.UserPassword,
            UserLevel = e.UserLevel,
            UserGroup = e.UserGroup
        };
        #endregion
    }
}