using DataLayer;


namespace BuisnessLayer
{
    public interface INotificationManager
    {
        Task<bool> ProcessNotificationAsync(string recipientEmail, string subject, string message);
    }
    public class NotificationManager : INotificationManager
    {
        private readonly IEmailSender _emailSender;
        private readonly INotificationRepository _repository;

        public NotificationManager(IEmailSender emailSender, INotificationRepository repository)
        {
            _emailSender = emailSender;
            _repository = repository;
        }

        public async Task<bool> ProcessNotificationAsync(string recipientEmail, string subject, string message)
        {
            var result = await _emailSender.SendEmailAsync(recipientEmail, subject, message);

            // تسجيل السجل في الداتابيز
            await _repository.LogNotificationAsync(recipientEmail, subject, result.IsSuccess, result.ErrorMessage);

            return result.IsSuccess;
        }
    }
}
