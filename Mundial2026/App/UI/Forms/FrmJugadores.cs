using Mundial2026.DAL;
using Mundial2026.Models;
using Mundial2026.UI.Controls;

namespace Mundial2026.UI.Forms;

/// <summary>
/// CRUD de Jugadores con filtro por equipo.
/// Acceso: Administrador y Usuario Tradicional.
/// </summary>
public class FrmJugadores : Form
{
    // ── Controles ─────────────────────────────────────────────────────────
    private readonly PanelAcciones _panel;
    private readonly GridMundial   _grid;
    private readonly ComboBox      _cboEquipo = new();
    private readonly Label         _lblEquipo = new();

    // ── Datos ─────────────────────────────────────────────────────────────
    private readonly JugadorDAL _dal = new();
    private List<Jugador> _jugadores = [];

    public FrmJugadores()
    {
        Text          = "Gestión de Jugadores";
        Size          = new Size(1100, 600);
        StartPosition = FormStartPosition.CenterParent;
        BackColor     = Color.FromArgb(245, 247, 250);

        _panel = new PanelAcciones(mostrarBuscar: true);
        _panel.BtnNuevo.Click      += (_, _) => AbrirDetalle(null);
        _panel.BtnEditar.Click     += (_, _) => AbrirDetalle(ObtenerSeleccionado());
        _panel.BtnEliminar.Click   += (_, _) => Eliminar();
        _panel.BtnActualizar.Click += (_, _) => CargarDatos();
        _panel.TxtBuscar.TextChanged += (_, _) => Filtrar();

        // ComboBox de equipo dentro del panel
        _lblEquipo.Text      = "Equipo:";
        _lblEquipo.ForeColor = Color.White;
        _lblEquipo.Font      = new Font("Segoe UI", 9.5f);
        _lblEquipo.AutoSize  = true;
        _lblEquipo.Location  = new Point(780, 17);

        _cboEquipo.Location      = new Point(840, 14);
        _cboEquipo.Width         = 200;
        _cboEquipo.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboEquipo.Font          = new Font("Segoe UI", 9.5f);
        _cboEquipo.SelectedIndexChanged += (_, _) => CargarDatos();

        _panel.Controls.AddRange(new Control[] { _lblEquipo, _cboEquipo });

        _grid = new GridMundial();

        Controls.Add(_grid);
        Controls.Add(_panel);

        CargarEquiposCombo();
        CargarDatos();
    }

    // ── Carga ─────────────────────────────────────────────────────────────

    private void CargarEquiposCombo()
    {
        _cboEquipo.Items.Add(new ItemCombo(0, "(Todos los equipos)"));
        foreach (var e in new EquipoDAL().ListarTodos())
            _cboEquipo.Items.Add(new ItemCombo(e.IdEquipo, e.Nombre));
        _cboEquipo.DisplayMember = "Nombre";
        _cboEquipo.SelectedIndex = 0;
    }

    private void CargarDatos()
    {
        try
        {
            var sel = (ItemCombo)_cboEquipo.SelectedItem!;
            _jugadores = sel.Id == 0
                ? _dal.ListarTodos()
                : _dal.ListarPorEquipo(sel.Id);
            MostrarEnGrid(_jugadores);
        }
        catch (Exception ex)
        {
            MostrarError("cargar jugadores", ex);
        }
    }

    private void MostrarEnGrid(List<Jugador> lista)
    {
        _grid.DataSource = lista.Select(j => new
        {
            ID           = j.IdJugador,
            Nombre       = j.Nombre,
            Equipo       = j.NombreEquipo,
            Posición     = j.Posicion,
            Edad         = j.Edad,
            Peso         = $"{j.Peso} kg",
            Estatura     = $"{j.Estatura} m",
            ValorMercado = $"€ {j.ValorMercado:N0}",
            Conf         = j.SiglasConf
        }).ToList();

        if (_grid.Columns.Contains("ID"))
            _grid.Columns["ID"]!.Visible = false;
    }

    private void Filtrar()
    {
        var texto = _panel.TxtBuscar.Text.ToLower();
        var filtrado = _jugadores.Where(j =>
            j.Nombre.ToLower().Contains(texto) ||
            j.NombreEquipo.ToLower().Contains(texto) ||
            j.Posicion.ToLower().Contains(texto)).ToList();
        MostrarEnGrid(filtrado);
    }

    // ── Acciones CRUD ─────────────────────────────────────────────────────

    private void AbrirDetalle(Jugador? jugador)
    {
        using var frm = new FrmJugadorDetalle(jugador);
        if (frm.ShowDialog(this) == DialogResult.OK)
            CargarDatos();
    }

    private void Eliminar()
    {
        var j = ObtenerSeleccionado();
        if (j == null) return;

        if (MessageBox.Show($"¿Eliminar al jugador '{j.Nombre}'?", "Confirmar",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

        try { _dal.Eliminar(j.IdJugador); CargarDatos(); }
        catch (Exception ex) { MostrarError("eliminar el jugador", ex); }
    }

    // ── Helpers ───────────────────────────────────────────────────────────

    private Jugador? ObtenerSeleccionado()
    {
        if (_grid.SelectedRows.Count == 0)
        {
            MessageBox.Show("Selecciona un jugador.", "Aviso",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return null;
        }
        int id = (int)_grid.SelectedRows[0].Cells["ID"].Value;
        return _jugadores.FirstOrDefault(j => j.IdJugador == id);
    }

    private static void MostrarError(string accion, Exception ex) =>
        MessageBox.Show($"Error al {accion}:\n{ex.Message}", "Error",
            MessageBoxButtons.OK, MessageBoxIcon.Error);

    // ── Clase auxiliar para ComboBox ──────────────────────────────────────
    private record ItemCombo(int Id, string Nombre)
    {
        public override string ToString() => Nombre;
    }
}
