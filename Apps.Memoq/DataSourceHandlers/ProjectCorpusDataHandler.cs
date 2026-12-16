using Apps.MemoQ.Extensions;
using Apps.Memoq.Models.ServerProjects.Requests;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.MemoQ.DataSourceHandlers;

public class ProjectCorpusDataHandler : MemoqInvocable, IAsyncDataSourceItemHandler
{
    private readonly Guid _projectGuid;
    
    public ProjectCorpusDataHandler(
        InvocationContext invocationContext,
        [ActionParameter] ProjectRequest projectRequest) : base(invocationContext)
    {
        if (string.IsNullOrEmpty(projectRequest.ProjectGuid))
            throw new PluginMisconfigurationException("Please select a project first");

        _projectGuid = GuidExtensions.ParseWithErrorHandling(projectRequest.ProjectGuid);
    }

    public async Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context, CancellationToken cancellationToken)
    {
        var result = await ExecuteWithHandling(() => ProjectService.Service.ListProjectCorporaAsync(_projectGuid));

        return result.Corpora
            .Where(c => context.SearchString is null || c.Name.Contains(context.SearchString, StringComparison.OrdinalIgnoreCase))
            .Select(c => new DataSourceItem(c.Guid.ToString(), c.Name))
            .ToList();
    }
}