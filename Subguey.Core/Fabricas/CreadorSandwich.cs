namespace Subguey.Core;

// Factory Method (GoF): las subclases deciden qué producto concreto instanciar.
public abstract class CreadorSandwich
{
    public ISandwich Crear(Tamano tamano)
    {
        if (tamano is not (Tamano.Pequeño or Tamano.Grande))
            throw new ArgumentOutOfRangeException(nameof(tamano));
        return CrearSandwich(tamano);
    }

    protected abstract ISandwich CrearSandwich(Tamano tamano);
}
