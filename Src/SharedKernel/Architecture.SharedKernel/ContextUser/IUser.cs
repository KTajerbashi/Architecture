namespace Architecture.SharedKernel.ContextUser;

public interface IUser
{
    // User Identity
    int? UserId { get; }

    // Active User Role Membership
    int? UserRoleId { get; }

    // Identity Role
    int? RoleId { get; }

    // Role Information
    string RoleTitle { get; }

    // Personal Information
    string DisplayName { get; }

    string Email { get; }

    // HTTP Request Information
    string UserAgent { get; }

    string ClientIp { get; }

    // Authorization Information
    bool IsAdmin { get; }

    // Authentication State
    bool IsAuthenticated { get; }
}
