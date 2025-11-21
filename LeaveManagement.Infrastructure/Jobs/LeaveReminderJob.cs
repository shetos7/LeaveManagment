using LeaveManagement.Application.Interfaces;
using LeaveManagement.Domain.Repositories;
using LeaveManagement.Domain.ValueObjects;
using Microsoft.Extensions.Logging;

namespace LeaveManagement.Infrastructure.Jobs;

public class LeaveReminderJob
{
    private readonly ILeaveRequestRepository _leaveRequestRepository;
    private readonly INotificationService _notificationService;
    private readonly ILogger<LeaveReminderJob> _logger;

    public LeaveReminderJob(
        ILeaveRequestRepository leaveRequestRepository,
        INotificationService notificationService,
        ILogger<LeaveReminderJob> logger)
    {
        _leaveRequestRepository = leaveRequestRepository;
        _notificationService = notificationService;
        _logger = logger;
    }

    public async Task SendUpcomingLeaveRemindersAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting upcoming leave reminders job");

        var tomorrow = DateTime.UtcNow.Date.AddDays(1);
        var nextWeek = DateTime.UtcNow.Date.AddDays(7);

        var upcomingLeaves = await _leaveRequestRepository.GetUpcomingApprovedLeavesAsync(tomorrow, cancellationToken);
        var leavesToRemind = upcomingLeaves.Where(l => l.StartDate >= tomorrow && l.StartDate <= nextWeek);

        foreach (var leave in leavesToRemind)
        {
            try
            {
                await _notificationService.SendUpcomingLeaveReminderAsync(
                    leave.Employee.Email, leave.Id, leave.StartDate, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending reminder for leave request {LeaveRequestId}", leave.Id);
            }
        }

        _logger.LogInformation("Completed upcoming leave reminders job. Sent {Count} reminders", leavesToRemind.Count());
    }

    public async Task SendPendingApprovalRemindersAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting pending approval reminders job");

        var twoDaysAgo = DateTime.UtcNow.AddDays(-2);
        var pendingLeaves = new List<Domain.Entities.LeaveRequest>();

        foreach (var leave in pendingLeaves)
        {
            if (leave.Employee.ManagerId.HasValue)
            {
                try
                {
                    var manager = leave.Approver ?? leave.Employee.Manager;
                    if (manager != null)
                    {
                        await _notificationService.SendPendingApprovalReminderAsync(
                            manager.Email, leave.Id, cancellationToken);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error sending pending approval reminder for leave request {LeaveRequestId}", leave.Id);
                }
            }
        }

        _logger.LogInformation("Completed pending approval reminders job. Sent {Count} reminders", pendingLeaves.Count);
    }
}

