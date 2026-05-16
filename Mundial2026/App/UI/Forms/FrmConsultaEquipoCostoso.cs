using Mundial2026.DAL;

namespace Mundial2026.UI.Forms;

/// <summary>C3: Equipo más costoso por país anfitrión en fase de grupos.</summary>
public class FrmConsultaEquipoCostoso : Form
{
    private DataGridView dgv = null!;

    public FrmConsultaEquipoCostoso()
    {
        Text          = "Equipo más costoso por país anfitrión";
        Size          = new Size(700, 400);
        StartPosition = FormStartPosition.CenterParent;

        var pnlTop = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.FromArgb(15, 40, 80) };
        var lbl = new Label { Text = "Equipo más costoso por país anfitrión (fase de grupos)", ForeColor = Color.Gold, Font = new Font("Segoe UI", 11, FontStyle.Bold), Location = new Point(10, 13), AutoSize = true };
        pnlTop.Controls.Add(lbl);

        dgv = CrearGrid();
        Controls.Add(dgv);
        Controls.Add(pnlTop);

        Cargar();
    }

    private void Cargar()
    {
        try
        {
            var data = new PartidoDAL().EquipoMasCostosoPorPais();
            dgv.DataSource = data.Select(x => new
            {
                PaísAnfitrión = x.Pais,
                Equipo        = x.Equipo,
                ValorTotal    = $"€ {x.Valor:N0}"
            }).ToList();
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
