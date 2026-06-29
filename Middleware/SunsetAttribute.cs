namespace ProductCatalog.Middleware;

/// <summary>
/// Optionally placed on a controller or action to control sunset header behaviour.
/// - Date: explicit sunset date (defaults to 6 months from now if omitted)
/// - SuccessorVersion: explicit version to advertise in the Link header (defaults to
///   auto-discovering the latest non-deprecated version if omitted)
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class SunsetAttribute : Attribute
{
    public DateTimeOffset? Date { get; }
    public string? SuccessorVersion { get; }

    public SunsetAttribute() { }

    public SunsetAttribute(string date) => Date = DateTimeOffset.Parse(date);

    public SunsetAttribute(string date, string successorVersion)
    {
        Date = DateTimeOffset.Parse(date);
        SuccessorVersion = successorVersion;
    }
}
