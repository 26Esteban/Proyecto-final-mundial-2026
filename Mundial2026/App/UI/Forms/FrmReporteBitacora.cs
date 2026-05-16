using Mundial2026.DAL;

namespace Mundial2026.UI.Forms;

/// <summary>R1: Usuarios que ingresaron/salieron en un rango de fecha-hora.</summary>
public class FrmReporteBitacora : Form
{
    private DateTimePicker dtpInicio = null!;
    private DateTimePicker dtpFin = null!;
    private DataGridView dgv = null!;
    private Button btnBuscar = null!;

    public FrmReporteBitacora()
    {
        InicializarComponentes();
        Buscar();
    }

    private void InicializarComponentes()
    {
        Text = "Reporte – Bitácora de usuarios";
        Size = new Size(900, 520);
        StartPosition = FormStartPosition.CenterParent;

        var pnlTop = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.FromArgb(15, 40, 80) };

        var lblDesde = new Label { Text = "Desde:", ForeColor = Color.White, Font = new Font("Segoe UI", 10), Location = new Point(10, 18), AutoSize = true };
        dtpInicio = new DateTimePicker { Location = new Point(70, 15), Width = 180, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy HH:mm", ShowUpDown = false, Font = new Font("Segoe UI", 9) };
        dtpInicio.Value = DateTime.Today;

        var lblHasta = new Label { Text = "Hasta:", ForeColor = Color.White, Font = new Font("Segoe UI", 10), Location = new Point(270, 18), AutoSize = true };
        dtpFin = new DateTimePicker { Location = new Point(330, 15), Width = 180, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy HH:mm", ShowUpDown = false, Font = new Font("Segoe UI", 9) };
        dtpFin.Value = DateTime.Now;

        btnBuscar = new Button { Text = "🔍 Buscar", Location = new Point(530, 15), Size = new Size(120, 30), BackColor = Color.Gold, ForeColor = Color.FromArgb(15, 40, 80), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand };
        btnBuscar.Click += (_, _) => Buscar();

        pnlTop.Controls.AddRange(new Control[] { lblDesde, dtpInicio, lblHasta, dtpFin, btnBuscar });

        dgv = CrearGrid();
        Controls.Add(dgv);
        Controls.Add(pnlTop);
    }

    private void Buscar()
    {
        try
        {
            var data = new BitacoraDAL().ObtenerPorRango(dtpInicio.Value, dtpFin.Value);
            dgv.DataSource = data.Select(b => new
            {
                Usuario = b.NombreUsuario,
                Rol = b.TipoUsuario,
                Ingreso = b.FechaHoraIngreso.ToString("dd/MM/yyyy HH:mm:ss"),
                Salida = b.FechaHoraSalida?.ToString("dd/MM/yyyy HH:mm:ss") ?? "Sesión activa",
                DuraciónMinutos = b.DuracionMinutos?.ToString() ?? "-"
            }).ToList();

            if (data.Count == 0)
                MessageBox.Show("No hay registros en ese rango.", "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static DataGridView CrearGrid()
    {
        var g = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, RowHeadersVisible = false, Font = new Font("Segoe UI", 9), AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.AliceBlue } };
        g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 40, 80);
        g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        g.EnableHeadersVisualStyles = false;
        return g;
    }
}
