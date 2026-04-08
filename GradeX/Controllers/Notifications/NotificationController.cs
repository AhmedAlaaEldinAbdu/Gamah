using GradeX.Application.Features.Notifications.AddNotification;
using GradeX.Application.Features.Notifications.ClearAllNotification;
using GradeX.Application.Features.Notifications.DeleteNotification;
using GradeX.Application.Features.Notifications.GetMyNotifications;
using GradeX.Application.Features.Notifications.GetUnreadCount;
using GradeX.Application.Features.Notifications.MarkAllAsRead;
using GradeX.Application.Features.Notifications.MarkAsRead;
using GradeX.Application.Features.Notifications.RegisterDeviceToken;
using GradeX.Application.Features.School.AcademicCalendar.Command.Create;
using GradeX.Application.Features.School.AcademicCalendar.Command.Update;
using GradeX.Application.Features.School.AcademicCalendar.Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GradeX.Controllers.Notifications
{
   
    public class NotificationController : BaseController
    {
        [HttpPost("AddNotification")]
        public async Task<IActionResult> AddNotification([FromBody] AddNotificationQuery dto)
        {
            var result = await _mediator.Send(dto);
            return Ok(result);
        }

        [HttpPost("RegisterDeviceToken")]
        public async Task<IActionResult> RegisterDeviceToken([FromBody] RegisterDeviceTokenQuery dto)
        {
            var result = await _mediator.Send(dto);
            return Ok(result);
        }
        [HttpDelete("ClearAllNotification")]
        public async Task<IActionResult> ClearAllNotification()
        {
            var result = await _mediator.Send(new ClearAllNotificationQuery());
            return Ok(result);
        }
        [HttpDelete("DeleteNotification")]
        public async Task<IActionResult> DeleteNotification([FromBody] DeleteNotificationQuery dto)
        {
            var result = await _mediator.Send(dto);
            return Ok(result);
        }
        [HttpGet("GetMyNotifications")]
        public async Task<IActionResult> GetMyNotifications([FromQuery] GetMyNotificationsQuery dto)
        {
            var result = await _mediator.Send(dto);
            return Ok(result);
        }
        [HttpGet("GetUnreadCount")]
        public async Task<IActionResult> GetUnreadCount()
        {
            var result = await _mediator.Send(new GetUnreadCountQuery ());
            return Ok(result);
        }
        [HttpPut("MarkAllAsRead")]
        public async Task<IActionResult> MarkAllAsRead()
        {
            var result = await _mediator.Send(new MarkAllAsReadQuery());
            return Ok(result);
        }
        [HttpPut("MarkAsRead")]
        public async Task<IActionResult> MarkAsRead([FromBody] MarkAsReadQuery dto)
        {
            var result = await _mediator.Send(dto);
            return Ok(result);
        }
    }
}
