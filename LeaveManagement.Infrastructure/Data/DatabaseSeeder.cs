using LeaveManagement.Application.Interfaces;
using LeaveManagement.Domain.Entities;
using LeaveManagement.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LeaveManagement.Infrastructure.Data;

public class DatabaseSeeder
{
    private readonly LeaveManagementDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ILeaveTypeRepository _leaveTypeRepository;
    private readonly ILeaveBalanceRepository _leaveBalanceRepository;
    private readonly ILogger<DatabaseSeeder> _logger;

    public DatabaseSeeder(
        LeaveManagementDbContext context,
        IPasswordHasher passwordHasher,
        ILeaveTypeRepository leaveTypeRepository,
        ILeaveBalanceRepository leaveBalanceRepository,
        ILogger<DatabaseSeeder> logger)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _leaveTypeRepository = leaveTypeRepository;
        _leaveBalanceRepository = leaveBalanceRepository;
        _logger = logger;
    }

    public async Task SeedManagersAsync()
    {
        try
        {
            // Check if managers already exist
            var existingManagers = await _context.Employees
                .Where(e => e.IsManager)
                .AnyAsync();

            if (existingManagers)
            {
                _logger.LogInformation("Managers already exist in the database. Skipping seed.");
            }
            else
            {
                var managers = new List<Employee>
                {
                    new Employee(
                        "John",
                        "Smith",
                        "john.smith@company.com",
                        _passwordHasher.HashPassword("Manager123!"),
                        null,
                        isManager: true,
                        isHR: false
                    ),
                    new Employee(
                        "Sarah",
                        "Johnson",
                        "sarah.johnson@company.com",
                        _passwordHasher.HashPassword("Manager123!"),
                        null,
                        isManager: true,
                        isHR: false
                    ),
                    new Employee(
                        "Michael",
                        "Williams",
                        "michael.williams@company.com",
                        _passwordHasher.HashPassword("Manager123!"),
                        null,
                        isManager: true,
                        isHR: false
                    ),
                    new Employee(
                        "Emily",
                        "Brown",
                        "emily.brown@company.com",
                        _passwordHasher.HashPassword("Manager123!"),
                        null,
                        isManager: true,
                        isHR: false
                    ),
                    new Employee(
                        "David",
                        "Jones",
                        "david.jones@company.com",
                        _passwordHasher.HashPassword("Manager123!"),
                        null,
                        isManager: true,
                        isHR: false
                    )
                };

                await _context.Employees.AddRangeAsync(managers);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Successfully seeded {Count} managers.", managers.Count);
            }

            // Check if HR employees already exist
            var existingHR = await _context.Employees
                .Where(e => e.IsHR)
                .AnyAsync();

            if (existingHR)
            {
                _logger.LogInformation("HR employees already exist in the database. Skipping seed.");
            }
            else
            {
                var hrEmployees = new List<Employee>
                {
                    new Employee(
                        "Lisa",
                        "Anderson",
                        "lisa.anderson@company.com",
                        _passwordHasher.HashPassword("HR123!"),
                        null,
                        isManager: false,
                        isHR: true
                    ),
                    new Employee(
                        "Robert",
                        "Taylor",
                        "robert.taylor@company.com",
                        _passwordHasher.HashPassword("HR123!"),
                        null,
                        isManager: false,
                        isHR: true
                    ),
                    new Employee(
                        "Jennifer",
                        "Martinez",
                        "jennifer.martinez@company.com",
                        _passwordHasher.HashPassword("HR123!"),
                        null,
                        isManager: false,
                        isHR: true
                    )
                };

                await _context.Employees.AddRangeAsync(hrEmployees);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Successfully seeded {Count} HR employees.", hrEmployees.Count);
            }

            // Seed normal employees
            var existingEmployees = await _context.Employees
                .Where(e => !e.IsManager && !e.IsHR)
                .AnyAsync();

            if (existingEmployees)
            {
                _logger.LogInformation("Normal employees already exist in the database. Skipping seed.");
            }
            else
            {
                // Get first manager to assign as manager for some employees
                var firstManager = await _context.Employees
                    .Where(e => e.IsManager)
                    .FirstOrDefaultAsync();

                var normalEmployees = new List<Employee>
                {
                    new Employee(
                        "James",
                        "Wilson",
                        "james.wilson@company.com",
                        _passwordHasher.HashPassword("Employee123!"),
                        firstManager?.Id,
                        isManager: false,
                        isHR: false
                    ),
                    new Employee(
                        "Mary",
                        "Moore",
                        "mary.moore@company.com",
                        _passwordHasher.HashPassword("Employee123!"),
                        firstManager?.Id,
                        isManager: false,
                        isHR: false
                    ),
                    new Employee(
                        "William",
                        "Taylor",
                        "william.taylor@company.com",
                        _passwordHasher.HashPassword("Employee123!"),
                        firstManager?.Id,
                        isManager: false,
                        isHR: false
                    ),
                    new Employee(
                        "Patricia",
                        "Anderson",
                        "patricia.anderson@company.com",
                        _passwordHasher.HashPassword("Employee123!"),
                        firstManager?.Id,
                        isManager: false,
                        isHR: false
                    ),
                    new Employee(
                        "Richard",
                        "Thomas",
                        "richard.thomas@company.com",
                        _passwordHasher.HashPassword("Employee123!"),
                        firstManager?.Id,
                        isManager: false,
                        isHR: false
                    ),
                    new Employee(
                        "Jennifer",
                        "Jackson",
                        "jennifer.jackson@company.com",
                        _passwordHasher.HashPassword("Employee123!"),
                        firstManager?.Id,
                        isManager: false,
                        isHR: false
                    ),
                    new Employee(
                        "Joseph",
                        "White",
                        "joseph.white@company.com",
                        _passwordHasher.HashPassword("Employee123!"),
                        firstManager?.Id,
                        isManager: false,
                        isHR: false
                    ),
                    new Employee(
                        "Linda",
                        "Harris",
                        "linda.harris@company.com",
                        _passwordHasher.HashPassword("Employee123!"),
                        firstManager?.Id,
                        isManager: false,
                        isHR: false
                    ),
                    new Employee(
                        "Thomas",
                        "Martin",
                        "thomas.martin@company.com",
                        _passwordHasher.HashPassword("Employee123!"),
                        firstManager?.Id,
                        isManager: false,
                        isHR: false
                    ),
                    new Employee(
                        "Barbara",
                        "Thompson",
                        "barbara.thompson@company.com",
                        _passwordHasher.HashPassword("Employee123!"),
                        firstManager?.Id,
                        isManager: false,
                        isHR: false
                    )
                };

                await _context.Employees.AddRangeAsync(normalEmployees);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Successfully seeded {Count} normal employees.", normalEmployees.Count);
            }

            // Initialize leave balances for all employees
            await InitializeLeaveBalancesForAllEmployeesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while seeding employees.");
            throw;
        }
    }

    private async Task InitializeLeaveBalancesForAllEmployeesAsync()
    {
        try
        {
            var currentYear = DateTime.UtcNow.Year;
            var allEmployees = await _context.Employees.Where(e => e.IsActive).ToListAsync();
            var allLeaveTypes = await _context.LeaveTypes.Where(lt => lt.IsActive).ToListAsync();

            if (!allEmployees.Any() || !allLeaveTypes.Any())
            {
                _logger.LogInformation("No employees or leave types found. Skipping leave balance initialization.");
                return;
            }

            int balanceCount = 0;
            foreach (var employee in allEmployees)
            {
                foreach (var leaveType in allLeaveTypes)
                {
                    // Check if balance already exists
                    var existingBalance = await _leaveBalanceRepository.GetByEmployeeAndLeaveTypeAsync(
                        employee.Id, leaveType.Id, currentYear);

                    if (existingBalance == null)
                    {
                        // Create leave balance with max days per year
                        var balance = new LeaveBalance(
                            employee.Id,
                            leaveType.Id,
                            leaveType.MaxDaysPerYear,
                            currentYear,
                            null);

                        await _leaveBalanceRepository.AddAsync(balance);
                        balanceCount++;
                    }
                }
            }

            if (balanceCount > 0)
            {
                await _context.SaveChangesAsync();
                _logger.LogInformation("Successfully initialized {Count} leave balances for {EmployeeCount} employees.", 
                    balanceCount, allEmployees.Count);
            }
            else
            {
                _logger.LogInformation("Leave balances already exist. Skipping initialization.");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while initializing leave balances.");
            throw;
        }
    }

    public async Task SeedLeaveTypesAsync()
    {
        try
        {
            // Check if leave types already exist
            var existingLeaveTypes = await _context.LeaveTypes.AnyAsync();

            if (existingLeaveTypes)
            {
                _logger.LogInformation("Leave types already exist in the database. Skipping seed.");
                return;
            }

            var leaveTypes = new List<LeaveType>
            {
                new LeaveType(
                    name: "Annual Leave",
                    maxDaysPerYear: 25,
                    requiresApproval: true,
                    description: "Paid annual vacation leave for employees",
                    canCarryForward: true,
                    minDaysAdvanceNotice: 7
                ),
                new LeaveType(
                    name: "Sick Leave",
                    maxDaysPerYear: 10,
                    requiresApproval: false,
                    description: "Leave for illness or medical appointments",
                    canCarryForward: false,
                    minDaysAdvanceNotice: null
                ),
                new LeaveType(
                    name: "Personal Leave",
                    maxDaysPerYear: 5,
                    requiresApproval: true,
                    description: "Personal time off for personal matters",
                    canCarryForward: false,
                    minDaysAdvanceNotice: 3
                ),
                new LeaveType(
                    name: "Maternity Leave",
                    maxDaysPerYear: 90,
                    requiresApproval: true,
                    description: "Maternity leave for expecting mothers",
                    canCarryForward: false,
                    minDaysAdvanceNotice: 30
                ),
                new LeaveType(
                    name: "Paternity Leave",
                    maxDaysPerYear: 10,
                    requiresApproval: true,
                    description: "Paternity leave for new fathers",
                    canCarryForward: false,
                    minDaysAdvanceNotice: 14
                ),
                new LeaveType(
                    name: "Emergency Leave",
                    maxDaysPerYear: 5,
                    requiresApproval: false,
                    description: "Emergency leave for urgent personal situations",
                    canCarryForward: false,
                    minDaysAdvanceNotice: null
                ),
                new LeaveType(
                    name: "Unpaid Leave",
                    maxDaysPerYear: 30,
                    requiresApproval: true,
                    description: "Unpaid leave for extended time off",
                    canCarryForward: false,
                    minDaysAdvanceNotice: 14
                ),
                new LeaveType(
                    name: "Compensatory Leave",
                    maxDaysPerYear: 10,
                    requiresApproval: false,
                    description: "Compensatory time off for overtime work",
                    canCarryForward: true,
                    minDaysAdvanceNotice: 3
                ),
                new LeaveType(
                    name: "Bereavement Leave",
                    maxDaysPerYear: 5,
                    requiresApproval: false,
                    description: "Leave for death of family member",
                    canCarryForward: false,
                    minDaysAdvanceNotice: null
                ),
                new LeaveType(
                    name: "Study Leave",
                    maxDaysPerYear: 5,
                    requiresApproval: true,
                    description: "Leave for educational purposes or exams",
                    canCarryForward: false,
                    minDaysAdvanceNotice: 14
                )
            };

            foreach (var leaveType in leaveTypes)
            {
                await _leaveTypeRepository.AddAsync(leaveType);
            }

            await _context.SaveChangesAsync();

            _logger.LogInformation("Successfully seeded {Count} leave types.", leaveTypes.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while seeding leave types.");
            throw;
        }
    }
}

