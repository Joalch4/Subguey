namespace Subguey.Core;

public sealed class CreadorBeef : CreadorSandwich
{
    protected override ISandwich CrearSandwich(Tamano tamano) => new Beef(tamano);
}
