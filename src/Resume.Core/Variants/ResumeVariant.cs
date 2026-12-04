using System.Text.Json;

namespace Resume.Core.Variants;

public sealed record RichBulletRun(string? Text = null, Uri? Url = null, bool Bold = false);

public sealed record ExperienceOverride(
  string Company,
  string? DateRange = null,
  IReadOnlyList<string>? Bullets = null,
  IReadOnlyList<string>? AppendBullets = null,
  IReadOnlyList<IReadOnlyList<RichBulletRun>>? RichBullets = null,
  IReadOnlyList<IReadOnlyList<RichBulletRun>>? AppendRichBullets = null
);

public sealed record ResumeVariant(
  string? Headline = null,
  string? Summary = null,
  bool? IncludePhone = null,
  string? PhoneOverride = null,
  IReadOnlyDictionary<string, IReadOnlyList<string>>? AdditionalSkills = null,
  IReadOnlyList<string>? ProjectNames = null,
  IReadOnlyList<ExperienceOverride>? ExperienceOverrides = null
)
{
  private static readonly JsonSerializerOptions JsonOptions = new()
  {
    PropertyNameCaseInsensitive = true,
    ReadCommentHandling = JsonCommentHandling.Skip,
    AllowTrailingCommas = true
  };

  public static ResumeVariant LoadFromFile(string path)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(path);
    var json = File.ReadAllText(path);
    return JsonSerializer.Deserialize<ResumeVariant>(json, JsonOptions)
      ?? throw new InvalidOperationException($"Variant file '{path}' deserialized to null.");
  }
}