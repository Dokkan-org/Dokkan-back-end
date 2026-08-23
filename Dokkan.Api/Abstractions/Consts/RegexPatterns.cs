namespace Dokkan.Api.Abstractions.Consts;

public static class RegexPatterns
{
    public const string Password =
        @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{8,}$";
    public const string SKU =
        @"^[A-Z0-9_-]+$";
    public const string CapitalLetters =
        @"^[A-Z]+$";
}
