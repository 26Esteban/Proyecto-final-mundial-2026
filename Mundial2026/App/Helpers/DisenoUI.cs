using System.Drawing.Drawing2D;

namespace Mundial2026.Helpers;

/// <summary>
/// Utilidades para aplicar diseño visual atractivo a los formularios.
/// Proporciona fondos con gradientes y textura "Mundial 2026".
/// </summary>
public static class DisenoUI
{
    /// <summary>
    /// Crea una imagen de fondo atractiva con gradiente y texto "MUNDIAL 2026".
    /// </summary>
    public static Bitmap CrearFondoMundial(int ancho, int alto)
    {
        var bmp = new Bitmap(ancho, alto);
        using (var g = Graphics.FromImage(bmp))
        {
            g.Clear(Color.White);

            // ── Gradiente de fondo azul y dorado ──────────────────────────
            var rectGradiente = new Rectangle(0, 0, ancho, alto);
            using (var brush = new LinearGradientBrush(
                rectGradiente,
                Color.FromArgb(10, 30, 70),      // Azul oscuro
                Color.FromArgb(25, 60, 120),     // Azul medio
                45f))
            {
                g.FillRectangle(brush, rectGradiente);
            }

            // ── Faja dorada horizontal superior ────────────────────────────
            using (var brushDorado = new LinearGradientBrush(
                new Rectangle(0, 0, ancho, 80),
                Color.FromArgb(255, 215, 0),     // Dorado
                Color.FromArgb(200, 160, 0),     // Dorado oscuro
                90f))
            {
                g.FillRectangle(brushDorado, 0, 0, ancho, 80);
            }

            // ── Línea separadora ──────────────────────────────────────────
            using (var pen = new Pen(Color.Gold, 3))
            {
                g.DrawLine(pen, 0, 80, ancho, 80);
            }

            // ── Patrón de líneas diagonales ────────────────────────────────
            using (var penLinea = new Pen(Color.FromArgb(50, 255, 255, 255), 1))
            {
                for (int i = -alto; i < ancho; i += 60)
                {
                    g.DrawLine(penLinea, i, 80, i + alto, 80 + alto);
                }
            }

            // ── Círculos decorativos (balones) ────────────────────────────
            using (var penCirculo = new Pen(Color.FromArgb(100, 255, 215, 0), 2))
            {
                // Círculo superior derecho
                g.DrawEllipse(penCirculo, ancho - 150, 20, 100, 100);
                // Círculo inferior izquierdo
                g.DrawEllipse(penCirculo, 50, alto - 120, 80, 80);
            }

            // ── Texto principal "MUNDIAL 2026" ────────────────────────────
            var fontGrande = new Font("Segoe UI", 56, FontStyle.Bold);
            var fontPequena = new Font("Segoe UI", 16, FontStyle.Regular);
            var stringFormat = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            // Sombra del texto (offset)
            using (var brushSombra = new SolidBrush(Color.FromArgb(100, 0, 0, 0)))
            {
                var rectSombra = new RectangleF(
                    (ancho - 700) / 2 + 3,
                    (alto / 2 - 80) + 3,
                    700,
                    140);
                g.DrawString("MUNDIAL 2026", fontGrande, brushSombra, rectSombra, stringFormat);
            }

            // Texto principal en blanco con efecto
            using (var brushBlanco = new SolidBrush(Color.White))
            {
                var rect = new RectangleF((ancho - 700) / 2, alto / 2 - 80, 700, 140);
                g.DrawString("MUNDIAL 2026", fontGrande, brushBlanco, rect, stringFormat);
            }

            // Texto secundario
            using (var brushDorado = new SolidBrush(Color.Gold))
            {
                var rectSub = new RectangleF(0, alto / 2 + 80, ancho, 50);
                g.DrawString("⚽ Gestión del Torneo ⚽", fontPequena, brushDorado, rectSub, stringFormat);
            }

            // ── Borde decorativo ───────────────────────────────────────────
            using (var penBorde = new Pen(Color.Gold, 2))
            {
                g.DrawRectangle(penBorde, 0, 0, ancho - 1, alto - 1);
            }

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
        }

        return bmp;
    }

    /// <summary>
    /// Aplica un fondo degradado al formulario.
    /// </summary>
    public static void AplicarFondoFormulario(Form form)
    {
        var fondo = CrearFondoMundial(form.Width, form.Height);
        form.BackgroundImage = fondo;
        form.BackgroundImageLayout = ImageLayout.Stretch;
    }

    /// <summary>
    /// Aplica un fondo sutil a un Panel.
    /// </summary>
    public static void AplicarFondoPanel(Panel panel, Color colorPrimario, Color colorSecundario)
    {
        using (var brush = new LinearGradientBrush(
            panel.ClientRectangle,
            colorPrimario,
            colorSecundario,
            45f))
        {
            var bmp = new Bitmap(panel.Width, panel.Height);
            using (var g = Graphics.FromImage(bmp))
            {
                g.FillRectangle(brush, panel.ClientRectangle);
            }
            panel.BackgroundImage = bmp;
        }
    }

    /// <summary>
    /// Estilo moderno para botones.
    /// </summary>
    public static void EstilizarBoton(Button btn, Color fondo, Color texto)
    {
        btn.BackColor = fondo;
        btn.ForeColor = texto;
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        btn.Cursor = Cursors.Hand;
        btn.FlatAppearance.MouseDownBackColor = DarkenColor(fondo, 0.2);
        btn.FlatAppearance.MouseOverBackColor = LightenColor(fondo, 0.2);
    }

    /// <summary>Oscurece un color.</summary>
    private static Color DarkenColor(Color color, double factor)
    {
        return Color.FromArgb(
            (int)(color.R * (1 - factor)),
            (int)(color.G * (1 - factor)),
            (int)(color.B * (1 - factor))
        );
    }

    /// <summary>Aclara un color.</summary>
    private static Color LightenColor(Color color, double factor)
    {
        return Color.FromArgb(
            Math.Min(255, (int)(color.R + (255 - color.R) * factor)),
            Math.Min(255, (int)(color.G + (255 - color.G) * factor)),
            Math.Min(255, (int)(color.B + (255 - color.B) * factor))
        );
    }
}
