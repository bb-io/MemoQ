using Blackbird.Applications.Sdk.Common;

namespace Apps.Memoq.Models.LiveDocs.Request;

public class SearchProjectCorporaRequest
{
    [Display("Corpus name")]
    public string? Name { get; set; }
}