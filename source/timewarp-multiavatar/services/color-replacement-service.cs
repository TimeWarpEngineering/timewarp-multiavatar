#region Purpose
// Replaces the colour placeholders (e.g. "#01;" becomes "#ff0000;") in an SVG part template with the colours of the selected theme variant.
#endregion

#region Design
// Mirrors the original JavaScript: for each placeholder match, in order, only the first occurrence of that matched text in the current string is replaced by the next colour.
#endregion

namespace TimeWarp.Multiavatar;

public static partial class ColorReplacementService
{
    public static string ReplaceColors(string svgString, string[] colors)
    {
        ArgumentException.ThrowIfNullOrEmpty(svgString);
        ArgumentNullException.ThrowIfNull(colors);
        
        Regex regex = ColorPlaceholderRegex();
        MatchCollection placeholderMatchCollection = regex.Matches(svgString);
        
        string resultFinal = svgString;
        
        for (int i = 0; i < placeholderMatchCollection.Count && i < colors.Length; i++)
        {
            string fullMatch = placeholderMatchCollection[i].Value;
            string replacement = colors[i] + ";";
            
            global::TimeWarp.Terminal.Terminal.WriteErrorLine($"Replacing first occurrence of {fullMatch} -> {replacement}");
            
            int index = resultFinal.IndexOf(fullMatch, StringComparison.Ordinal);
            if (index >= 0)
            {
                resultFinal = resultFinal.Remove(index, fullMatch.Length).Insert(index, replacement);
            }
        }
        
        return resultFinal;
    }

    [GeneratedRegex(@"#(.*?);")]
    private static partial Regex ColorPlaceholderRegex();
}