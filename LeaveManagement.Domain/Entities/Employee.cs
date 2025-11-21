using LeaveManagement.Domain.Common;

namespace LeaveManagement.Domain.Entities;

public class Employee : BaseEntity
{
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public Guid? ManagerId { get; private set; }
    public bool IsManager { get; private set; }
    public bool IsHR { get; private set; }
    public bool IsActive { get; private set; } = true;

    // Navigation properties
    public Employee? Manager { get; private set; }
    public ICollection<Employee> Subordinates { get; private set; } = new List<Employee>();
    public ICollection<LeaveRequest> LeaveRequests { get; private set; } = new List<LeaveRequest>();
    public ICollection<LeaveBalance> LeaveBalances { get; private set; } = new List<LeaveBalance>();

    private Employee() { } // For EF Core

    public Employee(string firstName, string lastName, string email, string passwordHash, Guid? managerId = null, bool isManager = false, bool isHR = false)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PasswordHash = passwordHash;
        ManagerId = managerId;
        IsManager = isManager;
        IsHR = isHR;
    }

    public void SetPasswordHash(string passwordHash)
    {
        PasswordHash = passwordHash;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateManager(Guid? managerId)
    {
        ManagerId = managerId;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetAsManager(bool isManager)
    {
        IsManager = isManager;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetAsHR(bool isHR)
    {
        IsHR = isHR;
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

    public void UpdatePersonalInfo(string firstName, string lastName, string email)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("First name cannot be empty", nameof(firstName));
        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Last name cannot be empty", nameof(lastName));
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be empty", nameof(email));

        FirstName = firstName;
        LastName = lastName;
        Email = email;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateInfo(string firstName, string lastName, string? email, Guid? managerId, bool? isManager, bool? isHR)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("First name cannot be empty", nameof(firstName));
        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Last name cannot be empty", nameof(lastName));

        FirstName = firstName;
        LastName = lastName;
        
        if (!string.IsNullOrWhiteSpace(email))
        {
            Email = email;
        }

        if (managerId.HasValue)
        {
            ManagerId = managerId;
        }

        if (isManager.HasValue)
        {
            IsManager = isManager.Value;
        }

        if (isHR.HasValue)
        {
            IsHR = isHR.Value;
        }

        UpdatedAt = DateTime.UtcNow;
    }
}

