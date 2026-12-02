namespace Subguey.Core;

public sealed class Refresco : AdicionalDecorator
{
    public Refresco(ISandwich sandwich) : base(sandwich) { }

    private decimal CostoAdicional() => 1m;

    public override decimal ObtenerPrecio() =>
        sandwich.ObtenerPrecio() + CostoAdicional();

    public override string ObtenerDescripcion() =>
        sandwich.ObtenerDescripcion() + $" + Refresco ({Dinero.Formatear(CostoAdicional())})";
}
