namespace Subguey.Core;

public sealed class Sopa : AdicionalDecorator
{
    public Sopa(ISandwich sandwich) : base(sandwich) { }

    private decimal CostoAdicional() => 4.2m;

    public override decimal ObtenerPrecio() =>
        sandwich.ObtenerPrecio() + CostoAdicional();

    public override string ObtenerDescripcion() =>
        sandwich.ObtenerDescripcion() + $" + Sopa ({Dinero.Formatear(CostoAdicional())})";
}
