namespace Subguey.Core;

public sealed class Postre : AdicionalDecorator
{
    public Postre(ISandwich sandwich) : base(sandwich) { }

    private decimal CostoAdicional() => 3.5m;

    public override decimal ObtenerPrecio() =>
        sandwich.ObtenerPrecio() + CostoAdicional();

    public override string ObtenerDescripcion() =>
        sandwich.ObtenerDescripcion() + $" + Postre ({Dinero.Formatear(CostoAdicional())})";
}
