namespace TinyTasker.Contracts.Configuration;

/// <summary>
/// Represents application time zone settings.
/// Example appsettings.json structure:
/// <code>
/// "TimeZone": {
///   "Id": "Eastern Standard Time"
/// }
/// </code>
/// </summary>
public sealed class TimeZoneOptions
{
    /// <summary>
    /// The configuration section name.
    /// </summary>
    public const string SectionName = "TimeZone";

    /// <summary>
    /// Gets or sets the configured time zone identifier.
    /// Defaults to North American Eastern time.
    /// The configured value may use either a Windows or IANA time zone identifier.
    /// </summary>
    public string Id { get; set; } = "Eastern Standard Time";
}
