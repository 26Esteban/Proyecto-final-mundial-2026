using Microsoft.Data.SqlClient;
using Mundial2026.DAL;
using Mundial2026.Helpers;

namespace Mundial2026.UI.Forms;

/// <summary>C2: Partidos que se llevarán a cabo en un estadio elegido por el usuario.</summary>
public class FrmConsultaPartidosEstadio : Form
{
    private ComboBox cboEstadio = null!;
    private DataGridView dgv = null!;
    private Button btnBuscar = null!;

    public FrmConsultaPartidosEstadio()
    {
        InicializarComponentes();
        CargarEstadios();
        EjecutarConsulta();
    }

    private void InicializarComponentes()
    {
        Text = "Partidos por estadio";
        Size = new Size(900, 500);
        StartPosition = FormStartPosition.CenterParent;

        var pnlTop = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.FromArgb(15, 40, 80) };

        var lblEstadio = new Label
        {
            Text = "Estadio:",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10),
            Location = new Point(10, 16),
            AutoSize = true
        };

        cboEstadio = new ComboBox
        {
            Location = new Point(80, 14),
            Width = 300,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 10)
        };

        btnBuscar = new Button
        {
            Text = "🔍 Buscar",
            Location = new Point(400, 13),
            Size = new Size(120, 30),
            BackColor = Color.Gold,
            ForeColor = Color.FromArgb(15, 40, 80),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnBuscar.Click += (_, _) => EjecutarConsulta();

        pnlTop.Controls.AddRange(new Control[] { lblEstadio, cboEstadio, btnBuscar });

        dgv = CrearGrid();
        Controls.Add(dgv);
        Controls.Add(pnlTop);
    }

    private void CargarEstadios()
    {
        try
        {
            const string sql = @"
                SELECT e.nombre, ci.nombre AS ciudad, pa.nombre AS pais
                FROM Estadio e
                INNER JOIN Ciudad ci ON e.id_ciudad = ci.id_ciudad
                INNER JOIN PaisAnfitrion pa ON ci.id_pais_anfitrion = pa.id_pais_anfitrion
                ORDER BY e.nombre";

            using var conn = ConexionDB.ObtenerConexion();
            using var cmd = new SqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                cboEstadio.Items.Add(
                    $"{reader.GetString(0)} ({reader.GetString(1)}, {reader.GetString(2)})");
            }
            if (cboEstadio.Items.Count > 0) cboEstadio.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error cargando estadios: {ex.Message}");
        }
    }

    private void EjecutarConsulta()
    {
        if (cboEstadio.SelectedItem == null) return;

        // Extraer solo el nombre del estadio (antes del paréntesis)
        string seleccion = cboEstadio.SelectedItem.ToString()!;
        string nombreEstadio = seleccion.Contains('(')
            ? seleccion[..seleccion.IndexOf('(')].Trim()
            : seleccion.Trim();

        try
        {
            var dal = new PartidoDAL();
            var data = dal.ObtenerPorEstadio(nombreEstadio);

            dgv.DataSource = data.Select(p => new
            {
                Fecha = p.FechaHora.ToString("dd/MM/yyyy HH:mm"),
                Local = p.NombreEquipoLocal,
                Visitante = p.NombreEquipoVisitante,
                Grupo = p.NombreGrupo,
                Estadio = p.NombreEstadio,
                Ciudad = p.Ciudad,
                PaísAnfitrión = p.PaisAnfitrion
            }).ToList();

            if (data.Count == 0)
                MessageBox.Show("No hay partidos registrados para ese estadio.", "Sin resultados",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static DataGridView CrearGrid()
    {
        var g = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.White,
            RowHeadersVisible = false,
            Font = new Font("Segoe UI", 9),
            AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.AliceBlue }
        };
        g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 40, 80);
        g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        g.EnableHeadersVisualStyles = false;
        return g;
    }
}
