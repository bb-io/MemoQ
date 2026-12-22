using Apps.Memoq.Actions;
using Apps.Memoq.Models.LiveDocs.Request;
using Apps.Memoq.Models.ServerProjects.Requests;
using Tests.MemoQ.Base;

namespace Tests.MemoQ;

[TestClass]
public class LiveDocsTests : TestBase
{
    private LiveDocsActions Actions => new(InvocationContext);
    
    [TestMethod]
    public async Task SearchProjectCorpora_ReturnsProjectCorpora()
    {
        // Arrange
        var input = new SearchProjectCorporaRequest { };

        // Act
        var result = await Actions.SearchProjectCorpora(input);

        // Assert
        PrintJsonResult(result);
    }

    [TestMethod]
    public async Task AddCorpusToProject_ReturnsAddedProject()
    {
        // Arrange
        var projectRequest = new ProjectRequest { ProjectGuid = "76a9677c-eeef-f111-8765-a8a15994f72e" };
        var corpusRequest = new CorpusRequest { CorpusGuid = "0db82c39-b09d-4fd4-b0c9-a5cb4f1d35b2" };
        var input = new AddCorpusToProjectRequest { ReplaceExisting = true };

        // Act
        var result = await Actions.AddCorpusToProject(projectRequest, corpusRequest, input);

        // Assert
        PrintJsonResult(result);
        Assert.IsNotEmpty(result.Corpora);
    }

    [TestMethod]
    public async Task GetProjectCorpora_ReturnsProjectCorpora()
    {
        // Arrange
        var projectRequest = new ProjectRequest { ProjectGuid = "76a9677c-eeef-f111-8765-a8a15994f72e" };

        // Act
        var result = await Actions.GetProjectCorpora(projectRequest);

        // Assert
        PrintJsonResult(result);
        Assert.IsNotEmpty(result.Corpora);
    }
}