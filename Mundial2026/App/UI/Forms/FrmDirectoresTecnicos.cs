using Mundial2026.DAL;
using Mundial2026.Models;
using Mundial2026.UI.Controls;

namespace Mundial2026.UI.Forms;

/// <summary>
/// CRUD de Directores Técnicos.
/// Acceso: Administrador y Usuario Tradicional.
/// </summary>
public class FrmDirectoresTecnicos : Form
{
    private readonly PanelAcciones      _panel;
    private readonly GridMundial        _grid;
    private readonly DirectorTecnicoDAL _dal = new();
    private List<DirectorTecnico>       _lista = [];

    public FrmDirectoresTecnicos()
    {
        Text          = "Gestión de Directores Técnicos";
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
            MostrarError("cargar directores técnicos", ex);
        }
    }

    private void MostrarEnGrid(List<DirectorTecnico> lista)
    {
        _grid.DataSource = lista.Select(dt => new
        {
            ID           = dt.IdDt,
            Nombre       = dt.Nombre,
            Equipo       = dt.NombreEquipo,
            Nacionalidad = dt.Nacionalidad,
            FechaNac     = dt.FechaNacimiento.ToString("dd/MM/yyyy"),
            Edad         = dt.Edad
        }).ToList();

        if (_grid.Columns.Contains("ID"))
            _grid.Columns["ID"]!.Visible = false;
    }

    private void Filtrar()
    {
        var texto = _panel.TxtBuscar.Text.ToLower();
        var filtrado = _lista.Where(dt =>
            dt.Nombre.ToLower().Contains(texto)       ||
            dt.NombreEquipo.ToLower().Contains(texto) ||
            dt.Nacionalidad.ToLower().Contains(texto)).ToList();
        MostrarEnGrid(filtrado);
    }

    private void AbrirDetalle(DirectorTecnico? dt)
    {
        using var frm = new FrmDirectorTecnicoDetalle(dt);
        if (frm.ShowDialog(this) == DialogResult.OK)
            CargarDatos();
    }

    private void Eliminar()
    {
        var dt = ObtenerSeleccionado();
        if (dt == null) return;

        if (MessageBox.Show($"¿Eliminar al DT '{dt.Nombre}' del equipo '{dt.NombreEquipo}'?",
            "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

        try { _dal.Eliminar(dt.IdDt); CargarDatos(); }
        catch (Exception ex) { MostrarError("eliminar el director técnico", ex); }
    }

    private DirectorTecnico? ObtenerSeleccionado()
    {
        if (_grid.SelectedRows.Count == 0)
        {
            MessageBox.Show("Selecciona un director técnico.", "Aviso",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return null;
        }
        int id = (int)_grid.SelectedRows[0].Cells["ID"].Value;
        return _lista.FirstOrDefault(dt => dt.IdDt == id);
    }

    private static void MostrarError(string accion, Exception ex) =>
        MessageBox.Show($"Error al {accion}:\n{ex.Message}", "Error",
            MessageBoxButtons.OK, MessageBoxIcon.Error);
}
