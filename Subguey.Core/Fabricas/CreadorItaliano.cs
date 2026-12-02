namespace Subguey.Core;

public sealed class CreadorItaliano : CreadorSandwich
{
    protected override ISandwich CrearSandwich(Tamano tamano) => new Italiano(tamano);
}
