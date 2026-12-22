using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Invocation;
using MQS.LiveDocs;

namespace Apps.MemoQ.DataSourceHandlers;

public class LiveDocsCorpusDataHandler(InvocationContext invocationContext)
    : MemoqInvocable(invocationContext), IAsyncDataSourceItemHandler
{
    public async Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context, CancellationToken cancellationToken)
    {
        var filter = new CorpusListFilter { NameOrDescription = context.SearchString };
        var result = await ExecuteWithHandling(() => LiveDocsService.Service.ListCorpora2Async(filter));

        return result.Select(x => new DataSourceItem(x.Guid.ToString(), x.Name)).ToList();
    }
}