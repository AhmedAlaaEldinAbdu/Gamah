using GradeX.Application.Helpers.Dto;
using GradeX.Application.Helpers.Interface;
using GradeX.Domain.Entities.Notifications;

namespace GradeX.Application.Helpers.Notifications
{
    public class DeviceTokenService(
      IUnitOfWork unitOfWork,
      ICurrentUser currentUserService,
      IStringLocalizer<DeviceTokenService> localizer) : IDeviceTokenService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly ICurrentUser _currentUserService = currentUserService;
        private readonly IStringLocalizer<DeviceTokenService> _localizer = localizer;

        public async Task<ReturnModelDTO> RegisterDeviceTokenAsync(RegisterDeviceTokenRequest request)
        {
            // Get current user info from claims
            var userId = _currentUserService.Id.ToString();

            // Get the existing device token
            var existingToken = await _unitOfWork.Repository<DeviceToken>().GetAllAsNoTracking 
                (
                t => t.UserId == userId
                        && t.Token == request.FcmToken
                        && t.Platform == request.DeviceType).FirstOrDefaultAsync();
            if (existingToken is not null)
            {
                // Update the existing token
                existingToken.IsActive = true;
                existingToken.LastActiveAt = DateTime.UtcNow;
              await  _unitOfWork.Repository<DeviceToken>().UpdateAsync(existingToken);
            }
            else
            {
                // Create a new device token
                var newToken = new DeviceToken
                {
                    UserId = userId,
                    Token = request.FcmToken,
                    Platform = request.DeviceType,
                    IsActive = true,
                    LastActiveAt = DateTime.UtcNow
                };
                await _unitOfWork.Repository<DeviceToken>().AddAsync(newToken);
            }
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();
            // Return success response
            return new ReturnModelDTO
            {
                Status = true
            };
        }

        public async Task<List<string>> GetActiveDeviceTokensAsync(string userId)
        {
            // Get all active device tokens for the user
            var tokens = await _unitOfWork.Repository<DeviceToken>()
                .GetAllAsNoTracking(t => t.UserId == userId && t.IsActive).Select(x=>x.Token).ToListAsync();
            return tokens;
        }

        public async Task<ReturnModelDTO> DeactivateDeviceTokenAsync(string FcmToken, Platform DeviceType)
        {
            // Get current user info from claims
            var userId = _currentUserService.Id.ToString();
            // Get now
            var now = DateTime.UtcNow;
            // Deactivate the device token
            await _unitOfWork.Repository<DeviceToken>()
                .UpdateAsync(t => t.UserId == userId && t.Token == FcmToken && t.Platform == DeviceType,
                t => t.SetProperty(t => t.IsActive, false)
                .SetProperty(t => t.LastActiveAt, now)
                .SetProperty(t => t.LastModified, now)
                .SetProperty(t => t.LastModifiedById,Guid.Parse(userId))
                );
            // Return success response
            return new ReturnModelDTO
            {
                Status = true
            };
        }

        public async Task<ReturnModelDTO> DeactivateAllDeviceTokensAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return new ReturnModelDTO { Status = false };

            var now = DateTime.UtcNow;

            await _unitOfWork.Repository<DeviceToken>()
                    .UpdateRangeAsync(t => t.UserId == userId,
                    t => t.SetProperty(t => t.IsActive, false)
                    .SetProperty(t => t.LastActiveAt, now)
                    .SetProperty(t => t.LastModified, now)
                    .SetProperty(t => t.LastModifiedById,Guid.Parse(userId))
                    );

            return new ReturnModelDTO
            {
                Status = true
            };
        }
        public async Task<ReturnModelDTO> DeleteDeviceTokenAsync(string userId, string token)
        {
            // Delete the device token
            // Delete the device token
            await _unitOfWork.Repository<DeviceToken>()
                .DeleteAsync(t => t.UserId == userId && t.Token == token);
            // Return success response
            // Return success response
            return new ReturnModelDTO
            {
                Status = true
            };
        }

        public async Task<ReturnModelDTO> ClearDeviceTokensAsync(string userId, List<string> tokens)
        {
            // Delete the device tokens
            await _unitOfWork.Repository<DeviceToken>().DeleteRangeAsync(
               t => t.UserId == userId
               && tokens.Contains(t.Token!));
            // Return success response
            return new ReturnModelDTO
            {
                Status = true
            };
        }
    }
}


