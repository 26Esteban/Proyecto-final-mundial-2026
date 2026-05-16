using Mundial2026.DAL;
using Mundial2026.Helpers;

namespace Mundial2026.UI.Forms;

public class FrmLogin : Form
{
    // ── Controles ─────────────────────────────────────────────────────────
    private Label lblTitulo = null!;
    private Label lblUsuario = null!;
    private Label lblContrasena = null!;
    private TextBox txtUsuario = null!;
    private TextBox txtContrasena = null!;
    private Button btnIngresar = null!;
    private Label lblError = null!;

    public FrmLogin()
    {
        InicializarComponentes();
    }

    private void InicializarComponentes()
    {
        // ── Formulario ────────────────────────────────────────────────────
        Text = "Mundial 2026 – Iniciar Sesión";
        Size = new Size(500, 450);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        // Aplicar fondo con gradiente atractivo
        using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
            new Rectangle(0, 0, 500, 450),
            Color.FromArgb(10, 30, 70),
            Color.FromArgb(25, 60, 120),
            45f))
        {
            var bmp = new Bitmap(500, 450);
            using (var g = Graphics.FromImage(bmp))
            {
                g.FillRectangle(brush, new Rectangle(0, 0, 500, 450));
            }
            BackgroundImage = bmp;
            BackgroundImageLayout = ImageLayout.Stretch;
        }

        // ── Título ────────────────────────────────────────────────────────
        lblTitulo = new Label
        {
            Text = "⚽ MUNDIAL 2026",
            Font = new Font("Segoe UI", 20, FontStyle.Bold),
            ForeColor = Color.Gold,
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            Bounds = new Rectangle(0, 30, 500, 50),
            BackColor = Color.Transparent
        };

        // ── Usuario ───────────────────────────────────────────────────────
        lblUsuario = new Label
        {
            Text = "Usuario:",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            Bounds = new Rectangle(80, 120, 80, 25),
            BackColor = Color.Transparent
        };
        txtUsuario = new TextBox
        {
            Bounds = new Rectangle(80, 148, 340, 32),
            Font = new Font("Segoe UI", 11),
            BackColor = Color.FromArgb(230, 240, 250),
            ForeColor = Color.FromArgb(10, 30, 70),
            BorderStyle = BorderStyle.FixedSingle
        };

        // ── Contraseña ────────────────────────────────────────────────────
        lblContrasena = new Label
        {
            Text = "Contraseña:",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            Bounds = new Rectangle(80, 190, 90, 25),
            BackColor = Color.Transparent
        };
        txtContrasena = new TextBox
        {
            Bounds = new Rectangle(80, 218, 340, 32),
            Font = new Font("Segoe UI", 11),
            PasswordChar = '●',
            BackColor = Color.FromArgb(230, 240, 250),
            ForeColor = Color.FromArgb(10, 30, 70),
            BorderStyle = BorderStyle.FixedSingle
        };

        // ── Botón Ingresar ────────────────────────────────────────────────
        btnIngresar = new Button
        {
            Text = "🔓 INGRESAR",
            Bounds = new Rectangle(80, 280, 340, 45),
            Font = new Font("Segoe UI", 13, FontStyle.Bold),
            BackColor = Color.Gold,
            ForeColor = Color.FromArgb(10, 30, 70),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnIngresar.FlatAppearance.BorderSize = 0;
        btnIngresar.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 230, 0);
        btnIngresar.Click += BtnIngresar_Click;

        // ── Mensaje de error ──────────────────────────────────────────────
        lblError = new Label
        {
            Text = string.Empty,
            ForeColor = Color.FromArgb(255, 100, 100),
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            Bounds = new Rectangle(0, 340, 500, 50),
            BackColor = Color.Transparent
        };

        // ── Agregar controles ─────────────────────────────────────────────
        Controls.AddRange(new Control[]
        {
            lblTitulo, lblUsuario, txtUsuario,
            lblContrasena, txtContrasena,
            btnIngresar, lblError
        });

        // Enter en contraseña dispara el login
        txtContrasena.KeyDown += (s, e) =>
        {
            if (e.KeyCode == Keys.Enter) BtnIngresar_Click(s, e);
        };
    }


    private void BtnIngresar_Click(object? sender, EventArgs e)
    {
        lblError.Text = string.Empty;

        string usuario = txtUsuario.Text.Trim();
        string contrasena = txtContrasena.Text;

        if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(contrasena))
        {
            lblError.Text = "Ingresa usuario y contraseña.";
            return;
        }

        try
        {
            var dal = new UsuarioDAL();
            var user = dal.ObtenerPorNombre(usuario);

            if (user == null || !Seguridad.VerificarContrasena(contrasena, user.ContrasenaHash))
            {
                lblError.Text = "Usuario o contraseña incorrectos.";
                txtContrasena.Clear();
                txtContrasena.Focus();
                return;
            }

            // Registrar ingreso en bitácora
            var bitacoraDAL = new BitacoraDAL();
            int idRegistro = bitacoraDAL.RegistrarIngreso(user.IdUsuario);

            // Iniciar sesión
            SesionUsuario.Instancia.IniciarSesion(user, idRegistro);

            // Abrir ventana principal y cerrar login
            var principal = new FrmPrincipal();
            principal.Show();
            Hide();
            principal.FormClosed += (_, _) => Close();
        }
        catch (Exception ex)
        {
            lblError.Text = $"Error: {ex.Message}";
        }
    }
}
