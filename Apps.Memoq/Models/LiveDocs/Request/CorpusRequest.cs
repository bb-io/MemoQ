using Apps.MemoQ.DataSourceHandlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Memoq.Models.LiveDocs.Request;

public class CorpusRequest
{
    [Display("Corpus ID"), DataSource(typeof(LiveDocsCorpusDataHandler))]
    public string CorpusGuid { get; set; } = string.Empty;
}