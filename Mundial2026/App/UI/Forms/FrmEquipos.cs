using Mundial2026.DAL;
using Mundial2026.Models;
using Mundial2026.UI.Controls;

namespace Mundial2026.UI.Forms;

/// <summary>
/// CRUD de Equipos.
/// Acceso: Administrador y Usuario Tradicional.
/// </summary>
public class FrmEquipos : Form
{
    // ── Controles ─────────────────────────────────────────────────────────
    private readonly PanelAcciones _panel;
    private readonly GridMundial   _grid;

    // ── Datos ─────────────────────────────────────────────────────────────
    private readonly EquipoDAL _dal = new();
    private List<Equipo> _equipos   = [];

    public FrmEquipos()
    {
        // Configuración del formulario
        Text            = "Gestión de Equipos";
        Size            = new Size(950, 580);
        StartPosition   = FormStartPosition.CenterParent;
        MinimumSize     = new Size(700, 400);
        BackColor       = Color.FromArgb(245, 247, 250);

        // Panel de acciones
        _panel = new PanelAcciones(mostrarBuscar: true);
        _panel.BtnNuevo.Click      += (_, _) => AbrirDetalle(null);
        _panel.BtnEditar.Click     += (_, _) => AbrirDetalle(ObtenerSeleccionado());
        _panel.BtnEliminar.Click   += (_, _) => Eliminar();
        _panel.BtnActualizar.Click += (_, _) => CargarDatos();
        _panel.TxtBuscar.TextChanged += (_, _) => Filtrar();

        // Grid
        _grid = new GridMundial();

        Controls.Add(_grid);
        Controls.Add(_panel);

        CargarDatos();
    }

    // ── Carga y visualización ─────────────────────────────────────────────

    private void CargarDatos()
    {
        try
        {
            _equipos = _dal.ListarTodos();
            MostrarEnGrid(_equipos);
        }
        catch (Exception ex)
        {
            MostrarError("cargar equipos", ex);
        }
    }

    private void MostrarEnGrid(List<Equipo> lista)
    {
        _grid.DataSource = lista.Select(e => new
        {
            ID             = e.IdEquipo,
            Nombre         = e.Nombre,
            País           = e.Pais,
            Confederación  = e.SiglasConfederacion,
            e.NombreConfederacion,
            ValorTotal     = $"€ {e.ValorTotalEquipo:N0}"
        }).ToList();

        // Ocultar columna ID (solo para uso interno)
        if (_grid.Columns.Contains("ID"))
            _grid.Columns["ID"]!.Visible = false;
    }

    private void Filtrar()
    {
        var texto = _panel.TxtBuscar.Text.ToLower();
        var filtrado = _equipos.Where(e =>
            e.Nombre.ToLower().Contains(texto) ||
            e.Pais.ToLower().Contains(texto)   ||
            e.SiglasConfederacion.ToLower().Contains(texto)).ToList();
        MostrarEnGrid(filtrado);
    }

    // ── Acciones CRUD ─────────────────────────────────────────────────────

    private void AbrirDetalle(Equipo? equipo)
    {
        using var frm = new FrmEquipoDetalle(equipo);
        if (frm.ShowDialog(this) == DialogResult.OK)
            CargarDatos();
    }

    private void Eliminar()
    {
        var equipo = ObtenerSeleccionado();
        if (equipo == null) return;

        var confirmacion = MessageBox.Show(
            $"¿Eliminar el equipo '{equipo.Nombre}'?\n\nEsta acción también eliminará sus jugadores y DT.",
            "Confirmar eliminación",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (confirmacion != DialogResult.Yes) return;

        try
        {
            _dal.Eliminar(equipo.IdEquipo);
            CargarDatos();
        }
        catch (Exception ex)
        {
            MostrarError("eliminar el equipo", ex);
        }
    }

    // ── Helpers ───────────────────────────────────────────────────────────

    private Equipo? ObtenerSeleccionado()
    {
        if (_grid.SelectedRows.Count == 0)
        {
            MessageBox.Show("Selecciona un equipo de la lista.", "Aviso",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return null;
        }

        int id = (int)_grid.SelectedRows[0].Cells["ID"].Value;
        return _equipos.FirstOrDefault(e => e.IdEquipo == id);
    }

    private static void MostrarError(string accion, Exception ex) =>
        MessageBox.Show($"Error al {accion}:\n{ex.Message}", "Error",
            MessageBoxButtons.OK, MessageBoxIcon.Error);
}
