#region Purpose
// Loads the SVG part templates from the embedded svg-templates JSON resources and serves them by avatar type and part name.
#endregion

#region Design
// The avatar type is the numeric prefix of the resource file name (e.g. "00" from TimeWarp.Multiavatar.data.svg-templates.00-robo.json). The loader also accepts the svg_templates spelling in case the hyphen is converted to an underscore in resource names.
#endregion

namespace TimeWarp.Multiavatar;

public static class PartTemplates
{
    private static readonly Dictionary<string, Dictionary<string, string>> Templates = [];
    
    static PartTemplates()
    {
        LoadTemplates();
    }
    
    private static void LoadTemplates()
    {
        Assembly assembly = typeof(PartTemplates).Assembly;
        string[] resourceNames = assembly.GetManifestResourceNames();
        
        string[] templateResources =
        [
            .. resourceNames.Where(name =>
                name.Contains(".data.svg-templates.", StringComparison.Ordinal) &&
                name.EndsWith(".json", StringComparison.Ordinal))
        ];
        
        if (templateResources.Length == 0)
        {
            templateResources =
            [
                .. resourceNames.Where(name =>
                    name.Contains(".data.svg_templates.", StringComparison.Ordinal) &&
                    name.EndsWith(".json", StringComparison.Ordinal))
            ];
        }
        
        if (templateResources.Length == 0)
        {
            throw new InvalidOperationException(
                $"No SVG template resources found. Ensure Data/svg-templates/*.json files are embedded as resources. Available resources: {string.Join(", ", resourceNames.Take(5))}...");
        }
        
        foreach (string resourceName in templateResources)
        {
            string fileName = resourceName.Split('.').Last(item => item.Contains('-', StringComparison.Ordinal));
            string avatarType = fileName.Split('-')[0];
            
            using Stream? stream = assembly.GetManifestResourceStream(resourceName);
            if (stream == null) continue;
            
            using StreamReader streamReader = new(stream);
            string json = streamReader.ReadToEnd();
            Dictionary<string, string>? parts = JsonSerializer.Deserialize(json, MultiavatarJsonContext.Default.DictionaryStringString);
            
            if (parts != null)
            {
                Templates[avatarType] = parts;
            }
        }
    }
    
    public static string GetPart(string avatarType, string partName)
    {
        if (Templates.TryGetValue(avatarType, out Dictionary<string, string>? parts))
        {
            if (parts.TryGetValue(partName, out string? template))
            {
                return template;
            }
        }
        
        return string.Empty;
    }
    
    public static Dictionary<string, string> GetAllParts(string avatarType)
    {
        return Templates.TryGetValue(avatarType, out Dictionary<string, string>? parts) ? parts : [];
    }
}