namespace IntegraOne.Domain;

public class Company
{
    public int Id { get; set; }
    public string LegalName { get; set; } = string.Empty; // Nombre Fiscal
    public string? TradeName { get; set; } // Nombre comercial
    public string? FiscalName { get; set; } // Razón social registrada
    public string? Nit { get; set; } // NIT único empresa o persona (Guatemala)
    public bool NitPerBranchEnabled { get; set; } // Si cada sucursal puede tener NIT propio
    public bool IsIndividualPerson { get; set; } // Persona individual vs sociedad
    public string? Address { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Website { get; set; }
    public bool VatAffiliated { get; set; }

    public List<Branch> Branches { get; set; } = new();

    // Metadatos para sincronización híbrida
    public Guid? ExternalId { get; set; } // Id en nube/central
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsDirty { get; set; } // Cambios locales pendientes de sincronización
    public DateTime? LastSyncAt { get; set; }
}
