#region Purpose
// A hash selection supplies both values. An override can leave either value to the hash.
#endregion

namespace TimeWarp.Multiavatar;

public readonly record struct AvatarPartSelection
{
    public int? PartNumber { get; }
    public ThemeVariant? ThemeVariant { get; }

    public AvatarPartSelection(int? partNumber = null, ThemeVariant? themeVariant = null)
    {
        if (partNumber is < 0 or > 15)
        {
            throw new ArgumentOutOfRangeException(nameof(partNumber));
        }

        if (themeVariant.HasValue && !Enum.IsDefined(themeVariant.Value))
        {
            throw new ArgumentOutOfRangeException(nameof(themeVariant));
        }

        PartNumber = partNumber;
        ThemeVariant = themeVariant;
    }

    public override string ToString() => string.Create(CultureInfo.InvariantCulture, $"{PartNumber:D2}{ThemeVariant}");
}
