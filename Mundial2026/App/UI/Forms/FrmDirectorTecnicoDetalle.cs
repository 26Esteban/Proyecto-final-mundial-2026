using Mundial2026.DAL;
using Mundial2026.Models;

namespace Mundial2026.UI.Forms;

/// <summary>
/// Formulario de alta / edición de un Director Técnico.
/// </summary>
public class FrmDirectorTecnicoDetalle : Form
{
    // ── Controles ─────────────────────────────────────────────────────────
    private readonly TextBox        _txtNombre       = new();
    private readonly TextBox        _txtNacionalidad = new();
    private readonly DateTimePicker _dtpFnac         = new();
    private readonly ComboBox       _cboEquipo       = new();
    private readonly Button         _btnGuardar      = new();
    private readonly Button         _btnCancelar     = new();

    // ── Datos ─────────────────────────────────────────────────────────────
    private readonly DirectorTecnico?    _dt;
    private readonly DirectorTecnicoDAL  _dal = new();

    public FrmDirectorTecnicoDetalle(DirectorTecnico? dt)
    {
        _dt = dt;
        InicializarComponentes();
        CargarEquipos();
        if (_dt != null) CargarDatos();
    }

    private void InicializarComponentes()
    {
        Text            = _dt == null ? "Nuevo Director Técnico" : "Editar Director Técnico";
        Size            = new Size(430, 310);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition   = FormStartPosition.CenterParent;
        MaximizeBox     = false;
        BackColor       = Color.FromArgb(245, 247, 250);

        // ── Layout con TableLayoutPanel para orden visual ──────────────────
        var tabla = new TableLayoutPanel
        {
            Dock        = DockStyle.Fill,
            ColumnCount = 2,
            RowCount    = 6,
            Padding     = new Padding(15),
            BackColor   = Color.Transparent
        };
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (int i = 0; i < 6; i++)
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));

        // Fila 0 – Nombre
        tabla.Controls.Add(Lbl("Nombre:"), 0, 0);
        _txtNombre.Dock = DockStyle.Fill;
        _txtNombre.Font = new Font("Segoe UI", 10);
        tabla.Controls.Add(_txtNombre, 1, 0);

        // Fila 1 – Nacionalidad
        tabla.Controls.Add(Lbl("Nacionalidad:"), 0, 1);
        _txtNacionalidad.Dock = DockStyle.Fill;
        _txtNacionalidad.Font = new Font("Segoe UI", 10);
        tabla.Controls.Add(_txtNacionalidad, 1, 1);

        // Fila 2 – Fecha nacimiento
        tabla.Controls.Add(Lbl("Fecha nacimiento:"), 0, 2);
        _dtpFnac.Dock   = DockStyle.Fill;
        _dtpFnac.Format = DateTimePickerFormat.Short;
        _dtpFnac.Font   = new Font("Segoe UI", 10);
        tabla.Controls.Add(_dtpFnac, 1, 2);

        // Fila 3 – Equipo
        tabla.Controls.Add(Lbl("Equipo:"), 0, 3);
        _cboEquipo.Dock        = DockStyle.Fill;
        _cboEquipo.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboEquipo.Font        = new Font("Segoe UI", 10);
        tabla.Controls.Add(_cboEquipo, 1, 3);

        // Fila 5 – Botones
        var pnlBotones = new FlowLayoutPanel
        {
            Dock          = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            BackColor     = Color.Transparent
        };

        EstiloBoton(_btnCancelar, "Cancelar", Color.FromArgb(120, 130, 140));
        EstiloBoton(_btnGuardar,  "💾  Guardar", Color.FromArgb(39, 174, 96));
        _btnGuardar.Click  += BtnGuardar_Click;
        _btnCancelar.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        pnlBotones.Controls.AddRange(new Control[] { _btnCancelar, _btnGuardar });
        tabla.Controls.Add(pnlBotones, 1, 5);

        Controls.Add(tabla);
    }

    private void CargarEquipos()
    {
        // Al editar: mostrar todos los equipos (incluyendo el actual)
        // Al crear: solo equipos sin DT
        List<Equipo> equipos;
        if (_dt == null)
        {
            equipos = _dal.EquiposSinDT();
        }
        else
        {
            equipos = new EquipoDAL().ListarTodos();
        }

        foreach (var e in equipos)
            _cboEquipo.Items.Add(e);

        if (_cboEquipo.Items.Count > 0)
            _cboEquipo.SelectedIndex = 0;
        else if (_dt == null)
            MessageBox.Show("Todos los equipos ya tienen un Director Técnico asignado.",
                "Sin equipos disponibles", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void CargarDatos()
    {
        _txtNombre.Text       = _dt!.Nombre;
        _txtNacionalidad.Text = _dt.Nacionalidad;
        _dtpFnac.Value        = _dt.FechaNacimiento;

        for (int i = 0; i < _cboEquipo.Items.Count; i++)
        {
            if (((Equipo)_cboEquipo.Items[i]!).IdEquipo == _dt.IdEquipo)
            {
                _cboEquipo.SelectedIndex = i;
                break;
            }
        }
    }

    private void BtnGuardar_Click(object? sender, EventArgs e)
    {
        // Validación
        if (string.IsNullOrWhiteSpace(_txtNombre.Text))
        { Aviso("El nombre es obligatorio."); return; }
        if (string.IsNullOrWhiteSpace(_txtNacionalidad.Text))
        { Aviso("La nacionalidad es obligatoria."); return; }
        if (_cboEquipo.SelectedItem == null)
        { Aviso("Selecciona un equipo."); return; }

        var equipo = (Equipo)_cboEquipo.SelectedItem!;
        var dt = new DirectorTecnico
        {
            IdDt            = _dt?.IdDt ?? 0,
            Nombre          = _txtNombre.Text.Trim(),
            Nacionalidad    = _txtNacionalidad.Text.Trim(),
            FechaNacimiento = _dtpFnac.Value.Date,
            IdEquipo        = equipo.IdEquipo
        };

        try
        {
            if (_dt == null) _dal.Insertar(dt);
            else             _dal.Actualizar(dt);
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

    private static Label Lbl(string texto) => new()
    {
        Text      = texto,
        Font      = new Font("Segoe UI", 9.5f),
        Dock      = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleRight,
        Padding   = new Padding(0, 0, 8, 0)
    };

    private static void EstiloBoton(Button btn, string texto, Color color)
    {
        btn.Text      = texto;
        btn.Size      = new Size(110, 32);
        btn.BackColor = color;
        btn.ForeColor = Color.White;
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        btn.Cursor    = Cursors.Hand;
        btn.Margin    = new Padding(5, 0, 0, 0);
    }

    private static void Aviso(string msg) =>
        MessageBox.Show(msg, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
