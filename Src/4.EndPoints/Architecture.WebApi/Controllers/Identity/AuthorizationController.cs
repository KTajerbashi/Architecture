//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc;

namespace Architecture.WebApi.Controllers.Identity;

//[Authorize(Roles = "Admin")]
public class AuthorizationController : AuthController
{


    [HttpGet]
    public async Task<IActionResult> Index()
    {
        await Task.CompletedTask;
        return Ok();
    }

    //    private readonly IAuthorizationManagementService _authzService;

    //    public AuthorizationController(IAuthorizationManagementService authzService)
    //        => _authzService = authzService;

    //    // ---------- نقش‌ها (Roles) ----------

    //    [HttpGet("roles")]
    //    public async Task<IActionResult> GetRoles([FromQuery] PaginationQuery query, CancellationToken ct)
    //        => Ok(await _authzService.GetRolesAsync(query, ct));

    //    [HttpGet("roles/{roleId:guid}")]
    //    public async Task<IActionResult> GetRole(Guid roleId, CancellationToken ct)
    //        => Ok(await _authzService.GetRoleAsync(roleId, ct));

    //    [HttpPost("roles")]
    //    public async Task<IActionResult> CreateRole([FromBody] CreateRoleRequest request, CancellationToken ct)
    //    {
    //        var role = await _authzService.CreateRoleAsync(request, ct);
    //        return CreatedAtAction(nameof(GetRole), new { roleId = role.Id }, role);
    //    }

    //    [HttpPut("roles/{roleId:guid}")]
    //    public async Task<IActionResult> UpdateRole(Guid roleId, [FromBody] UpdateRoleRequest request, CancellationToken ct)
    //    {
    //        await _authzService.UpdateRoleAsync(roleId, request, ct);
    //        return NoContent();
    //    }

    //    [HttpDelete("roles/{roleId:guid}")]
    //    public async Task<IActionResult> DeleteRole(Guid roleId, CancellationToken ct)
    //    {
    //        await _authzService.DeleteRoleAsync(roleId, ct);
    //        return NoContent();
    //    }

    //    // ---------- دسترسی‌ها (Permissions) ----------

    //    [HttpGet("permissions")]
    //    public async Task<IActionResult> GetAllPermissions(CancellationToken ct)
    //        => Ok(await _authzService.GetAllPermissionsAsync(ct));

    //    [HttpGet("roles/{roleId:guid}/permissions")]
    //    public async Task<IActionResult> GetRolePermissions(Guid roleId, CancellationToken ct)
    //        => Ok(await _authzService.GetRolePermissionsAsync(roleId, ct));

    //    [HttpPut("roles/{roleId:guid}/permissions")]
    //    public async Task<IActionResult> SetRolePermissions(Guid roleId, [FromBody] SetPermissionsRequest request, CancellationToken ct)
    //    {
    //        await _authzService.SetRolePermissionsAsync(roleId, request.Permissions, ct);
    //        return NoContent();
    //    }

    //    // ---------- نقش‌های کاربر ----------

    //    [HttpGet("users/{userId:guid}/roles")]
    //    public async Task<IActionResult> GetUserRoles(Guid userId, CancellationToken ct)
    //        => Ok(await _authzService.GetUserRolesAsync(userId, ct));

    //    [HttpPost("users/{userId:guid}/roles")]
    //    public async Task<IActionResult> AssignRoleToUser(Guid userId, [FromBody] AssignRoleRequest request, CancellationToken ct)
    //    {
    //        await _authzService.AssignRoleAsync(userId, request.RoleId, ct);
    //        return NoContent();
    //    }

    //    [HttpDelete("users/{userId:guid}/roles/{roleId:guid}")]
    //    public async Task<IActionResult> RemoveRoleFromUser(Guid userId, Guid roleId, CancellationToken ct)
    //    {
    //        await _authzService.RemoveRoleAsync(userId, roleId, ct);
    //        return NoContent();
    //    }

    //    // ---------- Claims کاربر ----------

    //    [HttpGet("users/{userId:guid}/claims")]
    //    public async Task<IActionResult> GetUserClaims(Guid userId, CancellationToken ct)
    //        => Ok(await _authzService.GetUserClaimsAsync(userId, ct));

    //    [HttpPost("users/{userId:guid}/claims")]
    //    public async Task<IActionResult> AddUserClaim(Guid userId, [FromBody] ClaimRequest request, CancellationToken ct)
    //    {
    //        await _authzService.AddUserClaimAsync(userId, request, ct);
    //        return NoContent();
    //    }

    //    [HttpDelete("users/{userId:guid}/claims")]
    //    public async Task<IActionResult> RemoveUserClaim(Guid userId, [FromBody] ClaimRequest request, CancellationToken ct)
    //    {
    //        await _authzService.RemoveUserClaimAsync(userId, request, ct);
    //        return NoContent();
    //    }

    //    // ---------- بررسی دسترسی کاربر جاری (برای UI) ----------

    //    [HttpGet("my-permissions")]
    //    [Authorize] // override: همه کاربران لاگین‌شده
    //    public async Task<IActionResult> GetMyPermissions(CancellationToken ct)
    //        => Ok(await _authzService.GetUserPermissionsAsync(User.GetUserId(), ct));

    //    [HttpGet("check")]
    //    [Authorize]
    //    public async Task<IActionResult> CheckPermission([FromQuery] string permission, CancellationToken ct)
    //        => Ok(new { Allowed = await _authzService.HasPermissionAsync(User.GetUserId(), permission, ct) });
}
