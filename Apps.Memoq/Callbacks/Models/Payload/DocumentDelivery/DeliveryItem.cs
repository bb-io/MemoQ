using System.Xml.Serialization;

namespace Apps.Memoq.Callbacks.Models.Payload.DocumentDelivery;

public class DeliveryItem
{
    private const string ArraysNs = "http://schemas.microsoft.com/2003/10/Serialization/Arrays";
    
    public string DocumentGuid { get; set; }

    public string DocumentName { get; set; }
    
    public string ExternalDocumentId { get; set; }

    [XmlArray, XmlArrayItem("guid", Namespace = ArraysNs)]
    public string[] NewAssignedUserId { get; set; } = [];

    [XmlArray, XmlArrayItem("string", Namespace = ArraysNs)]
    public string[] NewAssignedUserName { get; set; } = [];

    public string NewWorkflowStatus { get; set; }
    
    public string PreviousWorkflowStatus { get; set; }
    
    public string TargetLanguageCode { get; set; }
}