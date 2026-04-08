using GradeX.Application.Helpers.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Helpers.Interface
{
    public interface IDeviceTokenService
    {
        // Register a device token for a user
        Task<ReturnModelDTO> RegisterDeviceTokenAsync(RegisterDeviceTokenRequest request);

        // Gets all active device tokens for a user
        Task<List<string>> GetActiveDeviceTokensAsync(string userId);

        // Deactivates a device token for a user
        Task<ReturnModelDTO> DeactivateDeviceTokenAsync(string FcmToken, Platform DeviceType);

        // Deactivates all device tokens for a user
        Task<ReturnModelDTO> DeactivateAllDeviceTokensAsync(string userId);

        // Deletes a device token for a user
        Task<ReturnModelDTO> DeleteDeviceTokenAsync(string userId, string token);

        // Deletes multiple device tokens for a user
        Task<ReturnModelDTO> ClearDeviceTokensAsync(string userId, List<string> tokens);
    }
}
