using Apps.Memoq.Callbacks.Models.Payload.DocumentDelivery;
using Apps.MemoQ.Callbacks.Models.Response;
using Blackbird.Applications.Sdk.Common;

namespace Apps.Memoq.Callbacks.Models.Response;

public class DocumentDeliveredResponse
{
    [Display("Project ID")]
    public string ProjectGuid { get; set; }

    [Display("Project name")]
    public string ProjectName { get; set; }

    [Display("File ID")]
    public string DocumentGuid { get; set; }

    [Display("File name")]
    public string DocumentName { get; set; }

    [Display("External file ID")]
    public string ExternalDocumentId { get; set; }

    [Display("New assigned users")]
    public List<NewAssignedUserResponse> NewAssignedUsers { get; set; }

    [Display("New workflow status")]
    public string NewWorkflowStatus { get; set; }

    [Display("Previous workflow status")]
    public string PreviousWorkflowStatus { get; set; }

    [Display("Target language code")]
    public string TargetLanguageCode { get; set; }
    
    public DocumentDeliveredResponse(DocumentDeliveryData payload)
    {
        var item = payload.DeliveredItems.DeliveryItem;
        
        ProjectGuid = payload.ProjectInfo.ProjectGuid;
        ProjectName = payload.ProjectInfo.ProjectName;
        DocumentGuid = item.DocumentGuid;
        DocumentName = item.DocumentName;
        ExternalDocumentId = item.ExternalDocumentId;

        NewAssignedUsers = (item.NewAssignedUserId ?? [])
            .Zip(item.NewAssignedUserName ?? [], (id, name) => new NewAssignedUserResponse(id, name))
            .ToList();

        NewWorkflowStatus = item.NewWorkflowStatus;
        PreviousWorkflowStatus = item.PreviousWorkflowStatus;
        TargetLanguageCode = item.TargetLanguageCode;
    }
}