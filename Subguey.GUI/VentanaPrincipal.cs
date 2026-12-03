using System.Drawing;
using System.Windows.Forms;
using Subguey.Core;

namespace Subguey.GUI;

public sealed class VentanaPrincipal : Form
{
    private readonly RestauranteFacade restaurante = new();
    private readonly ComboBox proteina = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 235 };
    private readonly ComboBox tamano = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 235 };
    private readonly ComboBox adicional = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 235 };
    private readonly Button iniciar = CrearBoton("Iniciar sándwich", true);
    private readonly Button agregar = CrearBoton("Agregar adicional", true);
    private readonly Button confirmar = CrearBoton("Confirmar sándwich", true);
    private readonly Button cancelar = CrearBoton("Cancelar sándwich");
    private readonly Button finalizar = CrearBoton("Finalizar compra", true);
    private readonly Button nueva = CrearBoton("Nueva orden");
    private readonly TextBox actual = new() { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill, BackColor = Color.White, WordWrap = true };
    private readonly TextBox factura = new() { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Both, Dock = DockStyle.Fill, BackColor = Color.White, WordWrap = false, Font = new Font("Consolas", 10) };
    private readonly Label estado = new() { AutoSize = true, ForeColor = Color.FromArgb(40, 93, 63), Padding = new Padding(0, 4, 0, 4) };

    public VentanaPrincipal()
    {
        Text = "Subgüey | Punto de venta";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1080, 740);
        MinimumSize = new Size(880, 640);
        Font = new Font("Segoe UI", 10);
        BackColor = Color.FromArgb(245, 247, 245);
        AutoScaleMode = AutoScaleMode.Font;

        ConfigurarCombo(proteina, Enum.GetValues<TipoSandwich>());
        ConfigurarCombo(tamano, Enum.GetValues<Tamano>());
        ConfigurarCombo(adicional, Enum.GetValues<TipoAdicional>());

        var raiz = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3, Padding = new Padding(20) };
        raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 300));
        raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        Controls.Add(raiz);

        var encabezado = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(21, 91, 55), Margin = new Padding(0, 0, 0, 12) };
        encabezado.Controls.Add(new Label { Text = "SUBGÜEY  |  ARMÁ TU ORDEN", Dock = DockStyle.Fill, Padding = new Padding(18, 0, 0, 0), TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = Color.White });
        encabezado.Controls.Add(new Label { Text = "Integrantes: Jose Miguel Alfaro Chan · Jean Carlo Araya Martinez · Antonio Rojas Loaiza", Dock = DockStyle.Bottom, Height = 24, Padding = new Padding(18, 0, 0, 0), TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 9), ForeColor = Color.White });
        raiz.Controls.Add(encabezado, 0, 0); raiz.SetColumnSpan(encabezado, 2);

        var controles = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, BackColor = Color.White, Padding = new Padding(12, 8, 12, 8), Margin = new Padding(0, 0, 12, 0) };
        controles.Controls.Add(Titulo("1. Elegí el sándwich"));
        controles.Controls.Add(Etiqueta("Proteína")); controles.Controls.Add(proteina);
        controles.Controls.Add(Etiqueta("Tamaño")); controles.Controls.Add(tamano);
        controles.Controls.Add(iniciar);
        controles.Controls.Add(Titulo("2. Agregá adicionales"));
        controles.Controls.Add(Etiqueta("Se pueden repetir")); controles.Controls.Add(adicional);
        controles.Controls.Add(agregar);
        controles.Controls.Add(Titulo("3. Confirmá el producto"));
        controles.Controls.Add(confirmar); controles.Controls.Add(cancelar);
        raiz.Controls.Add(controles, 0, 1);

        var resumen = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, BackColor = Color.White, Padding = new Padding(15), Margin = new Padding(0) };
        resumen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        resumen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        resumen.RowStyles.Add(new RowStyle(SizeType.Absolute, 90));
        resumen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        resumen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        resumen.Controls.Add(Titulo("Sándwich en preparación"), 0, 0);
        resumen.Controls.Add(actual, 0, 1);
        resumen.Controls.Add(Titulo("Detalle de la orden"), 0, 2);
        resumen.Controls.Add(factura, 0, 3);
        raiz.Controls.Add(resumen, 1, 1);

        var pie = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, AutoScroll = true, Padding = new Padding(0, 8, 0, 0) };
        finalizar.Width = 175; nueva.Width = 135;
        pie.Controls.Add(finalizar); pie.Controls.Add(nueva); pie.Controls.Add(estado);
        raiz.Controls.Add(pie, 0, 2); raiz.SetColumnSpan(pie, 2);

        iniciar.Click += (_, _) => Ejecutar(() => restaurante.IniciarSandwich((TipoSandwich)proteina.SelectedItem!, (Tamano)tamano.SelectedItem!));
        agregar.Click += (_, _) => Ejecutar(() => restaurante.AgregarAdicional((TipoAdicional)adicional.SelectedItem!));
        confirmar.Click += (_, _) => Ejecutar(restaurante.ConfirmarSandwich);
        cancelar.Click += (_, _) => Ejecutar(restaurante.CancelarSandwich);
        finalizar.Click += (_, _) => Ejecutar(() => { restaurante.FinalizarCompra(); });
        nueva.Click += (_, _) =>
        {
            if (restaurante.TieneSandwichActual || restaurante.CantidadSandwiches > 0)
                if (MessageBox.Show(this, "¿Desea descartar la orden actual?", "Nueva orden", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            Ejecutar(restaurante.NuevaOrden);
        };
        ActualizarPantalla();
    }

    private static void ConfigurarCombo<T>(ComboBox combo, T[] valores) where T : struct, Enum
    {
        combo.FormattingEnabled = true;
        combo.Format += (_, e) => e.Value = e.ListItem switch
        {
            Tamano t => $"{(int)t} cm",
            TipoSandwich.Atun => "Atún",
            TipoAdicional.DobleProteina => "Doble proteína",
            _ => e.ListItem?.ToString() ?? ""
        };
        combo.DataSource = valores;
    }

    private static Label Etiqueta(string texto) => new() { Text = texto, AutoSize = true, Margin = new Padding(3, 3, 3, 1) };
    private static Label Titulo(string texto) => new() { Text = texto, AutoSize = true, Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.FromArgb(21, 91, 55), Margin = new Padding(3, 7, 3, 4) };
    private static Button CrearBoton(string texto, bool principal = false) => new()
    {
        Text = texto, Width = 235, Height = 34, FlatStyle = FlatStyle.Flat,
        BackColor = principal ? Color.FromArgb(21, 91, 55) : Color.White,
        ForeColor = principal ? Color.White : Color.FromArgb(21, 91, 55),
        Margin = new Padding(3, 3, 3, 2),
        UseVisualStyleBackColor = false
    };

    private void Ejecutar(Action accion)
    {
        try { accion(); }
        catch (InvalidOperationException ex) { MessageBox.Show(this, ex.Message, "Subgüey", MessageBoxButtons.OK, MessageBoxIcon.Information); }
        ActualizarPantalla();
    }

    private static void ActualizarColorBoton(Button boton, bool principal)
    {
        Color verde = Color.FromArgb(21, 91, 55);
        boton.BackColor = !boton.Enabled ? Color.FromArgb(230, 234, 230) : principal ? verde : Color.White;
        boton.ForeColor = !boton.Enabled ? SystemColors.GrayText : principal ? Color.White : verde;
        boton.FlatAppearance.BorderColor = boton.Enabled ? verde : Color.FromArgb(190, 198, 190);
    }

    private void ActualizarPantalla()
    {
        bool preparando = restaurante.TieneSandwichActual;
        bool abierta = !restaurante.CompraFinalizada;
        proteina.Enabled = tamano.Enabled = iniciar.Enabled = abierta && !preparando;
        adicional.Enabled = agregar.Enabled = confirmar.Enabled = cancelar.Enabled = abierta && preparando;
        finalizar.Enabled = abierta && !preparando && restaurante.CantidadSandwiches > 0;
        ActualizarColorBoton(iniciar, true);
        ActualizarColorBoton(agregar, true);
        ActualizarColorBoton(confirmar, true);
        ActualizarColorBoton(cancelar, false);
        ActualizarColorBoton(finalizar, true);
        ActualizarColorBoton(nueva, false);
        actual.Text = restaurante.ConsultarSandwichActual();
        actual.Select(0, 0);
        factura.Text = restaurante.ConsultarOrden();
        estado.Text = restaurante.CompraFinalizada ? "Compra finalizada" : $"{restaurante.CantidadSandwiches} sándwich(es) en la orden";
    }
}
