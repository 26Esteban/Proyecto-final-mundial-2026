using Mundial2026.DAL;

namespace Mundial2026.UI.Forms;

/// <summary>R4: Equipos que jugarán en cada país anfitrión.</summary>
public class FrmReporteEquiposPais : Form
{
    private DataGridView dgv = null!;

    public FrmReporteEquiposPais()
    {
        Text          = "Reporte – Equipos por país anfitrión";
        Size          = new Size(700, 480);
        StartPosition = FormStartPosition.CenterParent;

        var pnlTop = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.FromArgb(15, 40, 80) };
        pnlTop.Controls.Add(new Label { Text = "Equipos que jugarán en cada país anfitrión", ForeColor = Color.Gold, Font = new Font("Segoe UI", 11, FontStyle.Bold), Location = new Point(10, 13), AutoSize = true });

        dgv = CrearGrid();
        Controls.Add(dgv);
        Controls.Add(pnlTop);

        Cargar();
    }

    private void Cargar()
    {
        try
        {
            using var conn = Helpers.ConexionDB.ObtenerConexion();
            using var cmd  = new Microsoft.Data.SqlClient.SqlCommand("sp_reporte_equipos_por_pais_anfitrion", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            var lista = new List<dynamic>();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new
                {
                    PaísAnfitrión = reader.GetString(reader.GetOrdinal("pais_anfitrion")),
                    Equipo        = reader.GetString(reader.GetOrdinal("equipo")),
                    PaísEquipo    = reader.GetString(reader.GetOrdinal("pais_equipo"))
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
