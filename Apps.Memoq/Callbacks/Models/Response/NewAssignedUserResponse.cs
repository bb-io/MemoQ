using Blackbird.Applications.Sdk.Common;

namespace Apps.MemoQ.Callbacks.Models.Response;

public class NewAssignedUserResponse(string id, string name)
{
    [Display("New assigned user ID")]
    public string NewAssignedUserId { get; set; } = id;

    [Display("New assigned user name")]
    public string NewAssignedUserName { get; set; } = name;
}