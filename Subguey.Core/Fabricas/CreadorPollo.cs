namespace Subguey.Core;

public sealed class CreadorPollo : CreadorSandwich
{
    protected override ISandwich CrearSandwich(Tamano tamano) => new Pollo(tamano);
}
