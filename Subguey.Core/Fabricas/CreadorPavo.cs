namespace Subguey.Core;

public sealed class CreadorPavo : CreadorSandwich
{
    protected override ISandwich CrearSandwich(Tamano tamano) => new Pavo(tamano);
}
