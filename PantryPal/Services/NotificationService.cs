using System;
using PantryPal.Services.Abstractions;

namespace PantryPal.Services
{
    public sealed class NotificationService : INotificationService
    {
        public event Action<Notification>? OnNotify;

        public void Publish(string message, NotificationLevel level = NotificationLevel.Info, int durationMs = 1600)
        {
            if (string.IsNullOrWhiteSpace(message)) return;

            OnNotify?.Invoke(new Notification
            {
                Message = message.Trim(),
                Level = level,
                DurationMs = durationMs
            });
        }

        public void Info(string message, int durationMs = 1600) => Publish(message, NotificationLevel.Info, durationMs);
        public void Success(string message, int durationMs = 1600) => Publish(message, NotificationLevel.Success, durationMs);
        public void Warning(string message, int durationMs = 1600) => Publish(message, NotificationLevel.Warning, durationMs);
        public void Error(string message, int durationMs = 1600) => Publish(message, NotificationLevel.Error, durationMs);
    }
}
