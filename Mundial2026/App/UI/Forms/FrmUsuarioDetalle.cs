using Mundial2026.DAL;

namespace Mundial2026.UI.Forms;

/// <summary>Formulario para crear un nuevo usuario.</summary>
public class FrmUsuarioDetalle : Form
{
    private TextBox  txtUsuario    = null!;
    private TextBox  txtContrasena = null!;
    private TextBox  txtConfirmar  = null!;
    private ComboBox cboRol        = null!;
    private Button   btnGuardar    = null!;

    public FrmUsuarioDetalle()
    {
        InicializarComponentes();
    }

    private void InicializarComponentes()
    {
        Text            = "Nuevo Usuario";
        Size            = new Size(380, 280);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition   = FormStartPosition.CenterParent;
        MaximizeBox     = false;

        int lx = 20, cx = 150, w = 190, dy = 40, y = 15;

        Add("Usuario:",      lx, y); txtUsuario    = AddTxt(cx, y, w, false); y += dy;
        Add("Contraseña:",   lx, y); txtContrasena = AddTxt(cx, y, w, true);  y += dy;
        Add("Confirmar:",    lx, y); txtConfirmar  = AddTxt(cx, y, w, true);  y += dy;
        Add("Rol:",          lx, y);
        cboRol = new ComboBox { Location = new Point(cx, y), Width = w, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9) };
        cboRol.Items.AddRange(new object[] { "Tradicional", "Esporadico" });
        cboRol.SelectedIndex = 0;
        Controls.Add(cboRol); y += dy;

        btnGuardar = new Button { Text = "💾 Guardar", Location = new Point(cx, y), Size = new Size(110, 32), BackColor = Color.SeaGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10) };
        btnGuardar.Click += BtnGuardar_Click;
        var btnCancelar = new Button { Text = "Cancelar", Location = new Point(cx + 120, y), Size = new Size(90, 32), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10) };
        btnCancelar.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        Controls.AddRange(new Control[] { btnGuardar, btnCancelar });
    }

    private void BtnGuardar_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtContrasena.Text))
        { MessageBox.Show("Todos los campos son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

        if (txtContrasena.Text != txtConfirmar.Text)
        { MessageBox.Show("Las contraseñas no coinciden.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

        try
        {
            new UsuarioDAL().Crear(txtUsuario.Text.Trim(), txtContrasena.Text, cboRol.SelectedItem!.ToString()!);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex) { MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void Add(string t, int x, int y) => Controls.Add(new Label { Text = t, Location = new Point(x, y + 3), AutoSize = true, Font = new Font("Segoe UI", 9) });
    private TextBox AddTxt(int x, int y, int w, bool pwd)
    {
        var tb = new TextBox { Location = new Point(x, y), Width = w, Font = new Font("Segoe UI", 9) };
        if (pwd) tb.PasswordChar = '●';
        Controls.Add(tb);
        return tb;
    }
}
