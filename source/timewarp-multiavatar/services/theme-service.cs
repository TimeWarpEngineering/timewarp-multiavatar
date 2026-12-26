#region Purpose
// Loads the theme colour data from the embedded themes JSON resources and looks up colours by theme number, variant and part name.
#endregion

#region Design
// The theme number is the numeric prefix of the resource file name (e.g. "00" from TimeWarp.Multiavatar.data.themes.00-robo.json). An unknown theme yields no colours, but a known theme missing the requested part throws KeyNotFoundException.
#endregion

namespace TimeWarp.Multiavatar;

internal static class ThemeService
{
    private static readonly Dictionary<string, Theme> Themes =
        AvatarDataLoader.Load("themes", MultiavatarJsonContext.Default.Theme);

    public static Theme? GetTheme(string themeNumber)
    {
        return Themes.TryGetValue(themeNumber, out Theme? theme) ? theme : null;
    }
    
    public static string[] GetThemeColors(string themeNumber, ThemeVariant themeVariant, string partName)
    {
        Theme? theme = GetTheme(themeNumber);
        if (theme == null) return [];
        
        Dictionary<string, string[]> variantData = themeVariant switch
        {
            ThemeVariant.A => theme.A,
            ThemeVariant.B => theme.B,
            ThemeVariant.C => theme.C,
            _ => throw new ArgumentOutOfRangeException(nameof(themeVariant))
        };
        
        if (!variantData.TryGetValue(partName, out string[]? colors))
        {
            throw new KeyNotFoundException($"Part '{partName}' not found in theme {themeNumber} variant {themeVariant}. Available parts: {string.Join(", ", variantData.Keys)}");
        }
        
        return colors;
    }
}