using System.Text.RegularExpressions;

namespace IntegraOne.Application.Validators;

public static class NitGuatemalaValidator
{
    // NIT Guatemala: dígitos con opcional guion antes del dígito verificador, o "CF" (consumidor final)
    // Ejemplos válidos: 548889-5, 5488895, CF
    private static readonly Regex NitRegex = new("^(CF|cf|[0-9]{3,}-?[0-9])$", RegexOptions.Compiled);

    public static bool IsValid(string nit)
        => NitRegex.IsMatch(nit);
}
