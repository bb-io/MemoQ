using Apps.MemoQ;
using Apps.MemoQ.Extensions;
using Apps.MemoQ.Models.Dto;
using Apps.Memoq.Models.LiveDocs.Request;
using Apps.Memoq.Models.LiveDocs.Response;
using Apps.Memoq.Models.ServerProjects.Requests;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Actions;
using Blackbird.Applications.Sdk.Common.Invocation;
using MQS.LiveDocs;
using CorpusInfo = MQS.ServerProject.CorpusInfo;

namespace Apps.Memoq.Actions;

[ActionList("Live docs")]
public class LiveDocsActions(InvocationContext invocationContext) : MemoqInvocable(invocationContext)
{
    [Action("Add LiveDocs corpus to project", Description = "Assigns the corpus to the specified project")]
    public async Task<ProjectCorporaResponse> AddCorpusToProject(
        [ActionParameter] ProjectRequest projectRequest,
        [ActionParameter] CorpusRequest corpusRequest,
        [ActionParameter] AddCorpusToProjectRequest input)
    {
        var projectGuid = GuidExtensions.ParseWithErrorHandling(projectRequest.ProjectGuid);
        var corpusGuid = GuidExtensions.ParseWithErrorHandling(corpusRequest.CorpusGuid);

        Guid[] corpora = input.ReplaceExisting == true
            ? [corpusGuid]
            : [.. (await GetAssignedCorpora(projectGuid)).Select(c => c.Guid).Append(corpusGuid).Distinct()];

        await ExecuteWithHandling(() => ProjectService.Service.SetProjectCorporaAsync(projectGuid, corpora));

        return await GetProjectCorpora(projectRequest);
    }

    [Action("Get LiveDocs corpora assigned to project", Description = "Get all LiveDocs corpora assigned to a project")]
    public async Task<ProjectCorporaResponse> GetProjectCorpora([ActionParameter] ProjectRequest projectRequest)
    {
        var corpora = await GetAssignedCorpora(GuidExtensions.ParseWithErrorHandling(projectRequest.ProjectGuid));
        return new(corpora.Select(x => new CorpusDto(x)).ToArray());
    }

    [Action("Search LiveDocs corpora", Description = "Search LiveDocs corpora on the server")]
    public async Task<ProjectCorporaResponse> SearchProjectCorpora([ActionParameter] SearchProjectCorporaRequest input)
    {
        var filter = new CorpusListFilter { NameOrDescription = input.Name };
        var result = await ExecuteWithHandling(() => LiveDocsService.Service.ListCorpora2Async(filter));
        return new(result.Select(x => new CorpusDto(x)).ToArray());
    }

    private async Task<CorpusInfo[]> GetAssignedCorpora(Guid projectGuid)
    {
        var result = await ExecuteWithHandling(() => ProjectService.Service.ListProjectCorporaAsync(projectGuid));
        return result.Corpora;
    }
}