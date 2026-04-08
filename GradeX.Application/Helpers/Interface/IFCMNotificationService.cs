using GradeX.Application.Helpers.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Helpers.Interface
{
    public interface IFCMNotificationService
    {
        // Create Notification Record
        //  Task<ReturnModelDTO> CreateNotificationRecordAsync(string userId, SendNotificationDTO dto);

        // Send FCM Multicast Notification
        Task<ReturnModelDTO> SendNotificationAsync(string userId, SendNotificationDTO dto);
        Task<ReturnModelDTO> SendNotificationAsync(IEnumerable<string> userIds, SendNotificationDTO dto);


        // Send FCM Topic Notification
        Task<ReturnModelDTO> SendToTopicAsync(SendNotificationDTO dto);

        // Subscribe to Topic
        Task<ReturnModelDTO> SubscribeToTopicAsync(string userId, string topic);

        // Unsubscribe from Topic
        Task<ReturnModelDTO> UnsubscribeFromTopicAsync(string userId, string topic);
    }
}
