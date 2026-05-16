using Microsoft.Data.SqlClient;
using Mundial2026.DAL;
using Mundial2026.Helpers;

namespace Mundial2026.UI.Forms;

/// <summary>R2: Jugadores filtrados por peso, estatura y equipo.</summary>
public class FrmReporteJugadores : Form
{
    private TextBox txtPesoMin = null!;
    private TextBox txtPesoMax = null!;
    private TextBox txtEstatMin = null!;
    private TextBox txtEstatMax = null!;
    private ComboBox cboEquipo = null!;
    private DataGridView dgv = null!;
    private Button btnBuscar = null!;

    public FrmReporteJugadores()
    {
        InicializarComponentes();
        CargarEquipos();
        Buscar();
    }

    private void InicializarComponentes()
    {
        Text = "Reporte – Jugadores por peso / estatura / equipo";
        Size = new Size(1000, 560);
        StartPosition = FormStartPosition.CenterParent;

        var pnlTop = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = Color.FromArgb(15, 40, 80) };

        int y = 10;
        pnlTop.Controls.Add(MkLabel("Peso mín (kg):", 10, y));
        txtPesoMin = MkTxt(110, y, 60); pnlTop.Controls.Add(txtPesoMin);

        pnlTop.Controls.Add(MkLabel("Peso máx:", 185, y));
        txtPesoMax = MkTxt(265, y, 60); pnlTop.Controls.Add(txtPesoMax);

        pnlTop.Controls.Add(MkLabel("Estatura mín (m):", 340, y));
        txtEstatMin = MkTxt(470, y, 60); pnlTop.Controls.Add(txtEstatMin);

        pnlTop.Controls.Add(MkLabel("Estatura máx:", 545, y));
        txtEstatMax = MkTxt(650, y, 60); pnlTop.Controls.Add(txtEstatMax);

        pnlTop.Controls.Add(MkLabel("Equipo:", 10, y + 32));
        cboEquipo = new ComboBox { Location = new Point(70, y + 30), Width = 250, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9) };
        pnlTop.Controls.Add(cboEquipo);

        btnBuscar = new Button { Text = "🔍 Buscar", Location = new Point(740, y + 20), Size = new Size(120, 30), BackColor = Color.Gold, ForeColor = Color.FromArgb(15, 40, 80), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand };
        btnBuscar.Click += (_, _) => Buscar();
        pnlTop.Controls.Add(btnBuscar);

        dgv = CrearGrid();
        Controls.Add(dgv);
        Controls.Add(pnlTop);
    }

    private void CargarEquipos()
    {
        cboEquipo.Items.Add("(Todos los equipos)");
        try
        {
            const string sql = "SELECT id_equipo, nombre FROM Equipo ORDER BY nombre";
            using var conn = ConexionDB.ObtenerConexion();
            using var cmd = new SqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                cboEquipo.Items.Add(new { Id = reader.GetInt32(0), Nombre = reader.GetString(1) });
        }
        catch { /* silencioso */ }
        cboEquipo.SelectedIndex = 0;
    }

    private void Buscar()
    {
        decimal? pesoMin = Parse(txtPesoMin.Text);
        decimal? pesoMax = Parse(txtPesoMax.Text);
        decimal? estMin = Parse(txtEstatMin.Text);
        decimal? estMax = Parse(txtEstatMax.Text);
        int? idEq = null;

        if (cboEquipo.SelectedIndex > 0)
        {
            dynamic sel = cboEquipo.SelectedItem!;
            idEq = (int)sel.Id;
        }

        try
        {
            var data = new JugadorDAL().FiltrarJugadores(pesoMin, pesoMax, estMin, estMax, idEq);
            dgv.DataSource = data.Select(j => new
            {
                Jugador = j.Nombre,
                Equipo = j.NombreEquipo,
                Posición = j.Posicion,
                Peso = $"{j.Peso} kg",
                Estatura = $"{j.Estatura} m",
                ValorMercado = $"€ {j.ValorMercado:N0}"
            }).ToList();

            if (data.Count == 0)
                MessageBox.Show("No se encontraron jugadores con esos filtros.", "Sin resultados",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static decimal? Parse(string s) =>
        decimal.TryParse(s.Replace(',', '.'), System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out var v) ? v : null;

    private static Label MkLabel(string t, int x, int y) =>
        new() { Text = t, ForeColor = Color.White, Font = new Font("Segoe UI", 9), Location = new Point(x, y + 3), AutoSize = true };

    private static TextBox MkTxt(int x, int y, int w) =>
        new() { Location = new Point(x, y), Width = w, Font = new Font("Segoe UI", 9) };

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
