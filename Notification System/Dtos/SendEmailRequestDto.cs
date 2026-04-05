using System.ComponentModel.DataAnnotations;

namespace Notification_System.Dtos
{
    public class SendEmailRequestDto
    {
        [Required(ErrorMessage = "الإيميل مطلوب"), EmailAddress(ErrorMessage = "صيغة غير صحيحة")]
        public string ToEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "العنوان مطلوب")]
        public string Subject { get; set; } = string.Empty;

        [Required(ErrorMessage = "المحتوى مطلوب")]
        public string Body { get; set; } = string.Empty;
    }
}
