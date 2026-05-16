using Microsoft.Data.SqlClient;
using Mundial2026.DAL;
using Mundial2026.Helpers;

namespace Mundial2026.UI.Forms;

/// <summary>R3: Valor total de jugadores por equipo de una confederación específica.</summary>
public class FrmReporteValorConfederacion : Form
{
    private ComboBox cboConf = null!;
    private DataGridView dgv = null!;
    private Button btnBuscar = null!;

    public FrmReporteValorConfederacion()
    {
        InicializarComponentes();
        CargarConfederaciones();
        Buscar();
    }

    private void InicializarComponentes()
    {
        Text = "Reporte – Valor total por confederación";
        Size = new Size(750, 480);
        StartPosition = FormStartPosition.CenterParent;

        var pnlTop = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.FromArgb(15, 40, 80) };

        pnlTop.Controls.Add(new Label { Text = "Confederación:", ForeColor = Color.White, Font = new Font("Segoe UI", 10), Location = new Point(10, 16), AutoSize = true });

        cboConf = new ComboBox { Location = new Point(140, 14), Width = 300, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10) };
        pnlTop.Controls.Add(cboConf);

        btnBuscar = new Button { Text = "🔍 Buscar", Location = new Point(460, 13), Size = new Size(120, 30), BackColor = Color.Gold, ForeColor = Color.FromArgb(15, 40, 80), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand };
        btnBuscar.Click += (_, _) => Buscar();
        pnlTop.Controls.Add(btnBuscar);

        dgv = CrearGrid();
        Controls.Add(dgv);
        Controls.Add(pnlTop);
    }

    private void CargarConfederaciones()
    {
        try
        {
            const string sql = "SELECT id_confederacion, nombre, siglas FROM Confederacion ORDER BY siglas";
            using var conn = ConexionDB.ObtenerConexion();
            using var cmd = new SqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                cboConf.Items.Add(new { Id = reader.GetInt32(0), Display = $"{reader.GetString(2)} – {reader.GetString(1)}" });
            if (cboConf.Items.Count > 0) cboConf.SelectedIndex = 0;
            cboConf.DisplayMember = "Display";
        }
        catch (Exception ex) { MessageBox.Show($"Error: {ex.Message}"); }
    }

    private void Buscar()
    {
        if (cboConf.SelectedItem == null) return;
        dynamic sel = cboConf.SelectedItem!;
        int idConf = (int)sel.Id;

        try
        {
            // Llamamos directamente al SP de reporte
            var lista = new List<dynamic>();
            using var conn = ConexionDB.ObtenerConexion();
            using var cmd = new SqlCommand("sp_reporte_valor_por_confederacion", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@id_confederacion", idConf);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new
                {
                    Equipo = reader.GetString(reader.GetOrdinal("equipo")),
                    NumJugadores = reader.GetInt32(reader.GetOrdinal("num_jugadores")),
                    ValorTotal = $"€ {reader.GetDecimal(reader.GetOrdinal("valor_total_plantilla")):N0}",
                    ValorPromedio = $"€ {reader.GetDecimal(reader.GetOrdinal("valor_promedio_jugador")):N0}"
                });
            }
            dgv.DataSource = lista;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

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
