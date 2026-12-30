using Core.Enums;

namespace Core.Entities;

public class ApiCredential
{
    public Guid Id { get; set; }
    public GenerationStep Role { get; set; }
    public string ProviderKey { get; set; } = "";
    public string EncryptedSecret { get; set; } = "";
    public string KeyHint { get; set; } = "";
    public CredentialTestStatus TestStatus { get; set; } = CredentialTestStatus.Untested;
    public DateTime? LastTestedAt { get; set; }
    public DateTime UpdatedAt { get; set; }  = DateTime.UtcNow;
}