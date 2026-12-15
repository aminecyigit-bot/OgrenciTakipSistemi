using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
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

    private static Bitmap? _watermarkLogo;

    private static Bitmap GetWatermarkLogo()
    {
        if (_watermarkLogo is not null) return _watermarkLogo;

        using var raw = Branding.CreateLogo(170);
        var faded = new Bitmap(raw.Width, raw.Height);
        using var g = Graphics.FromImage(faded);
        var matrix = new ColorMatrix { Matrix33 = 0.09f };
        using var attrs = new ImageAttributes();
        attrs.SetColorMatrix(matrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
        g.DrawImage(raw, new Rectangle(0, 0, raw.Width, raw.Height), 0, 0, raw.Width, raw.Height, GraphicsUnit.Pixel, attrs);

        _watermarkLogo = faded;
        return _watermarkLogo;
    }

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
        view.OptionsView.ShowVerticalLines = DefaultBoolean.False;
        view.OptionsView.ShowHorizontalLines = DefaultBoolean.True;
        view.OptionsView.EnableAppearanceEvenRow = true;
        view.OptionsView.ColumnAutoWidth = true;
        view.ScrollStyle = ScrollStyleFlags.LiveVertScroll;
        view.RowHeight = 36;
        view.ColumnPanelRowHeight = 38;

        view.Appearance.Empty.BackColor = Color.FromArgb(248, 249, 255);
        view.Appearance.Empty.Options.UseBackColor = true;

        view.Appearance.HeaderPanel.BackColor = Color.FromArgb(224, 230, 255);
        view.Appearance.HeaderPanel.ForeColor = NavyDark;
        view.Appearance.HeaderPanel.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        view.Appearance.HeaderPanel.TextOptions.HAlignment = HorzAlignment.Near;
        view.Appearance.HeaderPanel.Options.UseBackColor = true;
        view.Appearance.HeaderPanel.Options.UseForeColor = true;
        view.Appearance.HeaderPanel.Options.UseFont = true;
        view.Appearance.HeaderPanel.Options.UseTextOptions = true;

        view.Appearance.Row.BackColor = Color.White;
        view.Appearance.Row.ForeColor = TextMain;
        view.Appearance.Row.Font = new Font("Segoe UI", 9.5f);
        view.Appearance.Row.TextOptions.HAlignment = HorzAlignment.Near;
        view.Appearance.Row.Options.UseBackColor = true;
        view.Appearance.Row.Options.UseForeColor = true;
        view.Appearance.Row.Options.UseFont = true;
        view.Appearance.Row.Options.UseTextOptions = true;

        view.Appearance.EvenRow.BackColor = Color.FromArgb(244, 246, 255);
        view.Appearance.EvenRow.Options.UseBackColor = true;

        view.Appearance.FocusedRow.BackColor = Color.FromArgb(212, 222, 255);
        view.Appearance.FocusedRow.ForeColor = NavyDark;
        view.Appearance.FocusedRow.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        view.Appearance.FocusedRow.Options.UseBackColor = true;
        view.Appearance.FocusedRow.Options.UseForeColor = true;
        view.Appearance.FocusedRow.Options.UseFont = true;

        view.Appearance.HorzLine.BackColor = Color.FromArgb(226, 231, 250);
        view.Appearance.HorzLine.Options.UseBackColor = true;

        grid.Paint -= OnGridPaintWatermark;
        grid.Paint += OnGridPaintWatermark;

        grid.DataSourceChanged -= OnGridDataSourceChanged;
        grid.DataSourceChanged += OnGridDataSourceChanged;
    }

    // Satirlarin en sagina hafif saydam yuvarlak icinde 'i' detay ikonu ekler
        public static void AttachCircularDeleteColumn(GridControl grid, GridView view, Action onDeleteClick)
    {
        var colDel = view.Columns.AddVisible("RowDeleteIcon", "");
        colDel.Tag = "InfoIconCol";
        colDel.UnboundType = DevExpress.Data.UnboundColumnType.String;
        colDel.OptionsColumn.AllowEdit = false;
        colDel.OptionsColumn.AllowSort = DefaultBoolean.False;
        colDel.OptionsColumn.AllowMove = false;
        colDel.OptionsColumn.FixedWidth = true;
        colDel.Width = 42;
        colDel.MinWidth = 42;
        colDel.MaxWidth = 42;

        view.CustomDrawCell += (_, e) =>
        {
            if (e.Column != colDel) return;
            e.DefaultDraw();

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int d = 22;
            int cx = e.Bounds.X + (e.Bounds.Width - d) / 2;
            int cy = e.Bounds.Y + (e.Bounds.Height - d) / 2;
            var circleRect = new RectangleF(cx, cy, d, d);

            bool isFocused = e.RowHandle == view.FocusedRowHandle;
            using (var fill = new SolidBrush(Color.FromArgb(isFocused ? 65 : 28, 225, 72, 90)))
                g.FillEllipse(fill, circleRect);

            using (var pen = new Pen(Color.FromArgb(isFocused ? 175 : 95, 225, 72, 90), 1.3f))
                g.DrawEllipse(pen, circleRect);

            using var xPen = new Pen(Color.FromArgb(isFocused ? 235 : 175, 210, 52, 72), 1.7f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round
            };
            float m = 6.5f;
            g.DrawLine(xPen, cx + m, cy + m, cx + d - m, cy + d - m);
            g.DrawLine(xPen, cx + d - m, cy + m, cx + m, cy + d - m);

            e.Handled = true;
        };

        view.MouseMove += (_, e) =>
        {
            var hit = view.CalcHitInfo(e.Location);
            grid.Cursor = (hit.InRowCell && hit.Column == colDel) ? Cursors.Hand : Cursors.Default;
        };

        view.RowCellClick += (_, e) =>
        {
            if (e.Column == colDel && e.RowHandle >= 0)
            {
                view.FocusedRowHandle = e.RowHandle;
                onDeleteClick();
            }
        };
    }

    public static void AttachCircularInfoColumn(GridControl grid, GridView view, Action onDetailClick)
    {
        var colInfo = view.Columns.AddVisible("RowInfoIcon", "");
        colInfo.Tag = "InfoIconCol";
        colInfo.UnboundType = DevExpress.Data.UnboundColumnType.String;
        colInfo.OptionsColumn.AllowEdit = false;
        colInfo.OptionsColumn.AllowSort = DefaultBoolean.False;
        colInfo.OptionsColumn.AllowMove = false;
        colInfo.OptionsColumn.FixedWidth = true;
        colInfo.Width = 42;
        colInfo.MinWidth = 42;
        colInfo.MaxWidth = 42;

        view.CustomDrawCell += (_, e) =>
        {
            if (e.Column != colInfo) return;
            e.DefaultDraw();

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int d = 22;
            int cx = e.Bounds.X + (e.Bounds.Width - d) / 2;
            int cy = e.Bounds.Y + (e.Bounds.Height - d) / 2;
            var circleRect = new RectangleF(cx, cy, d, d);

            bool isFocused = e.RowHandle == view.FocusedRowHandle;
            using (var fill = new SolidBrush(Color.FromArgb(isFocused ? 72 : 34, 82, 92, 190)))
                g.FillEllipse(fill, circleRect);

            using (var pen = new Pen(Color.FromArgb(isFocused ? 170 : 95, 82, 92, 190), 1.3f))
                g.DrawEllipse(pen, circleRect);

            using var font = new Font("Georgia", 10.5f, FontStyle.Bold | FontStyle.Italic);
            using var txtBrush = new SolidBrush(Color.FromArgb(isFocused ? 235 : 165, 52, 62, 155));
            using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString("i", font, txtBrush, new RectangleF(cx, cy - 0.5f, d, d), sf);

            e.Handled = true;
        };

        view.MouseMove += (_, e) =>
        {
            var hit = view.CalcHitInfo(e.Location);
            grid.Cursor = (hit.InRowCell && hit.Column == colInfo) ? Cursors.Hand : Cursors.Default;
        };

        view.RowCellClick += (_, e) =>
        {
            if (e.Column == colInfo && e.RowHandle >= 0)
            {
                view.FocusedRowHandle = e.RowHandle;
                onDetailClick();
            }
        };
    }

    private static void OnGridPaintWatermark(object? sender, PaintEventArgs e)
    {
        if (sender is not GridControl grid || grid.MainView is not GridView view) return;

        int headerH = view.ColumnPanelRowHeight > 0 ? view.ColumnPanelRowHeight : 38;
        int rowsH = view.DataRowCount * (view.RowHeight > 0 ? view.RowHeight : 36);
        int freeTop = headerH + rowsH + 12;
        int freeHeight = grid.ClientSize.Height - freeTop;

        if (freeHeight < 110) return;

        var logo = GetWatermarkLogo();
        int drawSize = Math.Min(150, freeHeight - 24);
        int x = (grid.ClientSize.Width - drawSize) / 2;
        int y = freeTop + (freeHeight - drawSize) / 2 - 10;

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.DrawImage(logo, new Rectangle(x, y, drawSize, drawSize));

        using var brush = new SolidBrush(Color.FromArgb(32, 62, 70, 160));
        using var font = new Font("Segoe UI", 10f, FontStyle.Bold);
        using var sf = new StringFormat { Alignment = StringAlignment.Center };
        e.Graphics.DrawString($"{Branding.AppName}  •  {Branding.Tagline}", font, brush,
            new RectangleF(0, y + drawSize + 4, grid.ClientSize.Width, 24), sf);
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

        // Yatay kaydirma cizgisi olmadan ekrana tam sigdirma
        view.OptionsView.ColumnAutoWidth = true;
        view.ScrollStyle = ScrollStyleFlags.LiveVertScroll;

        foreach (GridColumn col in view.Columns)
        {
            if (Equals(col.Tag, "InfoIconCol"))
            {
                col.OptionsColumn.FixedWidth = true;
                col.Width = 42;
                col.VisibleIndex = view.Columns.Count - 1;
                continue;
            }

            if (Equals(col.Tag, "ActionCol"))
            {
                col.OptionsColumn.FixedWidth = true;
                col.Width = 88;
                continue;
            }

            Type raw = col.ColumnType ?? typeof(object);
            Type type = Nullable.GetUnderlyingType(raw) ?? raw;
            string field = col.FieldName ?? string.Empty;
            string caption = col.Caption ?? field;

            // Baslik ve hucre hizalamasi: Sayisal veriler dahil hepsi SOLA hizali
            col.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Near;
            col.AppearanceHeader.Options.UseTextOptions = true;
            col.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Near;
            col.AppearanceCell.Options.UseTextOptions = true;

            if (type == typeof(bool))
            {
                col.OptionsColumn.FixedWidth = true;
                col.Width = 64;
            }
            else if (type == typeof(DateTime))
            {
                col.OptionsColumn.FixedWidth = true;
                col.Width = field.Contains("Created", StringComparison.OrdinalIgnoreCase) ? 132 : 104;
            }
            else if (type == typeof(int) || type == typeof(long) || type == typeof(double) || type == typeof(decimal))
            {
                col.OptionsColumn.FixedWidth = true;
                col.Width = Math.Clamp(caption.Length * 9 + 22, 74, 130);
            }
            else if (field.Contains("Number", StringComparison.OrdinalIgnoreCase) || field.Contains("Role", StringComparison.OrdinalIgnoreCase))
            {
                col.OptionsColumn.FixedWidth = true;
                col.Width = 108;
            }
            else if (field.Contains("Email", StringComparison.OrdinalIgnoreCase))
            {
                col.OptionsColumn.FixedWidth = false;
                col.MinWidth = 175;
                col.Width = 215;
            }
            else
            {
                col.OptionsColumn.FixedWidth = false;
                col.MinWidth = 90;
                col.Width = 165;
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
