using System;
using System.Collections.Generic;

namespace EventManager.Api.DTOs
{
    public class CanBoDashboardEventDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? Location { get; set; }
        public int MaxParticipants { get; set; }
    }

    public class DashboardSummaryDto
    {
        public int ActiveEvents { get; set; }
        public int PendingTasks { get; set; }
        public int TotalParticipants { get; set; }
        public int EventDocuments { get; set; }
        public int SentNotifications { get; set; }
        public int CompletedReports { get; set; }

        public int TotalAccounts { get; set; }
        public int TotalEvents { get; set; }
        public int UpcomingCount { get; set; }
        public int PublishedNotifications { get; set; }
        public int PendingTasksCount { get; set; }
        public int PendingNotificationsCount { get; set; }
        public int UnmarkedParticipantsCount { get; set; }
        public List<CanBoDashboardEventDto> UpcomingEvents { get; set; } = new();
    }
}
