using System.Drawing.Drawing2D;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;

namespace OgrenciTakip.UI;

public static class UiTheme
{
    public static readonly Color Sidebar = Color.FromArgb(62, 70, 160);
    public static readonly Color SidebarDark = Color.FromArgb(48, 55, 135);
    public static readonly Color MenuText = Color.FromArgb(222, 227, 255);
    public static readonly Color LogoutRed = Color.FromArgb(225, 72, 90);
    public static readonly Color NavyDark = Color.FromArgb(40, 48, 100);
    public static readonly Color NavySoft = Color.FromArgb(82, 92, 190);
    public static readonly Color OrangeAccent = Color.FromArgb(242, 105, 70);
    public static readonly Color PageBg = Color.FromArgb(238, 241, 255);
    public static readonly Color BorderSoft = Color.FromArgb(212, 219, 245);
    public static readonly Color TextMain = Color.FromArgb(40, 48, 100);
    public static readonly Color TextMuted = Color.FromArgb(96, 106, 150);

    private static readonly string[] LongTextHints =
        { "Text", "Note", "Summary", "Explanation", "Content", "Message", "Description", "NextGoal", "Students", "Coaches", "Title" };

    public static void ApplyRoundCorners(Control control, int radius = 16) { }

    public static void StyleFlatButton(SimpleButton btn, Color backColor, Color foreColor, Font font)
    {
        btn.LookAndFeel.UseDefaultLookAndFeel = false;
        btn.LookAndFeel.Style = LookAndFeelStyle.Flat;
        btn.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        btn.AllowFocus = false;
        btn.Appearance.BackColor = backColor;
        btn.Appearance.ForeColor = foreColor;
        btn.Appearance.Font = font;
        btn.Appearance.Options.UseBackColor = true;
        btn.Appearance.Options.UseForeColor = true;
        btn.Appearance.Options.UseFont = true;
        btn.AppearanceHovered.BackColor = backColor;
        btn.AppearanceHovered.ForeColor = foreColor;
        btn.AppearanceHovered.Options.UseBackColor = true;
        btn.AppearanceHovered.Options.UseForeColor = true;
        btn.AppearancePressed.BackColor = backColor;
        btn.AppearancePressed.ForeColor = foreColor;
        btn.AppearancePressed.Options.UseBackColor = true;
        btn.AppearancePressed.Options.UseForeColor = true;
    }

    public static GraphicsPath CreateRoundPath(Rectangle rect, int radius)
    {
        int d = Math.Max(2, radius * 2);
        var path = new GraphicsPath();
        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    public static void StyleGrid(GridControl grid, GridView view)
    {
        grid.LookAndFeel.UseDefaultLookAndFeel = false;
        grid.LookAndFeel.Style = LookAndFeelStyle.Flat;

        view.OptionsView.ShowIndicator = false;
        view.OptionsView.ShowVerticalLines = DevExpress.Utils.DefaultBoolean.False;
        view.OptionsView.ShowHorizontalLines = DevExpress.Utils.DefaultBoolean.True;
        view.OptionsView.EnableAppearanceEvenRow = true;
        view.RowHeight = 36;
        view.ColumnPanelRowHeight = 38;

        view.Appearance.HeaderPanel.BackColor = Color.FromArgb(226, 231, 255);
        view.Appearance.HeaderPanel.ForeColor = NavyDark;
        view.Appearance.HeaderPanel.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        view.Appearance.HeaderPanel.Options.UseBackColor = true;
        view.Appearance.HeaderPanel.Options.UseForeColor = true;
        view.Appearance.HeaderPanel.Options.UseFont = true;

        view.Appearance.Row.BackColor = Color.White;
        view.Appearance.Row.ForeColor = TextMain;
        view.Appearance.Row.Font = new Font("Segoe UI", 9.5f);
        view.Appearance.Row.Options.UseBackColor = true;
        view.Appearance.Row.Options.UseForeColor = true;
        view.Appearance.Row.Options.UseFont = true;

        view.Appearance.EvenRow.BackColor = Color.FromArgb(245, 247, 255);
        view.Appearance.EvenRow.Options.UseBackColor = true;

        view.Appearance.FocusedRow.BackColor = Color.FromArgb(214, 224, 255);
        view.Appearance.FocusedRow.ForeColor = NavyDark;
        view.Appearance.FocusedRow.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        view.Appearance.FocusedRow.Options.UseBackColor = true;
        view.Appearance.FocusedRow.Options.UseForeColor = true;
        view.Appearance.FocusedRow.Options.UseFont = true;

        view.Appearance.HorzLine.BackColor = Color.FromArgb(226, 231, 250);
        view.Appearance.HorzLine.Options.UseBackColor = true;

        // Veri her degistiginde sutun genisliklerini otomatik duzenle
        grid.DataSourceChanged -= OnGridDataSourceChanged;
        grid.DataSourceChanged += OnGridDataSourceChanged;
    }

    private static void OnGridDataSourceChanged(object? sender, EventArgs e)
    {
        if (sender is GridControl grid && grid.MainView is GridView view)
            AutoLayoutColumns(grid, view);
    }

    public static void AutoLayoutGridsRecursive(Control root)
    {
        foreach (Control c in root.Controls)
        {
            if (c is GridControl grid && grid.MainView is GridView view)
                AutoLayoutColumns(grid, view);
            if (c.HasChildren)
                AutoLayoutGridsRecursive(c);
        }
    }

    public static void AutoLayoutColumns(GridControl grid, GridView view)
    {
        if (view.Columns.Count == 0) return;

        bool compactRows = Equals(grid.Tag, "CompactRows");

        view.OptionsView.ColumnAutoWidth = true;
        view.OptionsView.RowAutoHeight = !compactRows;
        if (compactRows)
            view.RowHeight = 36;

        RepositoryItemMemoEdit? memo = null;

        foreach (GridColumn col in view.Columns)
        {
            if (Equals(col.Tag, "ActionCol"))
            {
                col.OptionsColumn.FixedWidth = true;
                col.Width = 96;
                continue;
            }

            Type raw = col.ColumnType ?? typeof(object);
            Type type = Nullable.GetUnderlyingType(raw) ?? raw;
            string field = col.FieldName ?? string.Empty;

            if (type == typeof(DateTime))
            {
                col.OptionsColumn.FixedWidth = true;
                col.Width = 110;
            }
            else if (type == typeof(bool))
            {
                col.OptionsColumn.FixedWidth = true;
                col.Width = 68;
            }
            else if (type == typeof(int) || type == typeof(long) || type == typeof(double) || type == typeof(decimal))
            {
                col.OptionsColumn.FixedWidth = true;
                col.Width = 95;
            }
            else if (type == typeof(string) && LongTextHints.Any(h => field.Contains(h, StringComparison.OrdinalIgnoreCase)))
            {
                col.OptionsColumn.FixedWidth = false;
                col.Width = 420;
                if (!compactRows && col.ColumnEdit is null)
                {
                    if (memo is null)
                    {
                        memo = new RepositoryItemMemoEdit { WordWrap = true, ScrollBars = ScrollBars.None };
                        grid.RepositoryItems.Add(memo);
                    }
                    col.ColumnEdit = memo;
                }
            }
            else
            {
                col.OptionsColumn.FixedWidth = false;
                col.Width = 160;
            }
        }

        view.LayoutChanged();
    }

    public static void StyleInput(TextEdit edit, Color borderColor, Color backColor)
    {
        edit.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
        edit.Properties.Appearance.BackColor = backColor;
        edit.Properties.Appearance.ForeColor = TextMain;
        edit.Properties.Appearance.Font = new Font("Segoe UI", 10.5f);
        edit.Properties.Appearance.BorderColor = borderColor;
        edit.Properties.Appearance.Options.UseBackColor = true;
        edit.Properties.Appearance.Options.UseForeColor = true;
        edit.Properties.Appearance.Options.UseFont = true;
        edit.Properties.Appearance.Options.UseBorderColor = true;
    }
}

// Tiklandiginda 360 derece donen kucuk yuvarlak yenileme butonu
public sealed class CircularRefreshButton : Control
{
    private readonly System.Windows.Forms.Timer _animTimer = new() { Interval = 16 };
    private float _angle;
    private bool _hovered;

    public CircularRefreshButton()
    {
        Size = new Size(34, 34);
        Cursor = Cursors.Hand;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                 | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;

        var tip = new ToolTip();
        tip.SetToolTip(this, "Listeyi Yenile");

        _animTimer.Tick += (_, _) =>
        {
            _angle += 24f;
            if (_angle >= 360f)
            {
                _angle = 0f;
                _animTimer.Stop();
            }
            Invalidate();
        };
    }

    protected override void OnMouseEnter(EventArgs e) { _hovered = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hovered = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnClick(EventArgs e)
    {
        _angle = 12f;
        _animTimer.Start();
        base.OnClick(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var rect = new RectangleF(1.5f, 1.5f, Width - 3f, Height - 3f);
        using (var bg = new SolidBrush(_hovered ? UiTheme.OrangeAccent : UiTheme.NavySoft))
            g.FillEllipse(bg, rect);

        g.TranslateTransform(Width / 2f, Height / 2f);
        g.RotateTransform(_angle);

        float r = Width * 0.25f;
        using var pen = new Pen(Color.White, 2.2f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        g.DrawArc(pen, -r, -r, r * 2, r * 2, 35f, 285f);

        // Ok ucu (320 derece noktasinda)
        double rad = 320.0 * Math.PI / 180.0;
        float tipX = (float)(r * Math.Cos(rad));
        float tipY = (float)(r * Math.Sin(rad));
        using var arrow = new SolidBrush(Color.White);
        g.FillPolygon(arrow, new[]
        {
            new PointF(tipX + 3.5f, tipY + 1.5f),
            new PointF(tipX - 3.5f, tipY + 2.5f),
            new PointF(tipX - 0.5f, tipY - 4.0f)
        });

        g.ResetTransform();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _animTimer.Dispose();
        base.Dispose(disposing);
    }
}