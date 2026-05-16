using Mundial2026.DAL;
using Mundial2026.Models;

namespace Mundial2026.UI.Forms;

/// <summary>Gestión de usuarios – solo Administrador.</summary>
public class FrmUsuarios : Form
{
    private DataGridView dgv     = null!;
    private Button btnNuevo      = null!;
    private Button btnEliminar   = null!;
    private Button btnActualizar = null!;

    private readonly UsuarioDAL _dal = new();

    public FrmUsuarios()
    {
        InicializarComponentes();
        CargarDatos();
    }

    private void InicializarComponentes()
    {
        Text          = "Gestión de Usuarios";
        Size          = new Size(750, 480);
        StartPosition = FormStartPosition.CenterParent;

        var pnlTop = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.FromArgb(15, 40, 80) };

        btnNuevo      = Btn("➕ Nuevo usuario", Color.SeaGreen,  new Point(10, 10));
        btnEliminar   = Btn("🗑 Eliminar",      Color.Firebrick, new Point(180, 10));
        btnActualizar = Btn("🔄 Actualizar",    Color.DimGray,   new Point(300, 10));

        btnNuevo.Click      += BtnNuevo_Click;
        btnEliminar.Click   += BtnEliminar_Click;
        btnActualizar.Click += (_, _) => CargarDatos();

        pnlTop.Controls.AddRange(new Control[] { btnNuevo, btnEliminar, btnActualizar });

        dgv = CrearGrid();
        Controls.Add(dgv);
        Controls.Add(pnlTop);
    }

    private void CargarDatos()
    {
        try
        {
            var lista = _dal.ListarTodos();
            dgv.DataSource = lista.Select(u => new
            {
                ID      = u.IdUsuario,
                Usuario = u.NombreUsuario,
                Rol     = u.TipoUsuario,
                Creado  = u.FechaCreacion.ToString("dd/MM/yyyy")
            }).ToList();
        }
        catch (Exception ex) { MessageBox.Show($"Error: {ex.Message}"); }
    }

    private void BtnNuevo_Click(object? sender, EventArgs e)
    {
        using var frm = new FrmUsuarioDetalle();
        if (frm.ShowDialog() == DialogResult.OK) CargarDatos();
    }

    private void BtnEliminar_Click(object? sender, EventArgs e)
    {
        if (dgv.SelectedRows.Count == 0) return;
        int id  = (int)dgv.SelectedRows[0].Cells["ID"].Value;
        string u = dgv.SelectedRows[0].Cells["Usuario"].Value?.ToString() ?? "";

        if (u == "admin") { MessageBox.Show("No puedes eliminar al administrador principal.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

        if (MessageBox.Show($"¿Eliminar usuario '{u}'?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
        {
            try { _dal.Eliminar(id); CargarDatos(); }
            catch (Exception ex) { MessageBox.Show($"Error: {ex.Message}"); }
        }
    }

    private static Button Btn(string t, Color c, Point p) =>
        new() { Text = t, Location = p, Size = new Size(160, 30), BackColor = c, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9), Cursor = Cursors.Hand };

    private static DataGridView CrearGrid()
    {
        var g = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, RowHeadersVisible = false, Font = new Font("Segoe UI", 10), AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.AliceBlue } };
        g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 40, 80);
        g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        g.EnableHeadersVisualStyles = false;
        return g;
    }
}
