namespace IntegraOne.Domain;

public class Branch
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Nit { get; set; } // Puede ser distinto al de la compañía si está habilitado
    public string? Address { get; set; }

    // Metadatos para sincronización híbrida
    public Guid? ExternalId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsDirty { get; set; }
    public DateTime? LastSyncAt { get; set; }
}
