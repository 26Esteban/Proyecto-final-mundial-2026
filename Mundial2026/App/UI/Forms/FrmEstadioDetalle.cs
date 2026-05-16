using Mundial2026.DAL;
using Mundial2026.Models;

namespace Mundial2026.UI.Forms;

/// <summary>
/// Formulario de alta / edición de un Estadio.
/// </summary>
public class FrmEstadioDetalle : Form
{
    private readonly TextBox        _txtNombre    = new();
    private readonly TextBox        _txtCapacidad = new();
    private readonly ComboBox       _cboCiudad    = new();
    private readonly Button         _btnGuardar   = new();
    private readonly Button         _btnCancelar  = new();

    private readonly Estadio?    _estadio;
    private readonly EstadioDAL  _dal = new();

    public FrmEstadioDetalle(Estadio? estadio)
    {
        _estadio = estadio;
        InicializarComponentes();
        CargarCiudades();
        if (_estadio != null) CargarDatos();
    }

    private void InicializarComponentes()
    {
        Text            = _estadio == null ? "Nuevo Estadio" : "Editar Estadio";
        Size            = new Size(420, 260);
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
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));

        // Nombre
        tabla.Controls.Add(Lbl("Nombre:"), 0, 0);
        _txtNombre.Dock = DockStyle.Fill;
        _txtNombre.Font = new Font("Segoe UI", 10);
        tabla.Controls.Add(_txtNombre, 1, 0);

        // Capacidad
        tabla.Controls.Add(Lbl("Capacidad:"), 0, 1);
        _txtCapacidad.Dock = DockStyle.Fill;
        _txtCapacidad.Font = new Font("Segoe UI", 10);
        tabla.Controls.Add(_txtCapacidad, 1, 1);

        // Ciudad
        tabla.Controls.Add(Lbl("Ciudad:"), 0, 2);
        _cboCiudad.Dock        = DockStyle.Fill;
        _cboCiudad.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboCiudad.Font        = new Font("Segoe UI", 10);
        tabla.Controls.Add(_cboCiudad, 1, 2);

        // Botones
        var pnlBotones = new FlowLayoutPanel
        {
            Dock          = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            BackColor     = Color.Transparent
        };
        EstiloBoton(_btnCancelar, "Cancelar",    Color.FromArgb(120, 130, 140));
        EstiloBoton(_btnGuardar,  "💾  Guardar", Color.FromArgb(39, 174, 96));
        _btnGuardar.Click  += BtnGuardar_Click;
        _btnCancelar.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        pnlBotones.Controls.AddRange(new Control[] { _btnCancelar, _btnGuardar });
        tabla.Controls.Add(pnlBotones, 1, 4);

        Controls.Add(tabla);
    }

    private void CargarCiudades()
    {
        foreach (var (id, nombre, pais) in _dal.ListarCiudades())
            _cboCiudad.Items.Add(new ItemCiudad(id, $"{nombre} ({pais})"));
        _cboCiudad.DisplayMember = "Display";
        if (_cboCiudad.Items.Count > 0) _cboCiudad.SelectedIndex = 0;
    }

    private void CargarDatos()
    {
        _txtNombre.Text    = _estadio!.Nombre;
        _txtCapacidad.Text = _estadio.Capacidad.ToString();
        for (int i = 0; i < _cboCiudad.Items.Count; i++)
        {
            if (((ItemCiudad)_cboCiudad.Items[i]!).Id == _estadio.IdCiudad)
            { _cboCiudad.SelectedIndex = i; break; }
        }
    }

    private void BtnGuardar_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_txtNombre.Text))
        { Aviso("El nombre es obligatorio."); return; }
        if (!int.TryParse(_txtCapacidad.Text, out int cap) || cap <= 0)
        { Aviso("La capacidad debe ser un número mayor a 0."); return; }
        if (_cboCiudad.SelectedItem == null)
        { Aviso("Selecciona una ciudad."); return; }

        var ciudad = (ItemCiudad)_cboCiudad.SelectedItem!;
        var estadio = new Estadio
        {
            IdEstadio = _estadio?.IdEstadio ?? 0,
            Nombre    = _txtNombre.Text.Trim(),
            Capacidad = cap,
            IdCiudad  = ciudad.Id
        };

        try
        {
            if (_estadio == null) _dal.Insertar(estadio);
            else                  _dal.Actualizar(estadio);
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

    private record ItemCiudad(int Id, string Display)
    {
        public override string ToString() => Display;
    }
}
