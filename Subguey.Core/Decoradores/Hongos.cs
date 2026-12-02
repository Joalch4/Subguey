namespace Subguey.Core;

public sealed class Hongos : AdicionalDecorator
{
    public Hongos(ISandwich sandwich) : base(sandwich) { }

    private decimal CostoAdicional() => ObtenerTamano() == Tamano.Pequeño ? 0.85m : 1.45m;

    public override decimal ObtenerPrecio() =>
        sandwich.ObtenerPrecio() + CostoAdicional();

    public override string ObtenerDescripcion() =>
        sandwich.ObtenerDescripcion() + $" + Hongos ({Dinero.Formatear(CostoAdicional())})";
}
