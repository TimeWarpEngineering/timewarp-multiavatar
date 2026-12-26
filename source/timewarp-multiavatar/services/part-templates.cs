#region Purpose
// Loads the SVG part templates from the embedded svg-templates JSON resources and serves them by avatar type and part name.
#endregion

#region Design
// The avatar type is the numeric prefix of the embedded file name (e.g. "00" from TimeWarp.Multiavatar.data.svg_templates.00-robo.json).
#endregion

namespace TimeWarp.Multiavatar;

public static class PartTemplates
{
    private static readonly Dictionary<string, Dictionary<string, string>> Templates =
        AvatarDataLoader.Load("svg_templates", MultiavatarJsonContext.Default.DictionaryStringString);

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