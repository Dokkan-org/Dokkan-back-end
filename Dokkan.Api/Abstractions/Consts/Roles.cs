namespace Dokkan.Api.Abstractions.Consts;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Member = "Member";

    public static IReadOnlyList<string> All => [Admin, Member];
}
