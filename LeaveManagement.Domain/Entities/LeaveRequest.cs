using LeaveManagement.Domain.Common;
using LeaveManagement.Domain.ValueObjects;

namespace LeaveManagement.Domain.Entities;

public class LeaveRequest : BaseEntity
{
    public Guid EmployeeId { get; private set; }
    public Guid LeaveTypeId { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }
    public int Days { get; private set; }
    public string Reason { get; private set; } = string.Empty;
    public LeaveStatus Status { get; private set; } = LeaveStatus.Pending;
    public Guid? ApprovedBy { get; private set; }
    public DateTime? ApprovedAt { get; private set; }
    public string? RejectionReason { get; private set; }
    public DateTime? CancelledAt { get; private set; }

    // Navigation properties
    public Employee Employee { get; private set; } = null!;
    public LeaveType LeaveType { get; private set; } = null!;
    public Employee? Approver { get; private set; }

    private LeaveRequest() { } // For EF Core

    public LeaveRequest(Guid employeeId, Guid leaveTypeId, DateTime startDate, 
        DateTime endDate, string reason)
    {
        EmployeeId = employeeId;
        LeaveTypeId = leaveTypeId;
        StartDate = startDate.Date;
        EndDate = endDate.Date;
        Reason = reason;
        Days = (EndDate - StartDate).Days + 1;
        Status = LeaveStatus.Pending;
    }

    public void Approve(Guid approvedBy)
    {
        if (Status != LeaveStatus.Pending)
            throw new InvalidOperationException("Only pending leave requests can be approved");

        Status = LeaveStatus.Approved;
        ApprovedBy = approvedBy;
        ApprovedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Reject(Guid rejectedBy, string rejectionReason)
    {
        if (Status != LeaveStatus.Pending)
            throw new InvalidOperationException("Only pending leave requests can be rejected");

        Status = LeaveStatus.Rejected;
        ApprovedBy = rejectedBy;
        ApprovedAt = DateTime.UtcNow;
        RejectionReason = rejectionReason;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (Status == LeaveStatus.Cancelled)
            throw new InvalidOperationException("Leave request is already cancelled");

        if (Status == LeaveStatus.Rejected)
            throw new InvalidOperationException("Cannot cancel a rejected leave request");

        Status = LeaveStatus.Cancelled;
        CancelledAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public bool IsOverlapping(DateTime startDate, DateTime endDate)
    {
        var range = new DateRange(StartDate, EndDate);
        var otherRange = new DateRange(startDate, endDate);
        return range.Overlaps(otherRange);
    }
}

