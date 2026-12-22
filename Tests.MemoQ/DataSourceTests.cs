using Tests.MemoQ.Base;
using Apps.Memoq.DataSourceHandlers;
using Apps.MemoQ.DataSourceHandlers;
using Apps.Memoq.Models.ServerProjects.Requests;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Tests.MemoQ;

[TestClass]
public class DataSourceTests : TestBase
{
    [TestMethod]
    public async Task Projects_returns_values()
    {
        var handler = new ProjectDataHandler(InvocationContext);

        var result = await handler.GetDataAsync(new DataSourceContext { }, CancellationToken.None);
        foreach (var item in result)
        {
            Console.WriteLine($"{item.Value}: {item.DisplayName}");
        }
        Assert.IsTrue(result.Count() > 0);
    }

    [TestMethod]
    public async Task ProjectTemplateDataHandler_returns_values()
    {
        var handler = new ProjectTemplateDataHandler(InvocationContext);

        var result = await handler.GetDataAsync(new DataSourceContext { }, CancellationToken.None);

        foreach (var item in result) 
        {
            Console.WriteLine($"Name {item.DisplayName} , ID: {item.Value}");
        }

        Assert.IsNotNull(result);
    }

    [TestMethod]
    public async Task ProjectCorporaDataHandler_ReturnsProjectCorpora()
    {
        // Arrange
        var projectRequest = new ProjectRequest { ProjectGuid = "76a9677c-eeef-f111-8765-a8a15994f72e" };
        var handler = new ProjectCorpusDataHandler(InvocationContext, projectRequest);

        // Act
        var result = await handler.GetDataAsync(new DataSourceContext { }, CancellationToken.None);

        // Assert
        PrintDataHandlerResult(result);
        Assert.IsNotNull(result);
    }

    [TestMethod]
    public async Task LiveDocsCorpusDataHandler_ReturnsCorpora()
    {
        // Arrange
        var handler = new LiveDocsCorpusDataHandler(InvocationContext);

        // Act
        var result = await handler.GetDataAsync(new DataSourceContext { }, CancellationToken.None);

        // Assert
        PrintDataHandlerResult(result);
        Assert.IsNotNull(result);
    }
}
