namespace ABACUS.CRM;

/// <summary>
/// Parameters for the V2026 OData function <c>SubjectSearch</c> (fuzzy subject lookup).
/// </summary>
public sealed class SubjectSearchRequest
{
    /// <summary>
    /// Creates a search request.
    /// </summary>
    /// <param name="searchQuery">Free-text query (required).</param>
    public SubjectSearchRequest(string searchQuery)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(searchQuery);
        SearchQuery = searchQuery;
    }

    /// <summary>Free-text search string (e.g. <c>Swiss</c>).</summary>
    public string SearchQuery { get; }

    /// <summary>Optional cap on returned results (Abacus <c>MaximumResults</c>).</summary>
    public int? MaximumResults { get; init; }

    /// <summary>
    /// Optional subject type filter. Pass the enum member name only (<c>Person</c> or <c>Organisation</c>);
    /// the SDK formats it as <c>ch.abacus.adre.SubjectType'{value}'</c>.
    /// </summary>
    public string? SubjectType { get; init; }

    /// <summary>
    /// Builds the OData function path, e.g.
    /// <c>/SubjectSearch(SearchQuery='Swiss',MaximumResults=10,SubjectType=ch.abacus.adre.SubjectType'Person')</c>.
    /// </summary>
    public string ToODataPath()
    {
        var args = new List<string>
        {
            $"SearchQuery='{EscapeODataString(SearchQuery)}'",
        };

        if (MaximumResults is int max)
        {
            if (max < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(MaximumResults), max, "MaximumResults must be >= 1.");
            }

            args.Add($"MaximumResults={max}");
        }

        if (!string.IsNullOrWhiteSpace(SubjectType))
        {
            var member = SubjectType.Trim();
            if (member.Contains('\'', StringComparison.Ordinal) || member.Contains(',', StringComparison.Ordinal))
            {
                throw new ArgumentException("SubjectType must be a simple enum member name.", nameof(SubjectType));
            }

            args.Add($"SubjectType=ch.abacus.adre.SubjectType'{member}'");
        }

        return $"/SubjectSearch({string.Join(',', args)})";
    }

    private static string EscapeODataString(string value) =>
        value.Replace("'", "''", StringComparison.Ordinal);
}
