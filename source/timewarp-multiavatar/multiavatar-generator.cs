#region Purpose
// Public entry point that turns an input string into a Multiavatar SVG by hashing it, selecting the six parts, colouring them and composing the final SVG.
#endregion

#region Design
// Public types are MultiavatarGenerator, HashService, AvatarPartSelection and ThemeVariant.
// Parts are layered in the fixed order env, head, clo, top, eyes, mouth; sansEnv blanks the env layer. The optional overrideAvatarPartSelection overrides the part number and theme variant chosen from the hash.
// Hash slices map to parts as env 0-2, clo 2-4, head 4-6, mouth 6-8, eyes 8-10, top 10-12; each selection is a two-digit part number plus a theme variant letter (e.g. "12A").
// GetFinalSvg returns an empty string for a missing template and the uncoloured template for a missing theme. A theme variant missing the requested part throws KeyNotFoundException.
// The library does no external I/O. All templates and themes are embedded resources.
#endregion

namespace TimeWarp.Multiavatar;

public static class MultiavatarGenerator
{
    public static string Generate(string input, bool sansEnv = false, AvatarPartSelection overrideAvatarPartSelection = default)
    {
        if (string.IsNullOrEmpty(input))
            return "";
        
        string hash = HashService.GenerateHash(input);

        string Layer(string partName, int offset)
        {
            AvatarPartSelection hashAvatarPartSelection = HashService.GetPartSelection(hash.Substring(offset, 2));
            int number = overrideAvatarPartSelection.PartNumber ?? hashAvatarPartSelection.PartNumber!.Value;
            ThemeVariant themeVariant = overrideAvatarPartSelection.ThemeVariant ?? hashAvatarPartSelection.ThemeVariant!.Value;
            return GetFinalSvg(partName, number, themeVariant);
        }

        return "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 231 231\">" +
               (sansEnv ? "" : Layer("env", 0)) +
               Layer("head", 4) +
               Layer("clo", 2) +
               Layer("top", 10) +
               Layer("eyes", 8) +
               Layer("mouth", 6) +
               "</svg>";
    }

    private static string GetFinalSvg(string partName, int number, ThemeVariant themeVariant)
    {
        string avatarTypeNumber = number.ToString("D2", CultureInfo.InvariantCulture);
        string svgTemplate = PartTemplates.GetPart(avatarTypeNumber, partName);
        if (string.IsNullOrEmpty(svgTemplate))
        {
            return "";
        }
        
        string[] colors = ThemeService.GetThemeColors(avatarTypeNumber, themeVariant, partName);
        return ColorReplacementService.ReplaceColors(svgTemplate, colors);
    }
}