#region Purpose
// Regression tests for MultiavatarGenerator.Generate: equivalence with the upstream JavaScript generator,
// determinism, sansEnv, the ver override and edge inputs.
#endregion

#region Design
// Compare against upstream @multiavatar/multiavatar SVGs or their UTF-8 SHA-256 hashes
// (see references/readme.md). A mismatch means this port differs from the web version: record it, do not edit
// the reference to match.
// Fourteen palettes in upstream 1.0.7 multiavatar.js have more colours than SVG placeholders.
// Assert their trailing colours directly because they never appear in the rendered SVG.
// For partial overrides, Binx Bond starts with env 05C (79) and head 06A (13) in SVG order.
#endregion

namespace TimeWarp.Multiavatar.Tests;

internal abstract class MultiavatarGenerator_Generate_Given_
{
  private const string SvgStart = "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 231 231\">";

  [ModuleInitializer]
  internal static void Register() => RegisterTests<MultiavatarGenerator_Generate_Given_>();

  [Input("binx-bond", "Binx Bond")]
  [Input("starcrasher", "Starcrasher")]
  [Input("leia", "Leia")]
  [Input("alice", "alice")]
  [Input("bob", "bob")]
  [Input("digit-one", "1")]
  [Input("timewarp-multiavatar", "timewarp-multiavatar")]
  public static Task Input_Should_Equal_Upstream_Reference(string referenceName, string input)
  {
    MultiavatarGenerator.Generate(input).ShouldBe(ReferenceSvg.Load(referenceName));
    return Task.CompletedTask;
  }

  public static Task NonAsciiInput_Should_Equal_Upstream_Reference()
  {
    MultiavatarGenerator.Generate("Ünïcødé 漢字 🙂").ShouldBe(ReferenceSvg.Load("non-ascii"));
    return Task.CompletedTask;
  }

  public static Task EmptyInput_Should_Return_Empty_String()
  {
    MultiavatarGenerator.Generate(string.Empty).ShouldBe(string.Empty);
    return Task.CompletedTask;
  }

  public static Task SameInput_Should_Return_Same_Svg()
  {
    string first = MultiavatarGenerator.Generate("Binx Bond");
    _ = MultiavatarGenerator.Generate("Starcrasher");
    string second = MultiavatarGenerator.Generate("Binx Bond");

    second.ShouldBe(first);
    return Task.CompletedTask;
  }

  public static Task SansEnv_Should_Omit_Environment_And_Otherwise_Match()
  {
    string full = MultiavatarGenerator.Generate("Binx Bond");
    string sansEnv = MultiavatarGenerator.Generate("Binx Bond", sansEnv: true);

    sansEnv.ShouldBe(ReferenceSvg.Load("binx-bond.sans-env"));
    sansEnv.ShouldStartWith(SvgStart);
    sansEnv.Length.ShouldBeLessThan(full.Length);
    full.ShouldEndWith(sansEnv[SvgStart.Length..]);
    return Task.CompletedTask;
  }

  public static async Task EveryVerOverride_Should_Equal_Upstream_Reference()
  {
    string path = Path.Combine(AppContext.BaseDirectory, "references", "ver.sha256");
    string[] references = await File.ReadAllLinesAsync(path).ConfigureAwait(false);
    references.Length.ShouldBe(48);

    int index = 0;
    for (int type = 0; type < 16; type++)
    {
      foreach (ThemeVariant themeVariant in Enum.GetValues<ThemeVariant>())
      {
        AvatarPartSelection avatarPartSelection = new(type, themeVariant);
        string svg = MultiavatarGenerator.Generate("Binx Bond", overrideAvatarPartSelection: avatarPartSelection);
        byte[] hash = System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(svg));

        $"{avatarPartSelection} {Convert.ToHexStringLower(hash)}".ShouldBe(references[index], $"ver {avatarPartSelection}");
        index++;
      }
    }
  }

  public static Task PartialOverrides_Should_Keep_The_Other_Hash_Value_Per_Layer()
  {
    string partOnly = MultiavatarGenerator.Generate("Binx Bond", overrideAvatarPartSelection: new(partNumber: 7));
    string themeOnly = MultiavatarGenerator.Generate("Binx Bond", overrideAvatarPartSelection: new(themeVariant: ThemeVariant.B));

    partOnly.ShouldStartWith(SvgStart + Layer("07", ThemeVariant.C, "env") + Layer("07", ThemeVariant.A, "head"));
    themeOnly.ShouldStartWith(SvgStart + Layer("05", ThemeVariant.B, "env") + Layer("06", ThemeVariant.B, "head"));
    return Task.CompletedTask;

    static string Layer(string part, ThemeVariant themeVariant, string name) =>
      ColorReplacementService.ReplaceColors(PartTemplates.GetPart(part, name), ThemeService.GetThemeColors(part, themeVariant, name));
  }

  public static Task UnrenderedColours_Should_Equal_Upstream_Themes()
  {
    Check("05", ThemeVariant.A, "mouth", 1, ["#cf9f76"]);
    Check("05", ThemeVariant.B, "mouth", 1, ["#af9f94"]);
    Check("05", ThemeVariant.C, "mouth", 1, ["#cf9f76"]);
    Check("06", ThemeVariant.B, "top", 6, ["none", "none"]);
    Check("06", ThemeVariant.C, "top", 6, ["none", "none"]);
    Check("07", ThemeVariant.B, "clo", 1, ["#ff9809", "#491f49"]);
    Check("07", ThemeVariant.C, "clo", 1, ["#000", "#14fffd"]);
    Check("11", ThemeVariant.A, "top", 2, ["#ffc"]);
    Check("11", ThemeVariant.B, "top", 2, ["#ff90f4"]);
    Check("11", ThemeVariant.C, "top", 2, ["none"]);
    Check("12", ThemeVariant.B, "head", 1, ["none0000"]);
    Check("13", ThemeVariant.A, "mouth", 1, ["#000"]);
    Check("13", ThemeVariant.B, "mouth", 1, ["#000"]);
    Check("13", ThemeVariant.C, "mouth", 1, ["#000"]);

    return Task.CompletedTask;

    static void Check(string part, ThemeVariant themeVariant, string layer, int rendered, string[] expected)
    {
      string[] colours = ThemeService.GetThemeColors(part, themeVariant, layer);
      colours[rendered..].ShouldBe(expected, $"{part}{themeVariant}/{layer}");
    }
  }
}
