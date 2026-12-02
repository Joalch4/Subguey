// Proyecto: Restaurante Subgüey
// Integrantes del grupo:
// Jose Miguel Alfaro Chan
// Jean Carlo Araya Martinez
// Antonio Rojas Loaiza

using System.Windows.Forms;

namespace Subguey.GUI;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new VentanaPrincipal());
    }
}
