using Microsoft.Data.SqlClient;
using Mundial2026.DAL;
using Mundial2026.Helpers;
using Mundial2026.Models;

namespace Mundial2026.UI.Forms;

/// <summary>
/// Formulario de alta / edición de un Equipo.
/// </summary>
public class FrmEquipoDetalle : Form
{
    private readonly TextBox  _txtNombre  = new();
    private readonly TextBox  _txtPais    = new();
    private readonly ComboBox _cboConf    = new();
    private readonly Button   _btnGuardar = new();
    private readonly Button   _btnCancelar = new();

    private readonly Equipo?    _equipo;
    private readonly EquipoDAL  _dal = new();

    public FrmEquipoDetalle(Equipo? equipo)
    {
        _equipo = equipo;
        InicializarComponentes();
        CargarConfederaciones();
        if (_equipo != null) CargarDatos();
    }

    private void InicializarComponentes()
    {
        Text            = _equipo == null ? "Nuevo Equipo" : "Editar Equipo";
        Size            = new Size(420, 240);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition   = FormStartPosition.CenterParent;
        MaximizeBox     = false;
        BackColor       = Color.FromArgb(245, 247, 250);

        var tabla = new TableLayoutPanel
        {
            Dock        = DockStyle.Fill,
            ColumnCount = 2,
            RowCount    = 5,
            Padding     = new Padding(15),
            BackColor   = Color.Transparent
        };
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (int i = 0; i < 5; i++)
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));

        // Nombre
        tabla.Controls.Add(Lbl("Nombre:"), 0, 0);
        _txtNombre.Dock = DockStyle.Fill;
        _txtNombre.Font = new Font("Segoe UI", 10);
        tabla.Controls.Add(_txtNombre, 1, 0);

        // País
        tabla.Controls.Add(Lbl("País:"), 0, 1);
        _txtPais.Dock = DockStyle.Fill;
        _txtPais.Font = new Font("Segoe UI", 10);
        tabla.Controls.Add(_txtPais, 1, 1);

        // Confederación
        tabla.Controls.Add(Lbl("Confederación:"), 0, 2);
        _cboConf.Dock        = DockStyle.Fill;
        _cboConf.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboConf.Font        = new Font("Segoe UI", 10);
        tabla.Controls.Add(_cboConf, 1, 2);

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
        tabla.Controls.Add(pnlBotones, 1, 4);

        Controls.Add(tabla);
    }

    private void CargarConfederaciones()
    {
        try
        {
            const string sql = "SELECT id_confederacion, nombre, siglas FROM Confederacion ORDER BY siglas";
            using var conn   = ConexionDB.ObtenerConexion();
            using var cmd    = new SqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                _cboConf.Items.Add(new Confederacion
                {
                    IdConfederacion = reader.GetInt32(0),
                    Nombre          = reader.GetString(1),
                    Siglas          = reader.GetString(2)
                });
            if (_cboConf.Items.Count > 0) _cboConf.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error cargando confederaciones:\n{ex.Message}");
        }
    }

    private void CargarDatos()
    {
        _txtNombre.Text = _equipo!.Nombre;
        _txtPais.Text   = _equipo.Pais;
        for (int i = 0; i < _cboConf.Items.Count; i++)
        {
            if (((Confederacion)_cboConf.Items[i]!).IdConfederacion == _equipo.IdConfederacion)
            { _cboConf.SelectedIndex = i; break; }
        }
    }

    private void BtnGuardar_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_txtNombre.Text))
        { Aviso("El nombre es obligatorio."); return; }
        if (string.IsNullOrWhiteSpace(_txtPais.Text))
        { Aviso("El país es obligatorio."); return; }

        var conf = (Confederacion)_cboConf.SelectedItem!;
        var equipo = new Equipo
        {
            IdEquipo        = _equipo?.IdEquipo ?? 0,
            Nombre          = _txtNombre.Text.Trim(),
            Pais            = _txtPais.Text.Trim(),
            IdConfederacion = conf.IdConfederacion
        };

        try
        {
            if (_equipo == null) _dal.Insertar(equipo);
            else                 _dal.Actualizar(equipo);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al guardar:\n{ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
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
}
