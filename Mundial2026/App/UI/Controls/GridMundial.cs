namespace Mundial2026.UI.Controls;

/// <summary>
/// DataGridView con el estilo visual estándar del proyecto.
/// Úsalo en todos los formularios en lugar de configurar el grid manualmente.
/// </summary>
public class GridMundial : DataGridView
{
    // Colores del tema
    private static readonly Color ColorEncabezado = Color.FromArgb(15, 40, 80);
    private static readonly Color ColorFilaAlterna = Color.FromArgb(235, 242, 252);
    private static readonly Color ColorSeleccion   = Color.FromArgb(30, 90, 160);

    public GridMundial()
    {
        AplicarEstilo();
    }

    private void AplicarEstilo()
    {
        // Comportamiento
        ReadOnly              = true;
        AllowUserToAddRows    = false;
        AllowUserToDeleteRows = false;
        AllowUserToResizeRows = false;
        MultiSelect           = false;
        SelectionMode         = DataGridViewSelectionMode.FullRowSelect;
        AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill;
        RowHeadersVisible     = false;
        EnableHeadersVisualStyles = false;
        BorderStyle           = BorderStyle.None;
        CellBorderStyle       = DataGridViewCellBorderStyle.SingleHorizontal;
        GridColor             = Color.FromArgb(210, 220, 235);

        // Fuente general
        Font = new Font("Segoe UI", 9.5f);

        // Encabezados
        ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = ColorEncabezado,
            ForeColor = Color.White,
            Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Alignment = DataGridViewContentAlignment.MiddleLeft,
            Padding   = new Padding(6, 0, 0, 0)
        };
        ColumnHeadersHeight           = 36;
        ColumnHeadersHeightSizeMode   = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

        // Filas normales
        DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.White,
            ForeColor = Color.FromArgb(30, 30, 30),
            Padding   = new Padding(4, 0, 0, 0),
            SelectionBackColor = ColorSeleccion,
            SelectionForeColor = Color.White
        };
        RowsDefaultCellStyle = DefaultCellStyle;

        // Filas alternas
        AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = ColorFilaAlterna,
            ForeColor = Color.FromArgb(30, 30, 30),
            Padding   = new Padding(4, 0, 0, 0),
            SelectionBackColor = ColorSeleccion,
            SelectionForeColor = Color.White
        };

        RowTemplate.Height = 30;
        BackgroundColor    = Color.White;
        Dock               = DockStyle.Fill;
    }
}
