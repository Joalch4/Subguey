namespace Subguey.Core;

// Decorator: ES un ISandwich y TIENE un ISandwich.
public abstract class AdicionalDecorator : ISandwich
{
    protected readonly ISandwich sandwich;

    protected AdicionalDecorator(ISandwich sandwich)
    {
        this.sandwich = sandwich ?? throw new ArgumentNullException(nameof(sandwich));
    }

    public Tamano ObtenerTamano() => sandwich.ObtenerTamano();
    public abstract string ObtenerDescripcion();
    public abstract decimal ObtenerPrecio();
}
