namespace LeaveManagement.Application.Interfaces;

public interface INotificationService
{
    Task SendLeaveRequestNotificationAsync(string employeeEmail, string managerEmail, Guid leaveRequestId, CancellationToken cancellationToken = default);
    Task SendLeaveApprovalNotificationAsync(string employeeEmail, Guid leaveRequestId, bool isApproved, string? reason = null, CancellationToken cancellationToken = default);
    Task SendUpcomingLeaveReminderAsync(string employeeEmail, Guid leaveRequestId, DateTime startDate, CancellationToken cancellationToken = default);
    Task SendPendingApprovalReminderAsync(string managerEmail, Guid leaveRequestId, CancellationToken cancellationToken = default);
}

