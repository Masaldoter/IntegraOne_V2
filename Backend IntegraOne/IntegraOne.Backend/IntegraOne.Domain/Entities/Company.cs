namespace IntegraOne.Domain;

public class Company
{
    public int Id { get; set; }
    public string LegalName { get; set; } = string.Empty;
    public string? TradeName { get; set; }
    public string? Nit { get; set; }
    public bool VatAffiliated { get; set; }
}
