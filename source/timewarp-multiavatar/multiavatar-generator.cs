#region Purpose
// Public entry point that turns an input string into a Multiavatar SVG by hashing it, selecting the six parts, colouring them and composing the final SVG.
#endregion

#region Design
// Parts are layered in the fixed order env, head, clo, top, eyes, mouth; sansEnv blanks the env layer. The optional ver dictionary overrides the part number and theme variant chosen from the hash.
// Hash slices map to parts as env 0-2, clo 2-4, head 4-6, mouth 6-8, eyes 8-10, top 10-12; each selection is a two-digit part number plus a theme variant letter (e.g. "12A"). The env part's number is the avatar type logged for debugging.
// GetFinalSvg returns an empty string when the part template is missing and the uncoloured template when the theme has no colours for it.
#endregion

namespace TimeWarp.Multiavatar;

public static class MultiavatarGenerator
{
    public static string Generate(string input, bool sansEnv = false, Dictionary<string, string>? ver = null)
    {
        if (string.IsNullOrEmpty(input))
            return "";
        
        string hash = HashService.GenerateHash(input);
        
        Dictionary<string, string> parts = new()
        {
            ["env"] = HashService.GetPartSelection(hash.Substring(0, 2)),
            ["clo"] = HashService.GetPartSelection(hash.Substring(2, 2)),
            ["head"] = HashService.GetPartSelection(hash.Substring(4, 2)),
            ["mouth"] = HashService.GetPartSelection(hash.Substring(6, 2)),
            ["eyes"] = HashService.GetPartSelection(hash.Substring(8, 2)),
            ["top"] = HashService.GetPartSelection(hash.Substring(10, 2))
        };
        
        string envPartSelection = parts["env"];
        string avatarType = envPartSelection[..2];
        
        global::TimeWarp.Terminal.Terminal.WriteErrorLine($"DEBUG: Avatar type={avatarType} from env={envPartSelection}");
        
        Dictionary<string, string> final = [];
        
        foreach (KeyValuePair<string, string> partKeyValuePair in parts)
        {
            if (partKeyValuePair.Key == "part") continue;
            
            string partNumber = partKeyValuePair.Value[..2];
            string partThemeVariant = partKeyValuePair.Value[^1..];
            
            string finalPartNumber = partNumber;
            string finalThemeVariant = partThemeVariant;
            
            if (ver != null)
            {
                if (ver.TryGetValue("part", out string? verPart))
                {
                    finalPartNumber = verPart;
                }
                
                if (ver.TryGetValue("theme", out string? verTheme))
                {
                    finalThemeVariant = verTheme;
                }
            }
            
            global::TimeWarp.Terminal.Terminal.WriteErrorLine($"  Part {partKeyValuePair.Key}: partNumber={finalPartNumber}, theme={finalThemeVariant}");
            final[partKeyValuePair.Key] = GetFinalSvg(partKeyValuePair.Key, finalPartNumber, finalThemeVariant);
        }
        
        if (sansEnv)
        {
            final["env"] = "";
        }
        
        string svgStart = "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 231 231\">";
        string svgEnd = "</svg>";
        
        return svgStart + 
               final["env"] + 
               final["head"] + 
               final["clo"] + 
               final["top"] + 
               final["eyes"] + 
               final["mouth"] + 
               svgEnd;
    }
    
    private static string GetFinalSvg(string partName, string avatarType, string themeVariant)
    {
        string avatarTypeNumber = avatarType.Length >= 2 ? avatarType.Substring(0, 2) : avatarType;
        
        string svgTemplate = PartTemplates.GetPart(avatarTypeNumber, partName);
        if (string.IsNullOrEmpty(svgTemplate))
        {
            return "";
        }
        
        string[] colors = ThemeService.GetThemeColors(avatarTypeNumber, themeVariant, partName);
        if (colors.Length == 0)
        {
            return svgTemplate;
        }
        
        return ColorReplacementService.ReplaceColors(svgTemplate, colors);
    }
}