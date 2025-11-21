using LeaveManagement.Domain.Common;

namespace LeaveManagement.Domain.Entities;

public class LeaveBalance : BaseEntity
{
    public Guid EmployeeId { get; private set; }
    public Guid LeaveTypeId { get; private set; }
    public int Balance { get; private set; }
    public int Year { get; private set; }
    public int? CarriedForwardFromPreviousYear { get; private set; }

    // Navigation properties
    public Employee Employee { get; private set; } = null!;
    public LeaveType LeaveType { get; private set; } = null!;

    private LeaveBalance() { } // For EF Core

    public LeaveBalance(Guid employeeId, Guid leaveTypeId, int balance, int year, 
        int? carriedForwardFromPreviousYear = null)
    {
        EmployeeId = employeeId;
        LeaveTypeId = leaveTypeId;
        Balance = balance;
        Year = year;
        CarriedForwardFromPreviousYear = carriedForwardFromPreviousYear;
    }

    public void Deduct(int days)
    {
        if (days < 0)
            throw new ArgumentException("Days to deduct must be positive", nameof(days));

        if (Balance < days)
            throw new InvalidOperationException($"Insufficient leave balance. Available: {Balance}, Requested: {days}");

        Balance -= days;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Add(int days)
    {
        if (days < 0)
            throw new ArgumentException("Days to add must be positive", nameof(days));

        Balance += days;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetBalance(int balance)
    {
        if (balance < 0)
            throw new ArgumentException("Balance cannot be negative", nameof(balance));

        Balance = balance;
        UpdatedAt = DateTime.UtcNow;
    }
}

