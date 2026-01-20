using Microsoft.AspNetCore.Http;
using SchoolManagementSystem.Application.DTO_s.Notification;

namespace SchoolManagementSystem.Application.Services.NotificationStreamService
{
    public interface INotificationStreamService
    {
        void AddClient(string userId, HttpResponse httpResponse);
        Task NotifyUser(string userId, NotificationDto notification);
        void RemoveClient(string userId);
    }
}
