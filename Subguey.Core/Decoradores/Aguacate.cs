namespace Subguey.Core;

public sealed class Aguacate : AdicionalDecorator
{
    public Aguacate(ISandwich sandwich) : base(sandwich) { }

    private decimal CostoAdicional() => ObtenerTamano() == Tamano.Pequeño ? 1.5m : 2.5m;

    public override decimal ObtenerPrecio() =>
        sandwich.ObtenerPrecio() + CostoAdicional();

    public override string ObtenerDescripcion() =>
        sandwich.ObtenerDescripcion() + $" + Aguacate ({Dinero.Formatear(CostoAdicional())})";
}
