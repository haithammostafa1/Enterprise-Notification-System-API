using BuisnessLayer;
using DataLayer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Notification_System.Dtos;

namespace Notification_System.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationsController : ControllerBase
    {
        private readonly INotificationManager _notificationManager;
        private readonly INotificationRepository _repository;

        public NotificationsController(INotificationManager notificationManager, INotificationRepository repository)
        {
            _notificationManager = notificationManager;
            _repository = repository;
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendEmail([FromBody] SendEmailRequestDto request)
        {
            bool isSent = await _notificationManager.ProcessNotificationAsync(request.ToEmail, request.Subject, request.Body);

            if (isSent)
                return Ok(new { message = "تم إرسال الإيميل وحفظه في السجل بنجاح!" });
            else
                return StatusCode(500, new { message = "فشل إرسال الإيميل (تم تسجيل الخطأ في قاعدة البيانات)." });
        }

        [HttpGet("logs")]
        public async Task<IActionResult> GetLogs()
        {
            var logs = await _repository.GetAllLogsAsync();
            return Ok(logs);
        }
    }
}
