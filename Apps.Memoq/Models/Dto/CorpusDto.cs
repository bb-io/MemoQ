using Blackbird.Applications.Sdk.Common;

namespace Apps.MemoQ.Models.Dto;

public class CorpusDto
{
    [Display("Corpus ID")]
    public string Guid { get; set; }

    [Display("Corpus name")]
    public string Name { get; set; }

    [Display("Corpus description")]
    public string Description { get; set; }

    [Display("Language codes")]
    public IEnumerable<string> LanguageCodes { get; set; }

    [Display("Client")]
    public string Client { get; set; }

    [Display("Domain")]
    public string Domain { get; set; }

    [Display("Subject")]
    public string Subject { get; set; }
    
    [Display("Project")]
    public string Project { get; set; }

    [Display("Corpus last modified")]
    public DateTime LastModified { get; set; }

    [Display("Corpus last used")]
    public DateTime LastUsed { get; set; }

    [Display("Is used in project")]
    public bool IsUsedInProject { get; set; }

    [Display("Is read only")]
    public bool Readonly { get; set; }

    public CorpusDto(MQS.LiveDocs.CorpusInfo c)
        : this(
            c.Guid,
            c.Name,
            c.Description,
            c.LanguageCodes,
            c.Client,
            c.Domain,
            c.Subject,
            c.Project,
            c.LastModified,
            c.LastUsed,
            c.IsUsedInProject,
            c.Readonly) { }

    public CorpusDto(MQS.ServerProject.CorpusInfo c)
        : this(
            c.Guid,
            c.Name,
            c.Description,
            c.LanguageCodes,
            c.Client,
            c.Domain,
            c.Subject,
            c.Project,
            c.LastModified,
            c.LastUsed,
            c.IsUsedInProject,
            c.Readonly) { }

    private CorpusDto(
        Guid guid,
        string name,
        string description,
        string[]? languageCodes,
        string client,
        string domain,
        string subject,
        string project,
        DateTime lastModified,
        DateTime lastUsed,
        bool isUsedInProject,
        bool isReadonly)
    {
        Guid = guid.ToString();
        Name = name;
        Description = description;
        LanguageCodes = languageCodes ?? [];
        Client = client;
        Domain = domain;
        Subject = subject;
        Project = project;
        LastModified = lastModified;
        LastUsed = lastUsed;
        IsUsedInProject = isUsedInProject;
        Readonly = isReadonly;
    }
}