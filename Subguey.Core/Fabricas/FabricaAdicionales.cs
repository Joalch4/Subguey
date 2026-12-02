namespace Subguey.Core;

// Simple Factory: centraliza la creación de cada decorador.
public static class FabricaAdicionales
{
    public static ISandwich Crear(TipoAdicional tipo, ISandwich sandwich)
    {
        ArgumentNullException.ThrowIfNull(sandwich);
        return tipo switch
        {
            TipoAdicional.Aguacate => new Aguacate(sandwich),
            TipoAdicional.DobleProteina => new DobleProteina(sandwich),
            TipoAdicional.Hongos => new Hongos(sandwich),
            TipoAdicional.Refresco => new Refresco(sandwich),
            TipoAdicional.Sopa => new Sopa(sandwich),
            TipoAdicional.Postre => new Postre(sandwich),
            _ => throw new ArgumentOutOfRangeException(nameof(tipo))
        };
    }
}
