namespace Subguey.Core;

// Component: contrato compartido por el producto base y todos sus decoradores.
public interface ISandwich
{
    string ObtenerDescripcion();
    decimal ObtenerPrecio();
    Tamano ObtenerTamano();
}
