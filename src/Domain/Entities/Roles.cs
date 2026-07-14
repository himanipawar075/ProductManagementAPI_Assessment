namespace Domain.Entities;

/// <summary>
/// Canonical role names used across the application for authorization.
/// </summary>
public static class Roles
{
    public const string Admin = "Admin";
    public const string User = "User";

    public static readonly string[] All = { Admin, User };
}
