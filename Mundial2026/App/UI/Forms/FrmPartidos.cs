using Mundial2026.DAL;
using Mundial2026.Models;
using Mundial2026.UI.Controls;

namespace Mundial2026.UI.Forms;

/// <summary>
/// CRUD de Partidos de la fase de grupos.
/// Acceso: Administrador y Usuario Tradicional.
/// </summary>
public class FrmPartidos : Form
{
    private readonly PanelAcciones _panel;
    private readonly GridMundial   _grid;
    private readonly PartidoDAL    _dal  = new();
    private List<Partido>          _lista = [];

    public FrmPartidos()
    {
        Text          = "Gestión de Partidos – Fase de Grupos";
        Size          = new Size(1150, 580);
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
            MostrarError("cargar partidos", ex);
        }
    }

    private void MostrarEnGrid(List<Partido> lista)
    {
        _grid.DataSource = lista.Select(p => new
        {
            ID            = p.IdPartido,
            Fecha         = p.FechaHora.ToString("dd/MM/yyyy HH:mm"),
            Grupo         = $"Grupo {p.NombreGrupo}",
            Local         = p.NombreEquipoLocal,
            Resultado     = $"{p.GolesLocal} - {p.GolesVisitante}",
            Visitante     = p.NombreEquipoVisitante,
            Estadio       = p.NombreEstadio,
            Ciudad        = p.Ciudad,
            PaísAnfitrión = p.PaisAnfitrion
        }).ToList();

        if (_grid.Columns.Contains("ID"))
            _grid.Columns["ID"]!.Visible = false;
    }

    private void Filtrar()
    {
        var texto = _panel.TxtBuscar.Text.ToLower();
        var filtrado = _lista.Where(p =>
            p.NombreEquipoLocal.ToLower().Contains(texto)     ||
            p.NombreEquipoVisitante.ToLower().Contains(texto) ||
            p.NombreEstadio.ToLower().Contains(texto)         ||
            p.NombreGrupo.ToLower().Contains(texto)).ToList();
        MostrarEnGrid(filtrado);
    }

    private void AbrirDetalle(Partido? partido)
    {
        using var frm = new FrmPartidoDetalle(partido);
        if (frm.ShowDialog(this) == DialogResult.OK)
            CargarDatos();
    }

    private void Eliminar()
    {
        var p = ObtenerSeleccionado();
        if (p == null) return;

        if (MessageBox.Show(
            $"¿Eliminar el partido '{p.NombreEquipoLocal} vs {p.NombreEquipoVisitante}'?",
            "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

        try { _dal.Eliminar(p.IdPartido); CargarDatos(); }
        catch (Exception ex) { MostrarError("eliminar el partido", ex); }
    }

    private Partido? ObtenerSeleccionado()
    {
        if (_grid.SelectedRows.Count == 0)
        {
            MessageBox.Show("Selecciona un partido.", "Aviso",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return null;
        }
        int id = (int)_grid.SelectedRows[0].Cells["ID"].Value;
        return _lista.FirstOrDefault(p => p.IdPartido == id);
    }

    private static void MostrarError(string accion, Exception ex) =>
        MessageBox.Show($"Error al {accion}:\n{ex.Message}", "Error",
            MessageBoxButtons.OK, MessageBoxIcon.Error);
}
