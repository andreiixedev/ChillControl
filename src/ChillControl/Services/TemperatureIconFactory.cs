using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace AntecChillControl.Services;

/// <summary>Draws a rounded badge with the current temperature for the tray icon.</summary>
internal static class TemperatureIconFactory
{
    public static IntPtr Create(string text, int size, Color background)
    {
        try
        {
            size = Math.Clamp(size, 16, 64);

            using var bitmap = new Bitmap(size, size);
            using var graphics = Graphics.FromImage(bitmap);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            var padding = Math.Max(0.5f, size * 0.03f);
            var radius = size * 0.24f;
            using var path = RoundedRectangle(
                padding,
                padding,
                size - padding * 2,
                size - padding * 2,
                radius);
            using var backgroundBrush = new SolidBrush(background);
            graphics.FillPath(backgroundBrush, path);

            var fontSize = text.Length switch
            {
                >= 4 => size * 0.38f,
                3 => size * 0.46f,
                2 => size * 0.60f,
                _ => size * 0.66f
            };

            Font? font = null;
            try
            {
                // Shrink until the number fits the badge; the notification area is
                // only 16-24 px wide, so measuring beats guessing.
                var available = size * 0.84f;
                while (fontSize > 5f)
                {
                    font = new Font("Segoe UI", fontSize, FontStyle.Bold, GraphicsUnit.Pixel);
                    var measured = graphics.MeasureString(text, font);
                    if (measured.Width <= available && measured.Height <= available)
                        break;

                    font.Dispose();
                    font = null;
                    fontSize -= 0.5f;
                }

                font ??= new Font("Segoe UI", 5f, FontStyle.Bold, GraphicsUnit.Pixel);

                using var textBrush = new SolidBrush(Color.White);
                using var format = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center,
                    FormatFlags = StringFormatFlags.NoWrap
                };

                graphics.DrawString(
                    text,
                    font,
                    textBrush,
                    new RectangleF(0, 0, size, size),
                    format);

                return bitmap.GetHicon();
            }
            finally
            {
                font?.Dispose();
            }
        }
        catch
        {
            return IntPtr.Zero;
        }
    }

    private static GraphicsPath RoundedRectangle(float x, float y, float width, float height, float radius)
    {
        var path = new GraphicsPath();
        var diameter = radius * 2;

        path.AddArc(x, y, diameter, diameter, 180, 90);
        path.AddArc(x + width - diameter, y, diameter, diameter, 270, 90);
        path.AddArc(x + width - diameter, y + height - diameter, diameter, diameter, 0, 90);
        path.AddArc(x, y + height - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();

        return path;
    }
}
