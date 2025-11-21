using LeaveManagement.Domain.Common;

namespace LeaveManagement.Domain.Entities;

public class LeaveType : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public int MaxDaysPerYear { get; private set; }
    public bool RequiresApproval { get; private set; } = true;
    public bool IsActive { get; private set; } = true;
    public bool CanCarryForward { get; private set; } = false;
    public int? MinDaysAdvanceNotice { get; private set; }

    // Navigation properties
    public ICollection<LeaveRequest> LeaveRequests { get; private set; } = new List<LeaveRequest>();
    public ICollection<LeaveBalance> LeaveBalances { get; private set; } = new List<LeaveBalance>();

    private LeaveType() { } // For EF Core

    public LeaveType(string name, int maxDaysPerYear, bool requiresApproval = true, 
        string? description = null, bool canCarryForward = false, int? minDaysAdvanceNotice = null)
    {
        Name = name;
        MaxDaysPerYear = maxDaysPerYear;
        RequiresApproval = requiresApproval;
        Description = description;
        CanCarryForward = canCarryForward;
        MinDaysAdvanceNotice = minDaysAdvanceNotice;
    }

    public void Update(string name, int maxDaysPerYear, bool requiresApproval, 
        string? description = null, bool canCarryForward = false, int? minDaysAdvanceNotice = null)
    {
        Name = name;
        MaxDaysPerYear = maxDaysPerYear;
        RequiresApproval = requiresApproval;
        Description = description;
        CanCarryForward = canCarryForward;
        MinDaysAdvanceNotice = minDaysAdvanceNotice;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }
}

