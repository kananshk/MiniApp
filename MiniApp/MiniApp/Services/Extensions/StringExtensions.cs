namespace MiniApp.Services.Extensions;

public static class StringExtensions
{
	public static bool IsNullOrWhiteSpace(this string? value) => string.IsNullOrWhiteSpace(value);

	public static bool ContainsIgnoreCase(this string value, string searchText) =>
		value.Contains(searchText, StringComparison.OrdinalIgnoreCase);

	public static bool EqualsIgnoreCase(this string value, string other) =>
		string.Equals(value, other, StringComparison.OrdinalIgnoreCase);
}
