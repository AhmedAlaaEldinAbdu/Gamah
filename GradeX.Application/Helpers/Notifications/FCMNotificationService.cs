using FirebaseAdmin.Messaging;
using GradeX.Application.Helpers.Dto;
using GradeX.Application.Helpers.Interface;
using System.Globalization;
using FCMNotification = FirebaseAdmin.Messaging.Notification;
using Notification = GradeX.Domain.Entities.Notifications.Notification;
namespace GradeX.Application.Helpers.Notifications
{
    public class FCMNotificationService(
           IUnitOfWork unitOfWork,
           IStringLocalizer<FCMNotificationService> localizer, IDeviceTokenService deviceTokenService) : IFCMNotificationService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IStringLocalizer<FCMNotificationService> _localizer = localizer;
        private readonly IDeviceTokenService _deviceTokenService   = deviceTokenService;

        private async Task<ReturnModelDTO> CreateNotificationAsync(string userId, SendNotificationDTO dto)
        {
            // Get the existing notificationId record
            var existingNotificationId = await _unitOfWork.Repository<Notification>()
                        .GetSelrctorAsync<Guid>(
                            n => n.UserId == userId && n.CorrelationId == dto.CorrelationId,
                            n => n.Id);
            // If exists, return already exist message
            if (existingNotificationId != Guid.Empty)
                return new ReturnModelDTO { Status = true, Record = existingNotificationId };

            // Create a new notification record
            var notification = new Notification
            {
                UserId = userId,
                Title = dto.Title,
                Body = dto.Body,
                Target1 = dto.Target1,
                Target2 = dto.Target2,
                Source = dto.Source,
                CorrelationId = dto.CorrelationId,
                IsRead = false
            };
            // Save the notification record to the database
            await _unitOfWork.Repository<Notification>().AddAsync(notification);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();
            // Return success message
            return new ReturnModelDTO
            {
                Status = true,
                Message = _localizer["Notification.Created"],
                Record = notification.Id
            };
        }
        private async Task<ReturnModelDTO> CreateNotificationForUsersAsync(
            IEnumerable<string> userIds,
            SendNotificationDTO dto)
        {
            var existingUserIds = await _unitOfWork
                .Repository<Notification>()
                .GetListOfValuesAsync(
                    n => userIds.Contains(n.UserId) &&
                         n.CorrelationId == dto.CorrelationId,
                    n => n.UserId,
                    isDistinct: true);

            var newUserIds = userIds.Except(existingUserIds).ToList();
            var newNotifications = newUserIds.Select(userId => new Notification
            {
                UserId = userId,
                Title = dto.Title,
                Body = dto.Body,
                Target1 = dto.Target1,
                Target2 = dto.Target2,
                Source = dto.Source,
                CorrelationId = dto.CorrelationId,
                IsRead = false
            }).ToList();
            if (newNotifications.Count != 0)
            {
                await _unitOfWork.Repository<Notification>().AddRangeAsync(newNotifications);
                await _unitOfWork.CommitAsync();
            }
            var notificationPairs = await _unitOfWork
                .Repository<Notification>()
                .GetListOfValuesAsync(
                    n => userIds.Contains(n.UserId) &&
                         n.CorrelationId == dto.CorrelationId,
                    n => new { n.UserId, n.Id });
            var result = notificationPairs
                .Where(x => x.UserId != null)
                .ToDictionary(x => x.UserId!, x => x.Id);

            return new ReturnModelDTO
            {
                Status = true,
                Message = result.Count != 0
                    ? _localizer["Notification.Created"]
                    : "",
                Record = result
            };
        }
        private static MulticastMessage BuildMulticastMessage(
            List<string> tokens,
            SendNotificationDTO dto,
            string notificationId)
        {
            // Custom data payload
            var data = new Dictionary<string, string>
            {
                { "Target1", dto.Target1 ?? string.Empty },
                { "NotificationId", notificationId },
                { "Source", ((int)dto.Source).ToString(CultureInfo.InvariantCulture) }
            };
            // Optionally add Target2 if provided
            if (!string.IsNullOrWhiteSpace(dto.Target2))
                data.Add("Target2", dto.Target2!);

            return new MulticastMessage
            {
                // Targeting all device tokens
                Tokens = tokens,

                // Notification payload
                Notification = new FCMNotification
                {
                    Title = dto.Title,
                    Body = dto.Body
                },

                Data = data,

                // Android configuration
                Android = new AndroidConfig
                {
                    Priority = dto.Priority == Priority.High
                        ? Priority.High
                        : Priority.Normal,

                    TimeToLive = TimeSpan.FromSeconds(
                        dto.TTLInSeconds > 0 ? dto.TTLInSeconds : 3600),

                    CollapseKey = dto.CorrelationId,

                    Notification = new AndroidNotification
                    {
                        Tag = dto.CorrelationId
                    }
                },

                // iOS configuration
                Apns = new ApnsConfig
                {
                    Headers = new Dictionary<string, string>
                    {
                        { "apns-priority", dto.Priority == Priority.High ? "10" : "5" },
                        { "apns-collapse-id", dto.CorrelationId! }
                    },
                    Aps = new Aps
                    {
                        MutableContent = true,
                        Alert = new ApsAlert
                        {
                            Title = dto.Title,
                            Body = dto.Body
                        }
                    }
                }
            };
        }
        private async Task HandleMulticastResponseAsync(
            BatchResponse response,
            List<string> tokens,
            string userId)
        {
            if (response.FailureCount == 0)
                return;

            var failedTokens = new List<string>();

            for (int i = 0; i < response.Responses.Count; i++)
            {
                var sendResponse = response.Responses[i];
                if (!sendResponse.IsSuccess)
                {
                    var errorCode = sendResponse.Exception?.MessagingErrorCode;
                    if (errorCode is MessagingErrorCode.InvalidArgument or MessagingErrorCode.Unregistered)
                        failedTokens.Add(tokens[i]);

                }
            }

            if (failedTokens.Count > 0)
                await _deviceTokenService.ClearDeviceTokensAsync(userId, failedTokens);

        }
        private static IEnumerable<string> ResolveUserIds(NotificationDTO dto)
            => dto.UserIds is not null && dto.UserIds.Any() ? dto.UserIds : !string.IsNullOrWhiteSpace(dto.UserId) ? [dto.UserId] : [];

        public async Task<ReturnModelDTO> SendNotificationAsync(string userId, SendNotificationDTO dto)
        {
            // Create a notification record
            var createRecordResult = await CreateNotificationAsync(userId, dto);
            if (!createRecordResult.Status)
                return createRecordResult;// Return if record creation failed

            // Get the notification ID from the created record
            var notificationId = createRecordResult.Record.ToString();
            // Check if notifications are enabled for the user 
            //var isNotificationsEnabled = await _unitOfWork.Repository<ApplicationUser>()
            //    .ExistsAsync(u => u.Id == userId && u.IsNotificationEnabled);
            //if (!isNotificationsEnabled)
            //    return new ReturnModelDTO { Status = true, Message = _localizer["Notification.UserDisabled"] };
            // Get all active device tokens for the user
            var deviceTokens = await _deviceTokenService
                .GetActiveDeviceTokensAsync(userId);
            // If no device tokens found, return true with not found message
            if (deviceTokens.Count == 0)
                return new ReturnModelDTO { Status = true, Message = _localizer["Notification.DeviceTokens.NotFound"] };
            // Create MulticastMessage
            var message = BuildMulticastMessage(deviceTokens, dto, notificationId);
            // Send the notification via Firebase
            var response = await FirebaseMessaging.DefaultInstance.SendEachForMulticastAsync(message);
            // Handle the multicast response to clean up invalid tokens
            await HandleMulticastResponseAsync(response, deviceTokens, userId);
            // Return success if at least one notification was sent
            return response.SuccessCount == 0
                ? new ReturnModelDTO { Status = false, Message = _localizer["Notification.Failed"] }
                : new ReturnModelDTO { Status = true, Message = _localizer["Notification.Sent", response.SuccessCount, response.FailureCount] };
        }

        public async Task<ReturnModelDTO> SendNotificationAsync(IEnumerable<string> userIds, SendNotificationDTO dto)
        {
            // Create a notification record
            var notificationMapResult = await CreateNotificationForUsersAsync(userIds, dto);
            if (!notificationMapResult.Status)
                return notificationMapResult; // Return if record creation failed

            int success = 0;
            int failure = 0;
            Dictionary<string, int> notificationMap = notificationMapResult.Record;

            foreach (var kvp in notificationMap)
            {
                var userId = kvp.Key;
                var notificationId = kvp.Value.ToString(CultureInfo.InvariantCulture);
                //var isNotificationsEnabled = await _unitOfWork.MappingToRepo<ApplicationUser>()
                //    .ExistsAsync(u => u.Id == userId && u.IsNotificationEnabled);
                //if (!isNotificationsEnabled)
                //    continue;

                var tokens = await _deviceTokenService.GetActiveDeviceTokensAsync(userId);
                if (tokens.Count == 0)
                    continue;
                var message = BuildMulticastMessage(tokens, dto, notificationId);
                var response = await FirebaseMessaging.DefaultInstance.SendEachForMulticastAsync(message);
                await HandleMulticastResponseAsync(response, tokens, userId);
                success += response.SuccessCount;
                failure += response.FailureCount;

            }

            return success == 0
                ? new ReturnModelDTO { Status = false, Message = _localizer["Notification.Failed"] }
                : new ReturnModelDTO { Status = true, Message = _localizer["Notification.Sent", success, failure] };
        }


        public Task<ReturnModelDTO> SendToTopicAsync(SendNotificationDTO dto) => throw new NotImplementedException();

        public Task<ReturnModelDTO> SubscribeToTopicAsync(string userId, string topic) => throw new NotImplementedException();

        public Task<ReturnModelDTO> UnsubscribeFromTopicAsync(string userId, string topic) => throw new NotImplementedException();

    }
}

