using System.ComponentModel;
using System.Drawing.Drawing2D;
using ELibrary.Core;

namespace ELibrary.App.Controls;

/// <summary>
/// Un grafic cu bare desenat cu GDI+ (System.Drawing): axele, liniile ajutatoare,
/// barele si etichetele. Controlul isi deseneaza singur continutul in OnPaint.
/// </summary>
public class BarChart : Control
{
    private IReadOnlyList<string> _labels = [];
    private IReadOnlyList<double> _values = [];
    private int _hover = -1;   // bara de sub mouse, evidentiata

    public BarChart()
    {
        // desenare fara palpaire: totul se deseneaza intr-o imagine din memorie, apoi se copiaza pe ecran
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        BackColor = Color.White;
    }

    // Category, Description: cum apar proprietatile in fereastra Properties a designerului.
    // DefaultValue: designerul scrie proprietatea in *.Designer.cs doar daca difera de valoarea implicita.
    [Category("Grafic"), Description("Culoarea barelor."), DefaultValue(typeof(Color), "46, 117, 182")]
    public Color BarColor { get; set; } = Color.FromArgb(46, 117, 182);

    [Category("Grafic"), Description("Formatul valorilor afisate deasupra barelor (N0, N2...)."), DefaultValue("N0")]
    public string ValueFormat { get; set; } = "N0";

    /// <summary>Datele graficului: cate o eticheta si o valoare pentru fiecare bara.</summary>
    public void SetData(IReadOnlyList<string> labels, IReadOnlyList<double> values)
    {
        if (labels.Count != values.Count) throw new ArgumentException("Fiecare bară are o etichetă și o valoare.");
        _labels = labels;
        _values = values;
        _hover = -1;
        Invalidate();   // cere redesenarea: Windows va apela OnPaint
    }

    // zona barelor: spatiu la stanga pentru valorile axei si jos pentru etichete
    private Rectangle PlotArea => new(50, Font.Height + 16, Math.Max(1, Width - 66), Math.Max(1, Height - Font.Height * 3 - 30));

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        if (!string.IsNullOrEmpty(Text))
        {
            using var titleFont = new Font(Font, FontStyle.Bold);
            g.DrawString(Text, titleFont, Brushes.Black, 8, 4);
        }
        if (_values.Count == 0)
        {
            TextRenderer.DrawText(g, "Nu există date pentru perioada aleasă.", Font, ClientRectangle, Color.Gray);
            return;
        }

        Rectangle plot = PlotArea;
        (double max, double step) = ChartScale.Nice(_values.Max());

        // liniile ajutatoare orizontale si valorile lor
        using var gridPen = new Pen(Color.Gainsboro);
        using var axisPen = new Pen(Color.DimGray);
        using var right = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
        for (double v = 0; v <= max + step / 2; v += step)
        {
            float y = plot.Bottom - (float)(v / max * plot.Height);
            g.DrawLine(v == 0 ? axisPen : gridPen, plot.Left, y, plot.Right, y);
            g.DrawString(v.ToString(step < 1 ? "N1" : "N0"), Font, Brushes.DimGray, new RectangleF(0, y - 10, plot.Left - 6, 20), right);
        }

        // barele, cu valoarea deasupra si eticheta dedesubt
        float slot = (float)plot.Width / _values.Count;
        float barWidth = Math.Max(2, slot * 0.65f);
        using var barBrush = new SolidBrush(BarColor);
        using var hoverBrush = new SolidBrush(ControlPaint.Dark(BarColor));
        using var center = new StringFormat { Alignment = StringAlignment.Center };
        for (int i = 0; i < _values.Count; i++)
        {
            float height = (float)(_values[i] / max * plot.Height);
            var bar = new RectangleF(plot.Left + i * slot + (slot - barWidth) / 2, plot.Bottom - height, barWidth, height);
            g.FillRectangle(i == _hover ? hoverBrush : barBrush, bar);

            g.DrawString(_values[i].ToString(ValueFormat), Font, Brushes.Black,
                new RectangleF(bar.X - 10, bar.Y - Font.Height - 2, bar.Width + 20, Font.Height), center);
            g.DrawString(_labels[i], Font, Brushes.Black,
                new RectangleF(plot.Left + i * slot, plot.Bottom + 4, slot, Font.Height * 2 + 4), center);
        }
    }

    // bara de sub mouse se evidentiaza
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        Rectangle plot = PlotArea;
        int index = _values.Count == 0 || e.X < plot.Left || e.X >= plot.Right
            ? -1
            : (int)((e.X - plot.Left) / ((float)plot.Width / _values.Count));
        if (index != _hover)
        {
            _hover = index;
            Invalidate();
        }
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _hover = -1;
        Invalidate();
    }

    // textul (titlul graficului) se deseneaza in OnPaint: la schimbare, redesenam
    protected override void OnTextChanged(EventArgs e)
    {
        base.OnTextChanged(e);
        Invalidate();
    }
}
