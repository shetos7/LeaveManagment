using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace LeaveManagment.Controllers;

public abstract class BaseController : ControllerBase
{
    protected Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("UserId");
        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
        {
            throw new UnauthorizedAccessException("User ID not found in token");
        }
        return userId;
    }

    protected bool IsManager()
    {
        var isManagerClaim = User.FindFirst("IsManager");
        return isManagerClaim != null && bool.TryParse(isManagerClaim.Value, out var isManager) && isManager;
    }

    protected bool IsHR()
    {
        var isHRClaim = User.FindFirst("IsHR");
        return isHRClaim != null && bool.TryParse(isHRClaim.Value, out var isHR) && isHR;
    }
}

