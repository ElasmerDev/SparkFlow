// -----------------------------------------------------------------------------
// File: CanonicalJson.cs
// Path: ./src/External/SparkFlow.External.Licensing/Internal/CanonicalJson.cs
// Summary:
//   Implements the CanonicalJson component.
//
// Responsibilities:
//   - Provide the implementation for CanonicalJson
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace LicenseLib.Internal;

internal static class CanonicalJson
{
    public static string SerializeCanonical(object obj)
    {
        var token = JToken.FromObject(obj, JsonSerializer.CreateDefault(new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore,
            DefaultValueHandling = DefaultValueHandling.Ignore
        }));

        var normalized = Normalize(token);
        return normalized.ToString(Formatting.None);
    }

    private static JToken Normalize(JToken token)
    {
        return token.Type switch
        {
            JTokenType.Object => NormalizeObject((JObject)token),
            JTokenType.Array => new JArray(((JArray)token).Select(Normalize)),
            _ => token
        };
    }

    private static JObject NormalizeObject(JObject obj)
    {
        var props = obj.Properties()
            .OrderBy(p => p.Name, StringComparer.Ordinal)
            .Select(p => new JProperty(p.Name, Normalize(p.Value)));

        var normalized = new JObject();
        foreach (var p in props)
            normalized.Add(p);

        return normalized;
    }
}