using Mundial2026.DAL;

namespace Mundial2026.UI.Forms;

/// <summary>C1: Jugador más costoso por confederación.</summary>
public class FrmConsultaJugadorCostoso : Form
{
    private DataGridView dgv   = null!;
    private Button       btnBuscar = null!;

    public FrmConsultaJugadorCostoso()
    {
        InicializarComponentes();
    }

    private void InicializarComponentes()
    {
        Text          = "Jugador más costoso por confederación";
        Size          = new Size(850, 480);
        StartPosition = FormStartPosition.CenterParent;

        var pnlTop = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.FromArgb(15, 40, 80) };

        var lblTitulo = new Label
        {
            Text      = "Jugador más costoso por confederación",
            ForeColor = Color.Gold,
            Font      = new Font("Segoe UI", 12, FontStyle.Bold),
            Location  = new Point(10, 12),
            AutoSize  = true
        };

        btnBuscar = new Button
        {
            Text      = "🔍 Ejecutar consulta",
            Location  = new Point(600, 10),
            Size      = new Size(160, 30),
            BackColor = Color.Gold,
            ForeColor = Color.FromArgb(15, 40, 80),
            FlatStyle = FlatStyle.Flat,
            Font      = new Font("Segoe UI", 9, FontStyle.Bold),
            Cursor    = Cursors.Hand
        };
        btnBuscar.Click += (_, _) => EjecutarConsulta();

        pnlTop.Controls.AddRange(new Control[] { lblTitulo, btnBuscar });

        dgv = CrearGrid();

        Controls.Add(dgv);
        Controls.Add(pnlTop);

        // Ejecutar al abrir
        EjecutarConsulta();
    }

    private void EjecutarConsulta()
    {
        try
        {
            var dal  = new JugadorDAL();
            var data = dal.JugadorMasCostosoPorConfederacion();

            dgv.DataSource = data.Select(j => new
            {
                Confederación = j.Confederacion,
                Jugador       = j.Nombre,
                Equipo        = j.NombreEquipo,
                Posición      = j.Posicion,
                ValorMercado  = $"€ {j.ValorMercado:N0}"
            }).ToList();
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
            Dock                = DockStyle.Fill,
            ReadOnly            = true,
            AllowUserToAddRows  = false,
            SelectionMode       = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor     = Color.White,
            RowHeadersVisible   = false,
            Font                = new Font("Segoe UI", 9),
            AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.AliceBlue }
        };
        g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 40, 80);
        g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        g.ColumnHeadersDefaultCellStyle.Font      = new Font("Segoe UI", 9, FontStyle.Bold);
        g.EnableHeadersVisualStyles = false;
        return g;
    }
}
