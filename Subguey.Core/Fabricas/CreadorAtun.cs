namespace Subguey.Core;

public sealed class CreadorAtun : CreadorSandwich
{
    protected override ISandwich CrearSandwich(Tamano tamano) => new Atun(tamano);
}
