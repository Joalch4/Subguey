namespace Subguey.Core;

public sealed class DobleProteina : AdicionalDecorator
{
    public DobleProteina(ISandwich sandwich) : base(sandwich) { }

    private decimal CostoAdicional() => ObtenerTamano() == Tamano.Pequeño ? 4.5m : 8m;

    public override decimal ObtenerPrecio() =>
        sandwich.ObtenerPrecio() + CostoAdicional();

    public override string ObtenerDescripcion() =>
        sandwich.ObtenerDescripcion() + $" + Doble Proteína ({Dinero.Formatear(CostoAdicional())})";
}
