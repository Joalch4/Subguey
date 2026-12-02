namespace Subguey.Core;

// Selector de creadores: conserva la API sencilla usada por la fachada.
public static class FabricaSandwiches
{
    public static ISandwich Crear(TipoSandwich tipo, Tamano tamano)
    {
        CreadorSandwich creador = tipo switch
        {
            TipoSandwich.Pavo => new CreadorPavo(),
            TipoSandwich.Italiano => new CreadorItaliano(),
            TipoSandwich.Beef => new CreadorBeef(),
            TipoSandwich.Veggie => new CreadorVeggie(),
            TipoSandwich.Atun => new CreadorAtun(),
            TipoSandwich.Pollo => new CreadorPollo(),
            _ => throw new ArgumentOutOfRangeException(nameof(tipo))
        };
        return creador.Crear(tamano);
    }
}
