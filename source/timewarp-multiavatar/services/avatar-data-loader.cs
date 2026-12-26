#region Purpose
// Load embedded SVG templates and themes by avatar number.
#endregion

#region Design
// The original source is unknown. A comparison with @multiavatar/multiavatar 1.0.7 found only five differences:
// the top template in 15-meta.json uses #111; where upstream uses #fff; for five placeholders.
// Every variant replaces all five with theme colours.
#endregion

namespace TimeWarp.Multiavatar;

internal static class AvatarDataLoader
{
    internal static Dictionary<string, T> Load<T>(string folder, JsonTypeInfo<T> jsonTypeInfo) where T : class
    {
        Assembly assembly = typeof(AvatarDataLoader).Assembly;
        string prefix = $"TimeWarp.Multiavatar.data.{folder}.";
        Dictionary<string, T> data = [];

        foreach (string name in assembly.GetManifestResourceNames())
        {
            if (!name.StartsWith(prefix, StringComparison.Ordinal) || !name.EndsWith(".json", StringComparison.Ordinal))
            {
                continue;
            }

            string number = name[prefix.Length..name.IndexOf('-', prefix.Length, StringComparison.Ordinal)];
            using Stream stream = assembly.GetManifestResourceStream(name)
                ?? throw new InvalidOperationException($"Cannot open embedded resource '{name}'.");
            data[number] = JsonSerializer.Deserialize(stream, jsonTypeInfo)
                ?? throw new InvalidOperationException($"Embedded resource '{name}' contains JSON null.");
        }

        if (data.Count == 0)
        {
            throw new InvalidOperationException($"No embedded JSON resources found with prefix '{prefix}'.");
        }

        return data;
    }
}
