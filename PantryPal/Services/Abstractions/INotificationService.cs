using System;

namespace PantryPal.Services.Abstractions
{
    public enum NotificationLevel
    {
        Info,
        Success,
        Warning,
        Error
    }

    public sealed class Notification
    {
        public string Message { get; init; } = "";
        public NotificationLevel Level { get; init; } = NotificationLevel.Info;
        public int DurationMs { get; init; } = 1600;
    }

    public interface INotificationService
    {
        // Raised when a notification should be shown in-app
        event Action<Notification>? OnNotify;

        // Publish a custom notification
        void Publish(string message, NotificationLevel level = NotificationLevel.Info, int durationMs = 1600);

        // Convenience helpers
        void Info(string message, int durationMs = 1600);
        void Success(string message, int durationMs = 1600);
        void Warning(string message, int durationMs = 1600);
        void Error(string message, int durationMs = 1600);
    }
}
