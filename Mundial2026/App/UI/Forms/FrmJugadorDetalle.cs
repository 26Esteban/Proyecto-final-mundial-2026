using Mundial2026.DAL;
using Mundial2026.Models;

namespace Mundial2026.UI.Forms;

/// <summary>
/// Formulario de alta / edición de un Jugador.
/// </summary>
public class FrmJugadorDetalle : Form
{
    private readonly TextBox        _txtNombre    = new();
    private readonly DateTimePicker _dtpFnac      = new();
    private readonly ComboBox       _cboPosicion  = new();
    private readonly TextBox        _txtPeso      = new();
    private readonly TextBox        _txtEstatura  = new();
    private readonly TextBox        _txtValor     = new();
    private readonly ComboBox       _cboEquipo    = new();
    private readonly Button         _btnGuardar   = new();
    private readonly Button         _btnCancelar  = new();

    private readonly Jugador?    _jugador;
    private readonly JugadorDAL  _dal = new();

    public FrmJugadorDetalle(Jugador? jugador)
    {
        _jugador = jugador;
        InicializarComponentes();
        CargarEquipos();
        if (_jugador != null) CargarDatos();
    }

    private void InicializarComponentes()
    {
        Text            = _jugador == null ? "Nuevo Jugador" : "Editar Jugador";
        Size            = new Size(450, 420);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition   = FormStartPosition.CenterParent;
        MaximizeBox     = false;
        BackColor       = Color.FromArgb(245, 247, 250);

        var tabla = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 9,
            Padding = new Padding(15), BackColor = Color.Transparent
        };
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (int i = 0; i < 9; i++)
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));

        int fila = 0;

        // Nombre
        tabla.Controls.Add(Lbl("Nombre:"), 0, fila);
        _txtNombre.Dock = DockStyle.Fill; _txtNombre.Font = new Font("Segoe UI", 10);
        tabla.Controls.Add(_txtNombre, 1, fila++);

        // Fecha nacimiento
        tabla.Controls.Add(Lbl("Fecha nacimiento:"), 0, fila);
        _dtpFnac.Dock = DockStyle.Fill; _dtpFnac.Format = DateTimePickerFormat.Short;
        _dtpFnac.Font = new Font("Segoe UI", 10);
        tabla.Controls.Add(_dtpFnac, 1, fila++);

        // Posición
        tabla.Controls.Add(Lbl("Posición:"), 0, fila);
        _cboPosicion.Dock = DockStyle.Fill; _cboPosicion.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboPosicion.Font = new Font("Segoe UI", 10);
        _cboPosicion.Items.AddRange(new object[] { "Portero", "Defensa", "Centrocampista", "Delantero" });
        _cboPosicion.SelectedIndex = 0;
        tabla.Controls.Add(_cboPosicion, 1, fila++);

        // Peso
        tabla.Controls.Add(Lbl("Peso (kg):"), 0, fila);
        _txtPeso.Dock = DockStyle.Fill; _txtPeso.Font = new Font("Segoe UI", 10);
        tabla.Controls.Add(_txtPeso, 1, fila++);

        // Estatura
        tabla.Controls.Add(Lbl("Estatura (m):"), 0, fila);
        _txtEstatura.Dock = DockStyle.Fill; _txtEstatura.Font = new Font("Segoe UI", 10);
        tabla.Controls.Add(_txtEstatura, 1, fila++);

        // Valor mercado
        tabla.Controls.Add(Lbl("Valor mercado €:"), 0, fila);
        _txtValor.Dock = DockStyle.Fill; _txtValor.Font = new Font("Segoe UI", 10);
        tabla.Controls.Add(_txtValor, 1, fila++);

        // Equipo
        tabla.Controls.Add(Lbl("Equipo:"), 0, fila);
        _cboEquipo.Dock = DockStyle.Fill; _cboEquipo.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboEquipo.Font = new Font("Segoe UI", 10);
        tabla.Controls.Add(_cboEquipo, 1, fila++);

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

    private void CargarEquipos()
    {
        foreach (var e in new EquipoDAL().ListarTodos())
            _cboEquipo.Items.Add(e);
        if (_cboEquipo.Items.Count > 0) _cboEquipo.SelectedIndex = 0;
    }

    private void CargarDatos()
    {
        _txtNombre.Text   = _jugador!.Nombre;
        _dtpFnac.Value    = _jugador.FechaNacimiento;
        _txtPeso.Text     = _jugador.Peso.ToString();
        _txtEstatura.Text = _jugador.Estatura.ToString();
        _txtValor.Text    = _jugador.ValorMercado.ToString();
        for (int i = 0; i < _cboPosicion.Items.Count; i++)
            if (_cboPosicion.Items[i]?.ToString() == _jugador.Posicion)
            { _cboPosicion.SelectedIndex = i; break; }
        for (int i = 0; i < _cboEquipo.Items.Count; i++)
            if (((Equipo)_cboEquipo.Items[i]!).IdEquipo == _jugador.IdEquipo)
            { _cboEquipo.SelectedIndex = i; break; }
    }

    private void BtnGuardar_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_txtNombre.Text))
        { Aviso("El nombre es obligatorio."); return; }
        if (!decimal.TryParse(_txtPeso.Text, out var peso) || peso <= 0)
        { Aviso("El peso debe ser un número mayor a 0."); return; }
        if (!decimal.TryParse(_txtEstatura.Text, out var estatura) || estatura <= 0)
        { Aviso("La estatura debe ser un número mayor a 0."); return; }
        if (!decimal.TryParse(_txtValor.Text, out var valor) || valor < 0)
        { Aviso("El valor de mercado debe ser un número positivo."); return; }

        var equipo = (Equipo)_cboEquipo.SelectedItem!;
        var j = new Jugador
        {
            IdJugador       = _jugador?.IdJugador ?? 0,
            Nombre          = _txtNombre.Text.Trim(),
            FechaNacimiento = _dtpFnac.Value.Date,
            Posicion        = _cboPosicion.SelectedItem!.ToString()!,
            Peso            = peso,
            Estatura        = estatura,
            ValorMercado    = valor,
            IdEquipo        = equipo.IdEquipo
        };

        try
        {
            if (_jugador == null) _dal.Insertar(j);
            else                  _dal.Actualizar(j);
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
