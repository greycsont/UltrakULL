namespace UltrakULL;

/// <summary>
/// Small text helpers shared by the localization layer.
/// </summary>
public static class StringHelper
{
    /// <summary>
    /// Makes Line Vertical: "abc" -> "a\nb\nc". Returns null/empty as-is.
    /// </summary>
    public static string MakeVertical(string input)
    {
        return string.IsNullOrEmpty(input) ? input : string.Join("\n", input.ToCharArray());
    }
}
