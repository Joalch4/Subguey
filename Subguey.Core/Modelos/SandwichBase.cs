namespace Subguey.Core;

public abstract class SandwichBase : ISandwich
{
    protected readonly Tamano tamano;
    protected readonly string nombre;
    protected readonly decimal precio15;
    protected readonly decimal precio30;

    protected SandwichBase(string nombre, Tamano tamano, decimal precio15, decimal precio30)
    {
        if (tamano is not (Tamano.Pequeño or Tamano.Grande))
            throw new ArgumentOutOfRangeException(nameof(tamano));
        this.nombre = nombre;
        this.tamano = tamano;
        this.precio15 = precio15;
        this.precio30 = precio30;
    }

    public Tamano ObtenerTamano() => tamano;
    public decimal ObtenerPrecio() => tamano == Tamano.Pequeño ? precio15 : precio30;
    public string ObtenerDescripcion() =>
        $"{nombre} de {(int)tamano} cm ({Dinero.Formatear(ObtenerPrecio())})";
}
