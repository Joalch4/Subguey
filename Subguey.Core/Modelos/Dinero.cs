using System.Globalization;

namespace Subguey.Core;

// Formato del enunciado: punto decimal y sin ceros finales innecesarios.
internal static class Dinero
{
    internal static string Formatear(decimal valor) =>
        "$" + valor.ToString("0.##", CultureInfo.InvariantCulture);
}
