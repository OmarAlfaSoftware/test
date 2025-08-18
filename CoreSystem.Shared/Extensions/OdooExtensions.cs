using System.Globalization;
using System.Collections;
using System.Text.Json;


/// <summary>
/// Provides extension methods for working with Odoo integration.
/// </summary>
public static class OdooExtensions
{
    /// <summary>
    /// Safely parses an Amazon date string to a nullable DateTime.
    /// </summary>
    /// <param name="dateString">The date string to parse.</param>
    /// <returns>A nullable DateTime representing the parsed date, or null if parsing fails.</returns>
    public static DateTime? ParseAmazonDate(this string? dateString)
    {
        if (string.IsNullOrWhiteSpace(dateString))
            return null;

        if (DateTime.TryParseExact(dateString, 
            new[] { "yyyy-MM-ddTHH:mm:ssZ", "yyyy-MM-dd", "yyyy-MM-dd HH:mm:ss" }, 
            CultureInfo.InvariantCulture, 
            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, 
            out var result))
        {
            return result;
        }

        return null;
    }

    /// <summary>
    /// Converts a dictionary to a JSON string using the specified JSON serializer options.
    /// </summary>
    /// <param name="dictionary">The dictionary to convert.</param>
    /// <param name="options">The JSON serializer options to use.</param>
    /// <returns>A JSON string representation of the dictionary.</returns>
    public static string ToJsonString(this IDictionary<string, object> dictionary, JsonSerializerOptions options)
    {
        return JsonSerializer.Serialize(dictionary, options);
    }

    /// <summary>
    /// Gets a value from the dictionary by key, converting it to the specified type.
    /// </summary>
    /// <typeparam name="T">The type to convert the value to.</typeparam>
    /// <param name="dictionary">The dictionary to get the value from.</param>
    /// <param name="key">The key of the value to get.</param>
    /// <param name="defaultValue">The default value to return if the key is not found.</param>
    /// <returns>The converted value, or the default value if the key is not found.</returns>
    public static T? GetValue<T>(this IDictionary<string, object> dictionary, string key, T? defaultValue = default)
    {
        if (dictionary.TryGetValue(key, out var value) && value != null)
        {
            try
            {
                return (T)Convert.ChangeType(value, typeof(T));
            }
            catch
            {
                return defaultValue;
            }
        }
        return defaultValue;
    }

    /// <summary>
    /// Safely gets a nested value from a dictionary path.
    /// </summary>
    /// <typeparam name="T">The type to convert the value to.</typeparam>
    /// <param name="dictionary">The source dictionary.</param>
    /// <param name="keys">The path of keys to navigate the nested dictionary.</param>
    /// <param name="defaultValue">The default value to return if the path is not found.</param>
    /// <returns>The value at the specified path, or the default value if not found.</returns>
    public static T? GetNestedValue<T>(this IDictionary<string, object> dictionary, string[] keys, T? defaultValue = default)
    {
        object current = dictionary;

        foreach (var key in keys)
        {
            if (current is IDictionary<string, object> dict)
            {
                if (!dict.TryGetValue(key, out var value))
                    return defaultValue;
                
                current = value;
            }
            else
            {
                return defaultValue;
            }
        }

        try
        {
            return (T)Convert.ChangeType(current, typeof(T));
        }
        catch
        {
            return defaultValue;
        }
    }

    /// <summary>
    /// Converts a list of objects to a list of the specified type.
    /// </summary>
    /// <typeparam name="T">The type to convert the objects to.</typeparam>
    /// <param name="source">The source enumerable.</param>
    /// <returns>A list of the specified type.</returns>
    public static List<T> ToListOf<T>(this IEnumerable source)
    {
        if (source == null)
            return new List<T>();

        return source.Cast<object>()
                    .Select(x => (T)Convert.ChangeType(x, typeof(T)))
                    .ToList();
    }

    /// <summary>
    /// Converts a value to an Odoo-compatible boolean (1 or 0).
    /// </summary>
    /// <param name="value">The boolean value to convert.</param>
    /// <returns>1 if true, 0 if false.</returns>
    public static int ToOdooBool(this bool value) => value ? 1 : 0;

    /// <summary>
    /// Converts a boolean? to an Odoo-compatible boolean (1 or 0).
    /// </summary>
    /// <param name="value">The nullable boolean value to convert.</param>
    /// <param name="defaultValue">The default value to use if the input is null.</param>
    /// <returns>1 if true, 0 if false or null (with default value).</returns>
    public static int ToOdooBool(this bool? value, bool defaultValue = false) => (value ?? defaultValue).ToOdooBool();
}
