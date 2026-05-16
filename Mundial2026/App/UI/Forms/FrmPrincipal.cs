using Mundial2026.DAL;
using Mundial2026.Helpers;

namespace Mundial2026.UI.Forms;

/// <summary>
/// Ventana principal con menú adaptado al rol del usuario.
/// </summary>
public class FrmPrincipal : Form
{
    private MenuStrip menuPrincipal = null!;
    private StatusStrip statusBar = null!;
    private ToolStripStatusLabel lblEstado = null!;

    public FrmPrincipal()
    {
        InicializarComponentes();
        ConfigurarMenuPorRol();
    }

    private void InicializarComponentes()
    {
        var sesion = SesionUsuario.Instancia;

        Text = $"Mundial 2026  |  {sesion.UsuarioActual!.NombreUsuario}  [{sesion.UsuarioActual.TipoUsuario}]";
        Size = new Size(1100, 700);
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;

        // Aplicar fondo atractivo
        DisenoUI.AplicarFondoFormulario(this);

        // ── Menú ──────────────────────────────────────────────────────────
        menuPrincipal = new MenuStrip { BackColor = Color.FromArgb(15, 40, 80) };
        menuPrincipal.Renderer = new ToolStripProfessionalRenderer(new MenuColorTable());

        // ── Barra de estado ───────────────────────────────────────────────
        statusBar = new StatusStrip { BackColor = Color.FromArgb(15, 40, 80) };
        lblEstado = new ToolStripStatusLabel
        {
            Text = $"  Sesión iniciada: {DateTime.Now:dd/MM/yyyy HH:mm}  |  Usuario: {sesion.UsuarioActual.NombreUsuario}",
            ForeColor = Color.White
        };
        statusBar.Items.Add(lblEstado);

        MainMenuStrip = menuPrincipal;
        Controls.Add(menuPrincipal);
        Controls.Add(statusBar);

        FormClosing += FrmPrincipal_FormClosing;
    }

    private void ConfigurarMenuPorRol()
    {
        var sesion = SesionUsuario.Instancia;

        // ── Menú Gestión (solo Admin y Tradicional) ───────────────────────
        if (sesion.EsAdmin || sesion.EsTradicional)
        {
            var mnuGestion = CrearMenu("⚙ Gestión");

            AgregarItem(mnuGestion, "Equipos", (_, _) => AbrirFormulario(new FrmEquipos()));
            AgregarItem(mnuGestion, "Jugadores", (_, _) => AbrirFormulario(new FrmJugadores()));
            AgregarItem(mnuGestion, "Directores Técnicos", (_, _) => AbrirFormulario(new FrmDirectoresTecnicos()));
            AgregarItem(mnuGestion, "Partidos", (_, _) => AbrirFormulario(new FrmPartidos()));
            AgregarItem(mnuGestion, "Estadios", (_, _) => AbrirFormulario(new FrmEstadios()));

            menuPrincipal.Items.Add(mnuGestion);
        }

        // ── Menú Administración (solo Admin) ──────────────────────────────
        if (sesion.EsAdmin)
        {
            var mnuAdmin = CrearMenu("🔐 Administración");
            AgregarItem(mnuAdmin, "Gestión de Usuarios", (_, _) => AbrirFormulario(new FrmUsuarios()));
            menuPrincipal.Items.Add(mnuAdmin);
        }

        // ── Menú Consultas (todos los roles) ──────────────────────────────
        var mnuConsultas = CrearMenu("🔍 Consultas");
        AgregarItem(mnuConsultas, "Jugador más costoso por confederación",
            (_, _) => AbrirFormulario(new FrmConsultaJugadorCostoso()));
        AgregarItem(mnuConsultas, "Partidos por estadio",
            (_, _) => AbrirFormulario(new FrmConsultaPartidosEstadio()));
        AgregarItem(mnuConsultas, "Equipo más costoso por país anfitrión",
            (_, _) => AbrirFormulario(new FrmConsultaEquipoCostoso()));
        AgregarItem(mnuConsultas, "Jugadores menores de 21 años",
            (_, _) => AbrirFormulario(new FrmConsultaMenores21()));
        menuPrincipal.Items.Add(mnuConsultas);

        // ── Menú Reportes (todos los roles) ───────────────────────────────
        var mnuReportes = CrearMenu("📊 Reportes");
        AgregarItem(mnuReportes, "Bitácora de usuarios",
            (_, _) => AbrirFormulario(new FrmReporteBitacora()));
        AgregarItem(mnuReportes, "Jugadores por peso/estatura/equipo",
            (_, _) => AbrirFormulario(new FrmReporteJugadores()));
        AgregarItem(mnuReportes, "Valor total por confederación",
            (_, _) => AbrirFormulario(new FrmReporteValorConfederacion()));
        AgregarItem(mnuReportes, "Equipos por país anfitrión",
            (_, _) => AbrirFormulario(new FrmReporteEquiposPais()));
        menuPrincipal.Items.Add(mnuReportes);

        // ── Cerrar sesión ─────────────────────────────────────────────────
        var mnuSalir = new ToolStripMenuItem("🚪 Cerrar Sesión")
        {
            ForeColor = Color.Gold,
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };
        mnuSalir.Click += (_, _) => CerrarSesion();
        menuPrincipal.Items.Add(mnuSalir);
    }

    private void AbrirFormulario(Form frm)
    {
        frm.MdiParent = null;
        frm.StartPosition = FormStartPosition.CenterParent;
        frm.ShowDialog(this);
    }

    private void CerrarSesion()
    {
        if (MessageBox.Show("¿Deseas cerrar sesión?", "Confirmar",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            RegistrarSalida();
            var login = new FrmLogin();
            login.Show();
            Close();
        }
    }

    private void FrmPrincipal_FormClosing(object? sender, FormClosingEventArgs e)
    {
        RegistrarSalida();
    }

    private static void RegistrarSalida()
    {
        var sesion = SesionUsuario.Instancia;
        if (!sesion.EstaAutenticado) return;
        try
        {
            new BitacoraDAL().RegistrarSalida(sesion.IdRegistroBitacora);
        }
        catch { /* No interrumpir el cierre si falla */ }
        finally
        {
            sesion.CerrarSesion();
        }
    }

    // ── Helpers de menú ───────────────────────────────────────────────────
    private static ToolStripMenuItem CrearMenu(string texto) =>
        new(texto)
        {
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10)
        };

    private static void AgregarItem(ToolStripMenuItem padre, string texto, EventHandler handler)
    {
        var item = new ToolStripMenuItem(texto) { Font = new Font("Segoe UI", 9) };
        item.Click += handler;
        padre.DropDownItems.Add(item);
    }
}

// ── Colores personalizados del menú ───────────────────────────────────────
internal class MenuColorTable : ProfessionalColorTable
{
    public override Color MenuItemSelected => Color.FromArgb(30, 70, 130);
    public override Color MenuItemBorder => Color.Gold;
    public override Color MenuBorder => Color.FromArgb(15, 40, 80);
    public override Color ToolStripDropDownBackground => Color.FromArgb(20, 50, 100);
    public override Color ImageMarginGradientBegin => Color.FromArgb(15, 40, 80);
    public override Color ImageMarginGradientMiddle => Color.FromArgb(15, 40, 80);
    public override Color ImageMarginGradientEnd => Color.FromArgb(15, 40, 80);
}
