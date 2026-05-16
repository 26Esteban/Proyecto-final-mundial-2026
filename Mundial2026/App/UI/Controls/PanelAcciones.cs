namespace Mundial2026.UI.Controls;

/// <summary>
/// Panel superior estándar con botones de acción CRUD y buscador.
/// Úsalo en todos los formularios de gestión.
/// </summary>
public class PanelAcciones : Panel
{
    // ── Controles públicos ────────────────────────────────────────────────
    public Button  BtnNuevo      { get; } = new();
    public Button  BtnEditar     { get; } = new();
    public Button  BtnEliminar   { get; } = new();
    public Button  BtnActualizar { get; } = new();
    public TextBox TxtBuscar     { get; } = new();
    public Label   LblBuscar     { get; } = new();

    public PanelAcciones(bool mostrarBuscar = true)
    {
        Dock      = DockStyle.Top;
        Height    = 56;
        BackColor = Color.FromArgb(15, 40, 80);
        Padding   = new Padding(10, 10, 10, 10);

        ConfigurarBoton(BtnNuevo,      "➕  Nuevo",      Color.FromArgb(39, 174, 96),  0);
        ConfigurarBoton(BtnEditar,     "✏  Editar",      Color.FromArgb(41, 128, 185), 1);
        ConfigurarBoton(BtnEliminar,   "🗑  Eliminar",   Color.FromArgb(192, 57, 43),  2);
        ConfigurarBoton(BtnActualizar, "🔄  Actualizar", Color.FromArgb(100, 110, 120),3);

        if (mostrarBuscar)
        {
            LblBuscar = new Label
            {
                Text      = "🔍  Buscar:",
                ForeColor = Color.White,
                Font      = new Font("Segoe UI", 9.5f),
                AutoSize  = true,
                Location  = new Point(460, 17)
            };
            TxtBuscar = new TextBox
            {
                Location  = new Point(545, 14),
                Width     = 220,
                Font      = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle
            };
            Controls.AddRange(new Control[] { LblBuscar, TxtBuscar });
        }

        Controls.AddRange(new Control[] { BtnNuevo, BtnEditar, BtnEliminar, BtnActualizar });
    }

    private static void ConfigurarBoton(Button btn, string texto, Color color, int posicion)
    {
        btn.Text      = texto;
        btn.Location  = new Point(10 + posicion * 115, 12);
        btn.Size      = new Size(110, 32);
        btn.BackColor = color;
        btn.ForeColor = Color.White;
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.Font      = new Font("Segoe UI", 9f, FontStyle.Bold);
        btn.Cursor    = Cursors.Hand;
        btn.TextAlign = ContentAlignment.MiddleCenter;
    }
}
