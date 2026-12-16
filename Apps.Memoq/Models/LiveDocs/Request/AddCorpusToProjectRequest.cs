using Blackbird.Applications.Sdk.Common;

namespace Apps.Memoq.Models.LiveDocs.Request;

public class AddCorpusToProjectRequest
{
    [Display("Replace existing corpora", Description = "If enabled, all currently assigned corpora are removed. False by default")]
    public bool? ReplaceExisting { get; set; }
}