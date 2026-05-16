using Microsoft.Data.SqlClient;
using Mundial2026.DAL;
using Mundial2026.Helpers;
using Mundial2026.Models;

namespace Mundial2026.UI.Forms;

/// <summary>
/// Formulario de alta / edición de un Partido.
/// </summary>
public class FrmPartidoDetalle : Form
{
    // ── Controles ─────────────────────────────────────────────────────────
    private readonly DateTimePicker _dtpFecha      = new();
    private readonly ComboBox       _cboEstadio    = new();
    private readonly ComboBox       _cboGrupo      = new();
    private readonly ComboBox       _cboLocal      = new();
    private readonly ComboBox       _cboVisitante  = new();
    private readonly NumericUpDown  _nudGolesLocal = new();
    private readonly NumericUpDown  _nudGolesVis   = new();
    private readonly Button         _btnGuardar    = new();
    private readonly Button         _btnCancelar   = new();

    // ── Datos ─────────────────────────────────────────────────────────────
    private readonly Partido?    _partido;
    private readonly PartidoDAL  _dal = new();

    public FrmPartidoDetalle(Partido? partido)
    {
        _partido = partido;
        InicializarComponentes();
        CargarCombos();
        if (_partido != null) CargarDatos();
    }

    private void InicializarComponentes()
    {
        Text            = _partido == null ? "Nuevo Partido" : "Editar Partido";
        Size            = new Size(460, 400);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition   = FormStartPosition.CenterParent;
        MaximizeBox     = false;
        BackColor       = Color.FromArgb(245, 247, 250);

        var tabla = new TableLayoutPanel
        {
            Dock        = DockStyle.Fill,
            ColumnCount = 2,
            RowCount    = 9,
            Padding     = new Padding(15),
            BackColor   = Color.Transparent
        };
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (int i = 0; i < 9; i++)
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));

        int fila = 0;

        // Fecha y hora
        tabla.Controls.Add(Lbl("Fecha y hora:"), 0, fila);
        _dtpFecha.Dock         = DockStyle.Fill;
        _dtpFecha.Format       = DateTimePickerFormat.Custom;
        _dtpFecha.CustomFormat = "dd/MM/yyyy HH:mm";
        _dtpFecha.ShowUpDown   = true;
        _dtpFecha.Font         = new Font("Segoe UI", 9.5f);
        tabla.Controls.Add(_dtpFecha, 1, fila++);

        // Estadio
        tabla.Controls.Add(Lbl("Estadio:"), 0, fila);
        ConfigCbo(_cboEstadio);
        tabla.Controls.Add(_cboEstadio, 1, fila++);

        // Grupo
        tabla.Controls.Add(Lbl("Grupo:"), 0, fila);
        ConfigCbo(_cboGrupo);
        tabla.Controls.Add(_cboGrupo, 1, fila++);

        // Equipo local
        tabla.Controls.Add(Lbl("Equipo local:"), 0, fila);
        ConfigCbo(_cboLocal);
        tabla.Controls.Add(_cboLocal, 1, fila++);

        // Goles local
        tabla.Controls.Add(Lbl("Goles local:"), 0, fila);
        ConfigNud(_nudGolesLocal);
        tabla.Controls.Add(_nudGolesLocal, 1, fila++);

        // Equipo visitante
        tabla.Controls.Add(Lbl("Equipo visitante:"), 0, fila);
        ConfigCbo(_cboVisitante);
        tabla.Controls.Add(_cboVisitante, 1, fila++);

        // Goles visitante
        tabla.Controls.Add(Lbl("Goles visitante:"), 0, fila);
        ConfigNud(_nudGolesVis);
        tabla.Controls.Add(_nudGolesVis, 1, fila++);

        // Botones
        var pnlBotones = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft,
            BackColor = Color.Transparent
        };
        EstiloBoton(_btnCancelar, "Cancelar",    Color.FromArgb(120, 130, 140));
        EstiloBoton(_btnGuardar,  "💾  Guardar", Color.FromArgb(39, 174, 96));
        _btnGuardar.Click  += BtnGuardar_Click;
        _btnCancelar.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        pnlBotones.Controls.AddRange(new Control[] { _btnCancelar, _btnGuardar });
        tabla.Controls.Add(pnlBotones, 1, fila);

        Controls.Add(tabla);
    }

    private void CargarCombos()
    {
        try
        {
            using var conn = ConexionDB.ObtenerConexion();

            // Estadios
            using (var cmd = new SqlCommand(
                "SELECT id_estadio, nombre FROM Estadio ORDER BY nombre", conn))
            using (var r = cmd.ExecuteReader())
                while (r.Read())
                    _cboEstadio.Items.Add(new Item(r.GetInt32(0), r.GetString(1)));

            // Grupos
            using (var cmd = new SqlCommand(
                "SELECT id_grupo, nombre_grupo FROM Grupo ORDER BY nombre_grupo", conn))
            using (var r = cmd.ExecuteReader())
                while (r.Read())
                    _cboGrupo.Items.Add(new Item(r.GetInt32(0), $"Grupo {r.GetString(1)}"));

            // Equipos
            var equipos = new EquipoDAL().ListarTodos();
            foreach (var e in equipos)
            {
                _cboLocal.Items.Add(new Item(e.IdEquipo, e.Nombre));
                _cboVisitante.Items.Add(new Item(e.IdEquipo, e.Nombre));
            }

            if (_cboEstadio.Items.Count > 0)   _cboEstadio.SelectedIndex   = 0;
            if (_cboGrupo.Items.Count > 0)      _cboGrupo.SelectedIndex     = 0;
            if (_cboLocal.Items.Count > 0)      _cboLocal.SelectedIndex     = 0;
            if (_cboVisitante.Items.Count > 1)  _cboVisitante.SelectedIndex = 1;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error cargando datos:\n{ex.Message}");
        }
    }

    private void CargarDatos()
    {
        _dtpFecha.Value = _partido!.FechaHora;
        _nudGolesLocal.Value = _partido.GolesLocal;
        _nudGolesVis.Value   = _partido.GolesVisitante;
        SeleccionarItem(_cboEstadio,   _partido.IdEstadio);
        SeleccionarItem(_cboGrupo,     _partido.IdGrupo);
        SeleccionarItem(_cboLocal,     _partido.IdEquipoLocal);
        SeleccionarItem(_cboVisitante, _partido.IdEquipoVisitante);
    }

    private void BtnGuardar_Click(object? sender, EventArgs e)
    {
        if (_cboEstadio.SelectedItem == null || _cboGrupo.SelectedItem == null ||
            _cboLocal.SelectedItem == null   || _cboVisitante.SelectedItem == null)
        { Aviso("Completa todos los campos."); return; }

        var local     = (Item)_cboLocal.SelectedItem!;
        var visitante = (Item)_cboVisitante.SelectedItem!;

        if (local.Id == visitante.Id)
        { Aviso("El equipo local y visitante no pueden ser el mismo."); return; }

        var partido = new Partido
        {
            IdPartido          = _partido?.IdPartido ?? 0,
            FechaHora          = _dtpFecha.Value,
            IdEstadio          = ((Item)_cboEstadio.SelectedItem!).Id,
            IdGrupo            = ((Item)_cboGrupo.SelectedItem!).Id,
            IdEquipoLocal      = local.Id,
            IdEquipoVisitante  = visitante.Id,
            GolesLocal         = (int)_nudGolesLocal.Value,
            GolesVisitante     = (int)_nudGolesVis.Value
        };

        try
        {
            if (_partido == null) _dal.Insertar(partido);
            else                  _dal.Actualizar(partido);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al guardar:\n{ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ── Helpers de UI ─────────────────────────────────────────────────────

    private static void ConfigCbo(ComboBox cbo)
    {
        cbo.Dock         = DockStyle.Fill;
        cbo.DropDownStyle = ComboBoxStyle.DropDownList;
        cbo.Font         = new Font("Segoe UI", 9.5f);
        cbo.DisplayMember = "Nombre";
    }

    private static void ConfigNud(NumericUpDown nud)
    {
        nud.Dock    = DockStyle.Fill;
        nud.Minimum = 0;
        nud.Maximum = 30;
        nud.Font    = new Font("Segoe UI", 10);
    }

    private static void SeleccionarItem(ComboBox cbo, int id)
    {
        for (int i = 0; i < cbo.Items.Count; i++)
            if (((Item)cbo.Items[i]!).Id == id) { cbo.SelectedIndex = i; return; }
    }

    private static Label Lbl(string texto) => new()
    {
        Text = texto, Font = new Font("Segoe UI", 9.5f),
        Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight,
        Padding = new Padding(0, 0, 8, 0)
    };

    private static void EstiloBoton(Button btn, string texto, Color color)
    {
        btn.Text = texto; btn.Size = new Size(110, 32);
        btn.BackColor = color; btn.ForeColor = Color.White;
        btn.FlatStyle = FlatStyle.Flat; btn.FlatAppearance.BorderSize = 0;
        btn.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        btn.Cursor = Cursors.Hand; btn.Margin = new Padding(5, 0, 0, 0);
    }

    private static void Aviso(string msg) =>
        MessageBox.Show(msg, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private record Item(int Id, string Nombre)
    {
        public override string ToString() => Nombre;
    }
}
