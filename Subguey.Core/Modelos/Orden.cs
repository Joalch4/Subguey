using System.Text;

namespace Subguey.Core;

public sealed class Orden
{
    private readonly List<ISandwich> sandwiches = new();
    public int Cantidad => sandwiches.Count;

    public void AgregarSandwich(ISandwich sandwich)
    {
        ArgumentNullException.ThrowIfNull(sandwich);
        sandwiches.Add(sandwich);
    }

    public decimal ObtenerTotal() => sandwiches.Sum(s => s.ObtenerPrecio());

    public string ObtenerDetalle()
    {
        const string separador = "==================================================";
        var detalle = new StringBuilder();
        detalle.AppendLine(separador);
        foreach (ISandwich sandwich in sandwiches)
        {
            detalle.AppendLine($"{sandwich.ObtenerDescripcion()} PRECIO {Dinero.Formatear(sandwich.ObtenerPrecio())}");
        }
        detalle.AppendLine(separador);
        detalle.Append($"TOTAL {Dinero.Formatear(ObtenerTotal())}");
        return detalle.ToString();
    }

    public void LimpiarOrden() => sandwiches.Clear();
}
