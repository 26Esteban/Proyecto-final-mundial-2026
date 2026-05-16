using Mundial2026.DAL;

namespace Mundial2026.UI.Forms;

/// <summary>C4: Cantidad de jugadores menores de 21 años por equipo.</summary>
public class FrmConsultaMenores21 : Form
{
    private DataGridView dgv = null!;

    public FrmConsultaMenores21()
    {
        Text          = "Jugadores menores de 21 años por equipo";
        Size          = new Size(600, 450);
        StartPosition = FormStartPosition.CenterParent;

        var pnlTop = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.FromArgb(15, 40, 80) };
        var lbl = new Label { Text = "Cantidad de jugadores < 21 años por equipo", ForeColor = Color.Gold, Font = new Font("Segoe UI", 11, FontStyle.Bold), Location = new Point(10, 13), AutoSize = true };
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
            var data = new JugadorDAL().JugadoresMenores21();
            dgv.DataSource = data.Select(j => new
            {
                Equipo              = j.NombreEquipo,
                JugadoresMenores21  = (int)j.ValorMercado   // reutilizamos el campo para el conteo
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
