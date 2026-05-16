using Mundial2026.DAL;
using Mundial2026.Models;
using Mundial2026.UI.Controls;

namespace Mundial2026.UI.Forms;

/// <summary>
/// CRUD de Estadios.
/// Acceso: Administrador y Usuario Tradicional.
/// </summary>
public class FrmEstadios : Form
{
    private readonly PanelAcciones _panel;
    private readonly GridMundial   _grid;
    private readonly EstadioDAL    _dal  = new();
    private List<Estadio>          _lista = [];

    public FrmEstadios()
    {
        Text          = "Gestión de Estadios";
        Size          = new Size(950, 560);
        StartPosition = FormStartPosition.CenterParent;
        BackColor     = Color.FromArgb(245, 247, 250);

        _panel = new PanelAcciones(mostrarBuscar: true);
        _panel.BtnNuevo.Click        += (_, _) => AbrirDetalle(null);
        _panel.BtnEditar.Click       += (_, _) => AbrirDetalle(ObtenerSeleccionado());
        _panel.BtnEliminar.Click     += (_, _) => Eliminar();
        _panel.BtnActualizar.Click   += (_, _) => CargarDatos();
        _panel.TxtBuscar.TextChanged += (_, _) => Filtrar();

        _grid = new GridMundial();

        Controls.Add(_grid);
        Controls.Add(_panel);

        CargarDatos();
    }

    private void CargarDatos()
    {
        try
        {
            _lista = _dal.ListarTodos();
            MostrarEnGrid(_lista);
        }
        catch (Exception ex)
        {
            MostrarError("cargar estadios", ex);
        }
    }

    private void MostrarEnGrid(List<Estadio> lista)
    {
        _grid.DataSource = lista.Select(e => new
        {
            ID            = e.IdEstadio,
            Nombre        = e.Nombre,
            Ciudad        = e.NombreCiudad,
            PaísAnfitrión = e.PaisAnfitrion,
            Capacidad     = $"{e.Capacidad:N0} espectadores"
        }).ToList();

        if (_grid.Columns.Contains("ID"))
            _grid.Columns["ID"]!.Visible = false;
    }

    private void Filtrar()
    {
        var texto = _panel.TxtBuscar.Text.ToLower();
        var filtrado = _lista.Where(e =>
            e.Nombre.ToLower().Contains(texto)        ||
            e.NombreCiudad.ToLower().Contains(texto)  ||
            e.PaisAnfitrion.ToLower().Contains(texto)).ToList();
        MostrarEnGrid(filtrado);
    }

    private void AbrirDetalle(Estadio? estadio)
    {
        using var frm = new FrmEstadioDetalle(estadio);
        if (frm.ShowDialog(this) == DialogResult.OK)
            CargarDatos();
    }

    private void Eliminar()
    {
        var e = ObtenerSeleccionado();
        if (e == null) return;

        if (MessageBox.Show($"¿Eliminar el estadio '{e.Nombre}'?", "Confirmar",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

        try { _dal.Eliminar(e.IdEstadio); CargarDatos(); }
        catch (Exception ex) { MostrarError("eliminar el estadio", ex); }
    }

    private Estadio? ObtenerSeleccionado()
    {
        if (_grid.SelectedRows.Count == 0)
        {
            MessageBox.Show("Selecciona un estadio.", "Aviso",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return null;
        }
        int id = (int)_grid.SelectedRows[0].Cells["ID"].Value;
        return _lista.FirstOrDefault(e => e.IdEstadio == id);
    }

    private static void MostrarError(string accion, Exception ex) =>
        MessageBox.Show($"Error al {accion}:\n{ex.Message}", "Error",
            MessageBoxButtons.OK, MessageBoxIcon.Error);
}
