namespace Subguey.Core;

// Facade: la consola y la GUI solo necesitan conocer esta API y los enums.
public sealed class RestauranteFacade
{
    private readonly Orden orden = new();
    private ISandwich? sandwichActual;
    public bool TieneSandwichActual => sandwichActual is not null;
    public bool CompraFinalizada { get; private set; }
    public int CantidadSandwiches => orden.Cantidad;

    private void VerificarCompraAbierta()
    {
        if (CompraFinalizada)
            throw new InvalidOperationException("La compra ya finalizó. Inicie una nueva orden.");
    }

    private ISandwich ObtenerActual() => sandwichActual ??
        throw new InvalidOperationException("Primero inicie un sándwich.");

    public void IniciarSandwich(TipoSandwich tipo, Tamano tamano)
    {
        VerificarCompraAbierta();
        if (TieneSandwichActual)
            throw new InvalidOperationException("Confirme o cancele el sándwich actual primero.");
        sandwichActual = FabricaSandwiches.Crear(tipo, tamano);
    }

    public void AgregarAdicional(TipoAdicional tipo)
    {
        VerificarCompraAbierta();
        sandwichActual = FabricaAdicionales.Crear(tipo, ObtenerActual());
    }

    public void ConfirmarSandwich()
    {
        VerificarCompraAbierta();
        orden.AgregarSandwich(ObtenerActual());
        sandwichActual = null;
    }

    public void CancelarSandwich()
    {
        VerificarCompraAbierta();
        _ = ObtenerActual();
        sandwichActual = null;
    }

    public string ConsultarSandwichActual() => sandwichActual is null
        ? "No hay un sándwich en preparación."
        : $"{sandwichActual.ObtenerDescripcion()} PRECIO {Dinero.Formatear(sandwichActual.ObtenerPrecio())}";

    public string ConsultarOrden() => orden.ObtenerDetalle();

    public string FinalizarCompra()
    {
        VerificarCompraAbierta();
        if (TieneSandwichActual)
            throw new InvalidOperationException("Confirme o cancele el sándwich actual primero.");
        if (orden.Cantidad == 0)
            throw new InvalidOperationException("Agregue al menos un sándwich a la orden.");
        CompraFinalizada = true;
        return orden.ObtenerDetalle();
    }

    public void NuevaOrden()
    {
        orden.LimpiarOrden();
        sandwichActual = null;
        CompraFinalizada = false;
    }
}
