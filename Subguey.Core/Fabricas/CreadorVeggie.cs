namespace Subguey.Core;

public sealed class CreadorVeggie : CreadorSandwich
{
    protected override ISandwich CrearSandwich(Tamano tamano) => new Veggie(tamano);
}
