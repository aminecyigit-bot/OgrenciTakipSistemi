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
    // Canlı ama göz yormayan palet. Renkleri değiştirmek istersen sadece burayı düzenle.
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

    // Bu alan adlarını içeren metin sütunları geniş ve çok satırlı gösterilir.
    private static readonly string[] LongTextHints =
        { "Text", "Note", "Summary", "Explanation", "Content", "Message", "Description", "NextGoal", "Students", "Coaches" };

    // Region kesimi kontrolleri gizleyebildiği için güvenli no-op olarak bırakıldı
    public static void ApplyRoundCorners(Control control, int radius = 16)
    {
    }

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
        view.RowHeight = 34;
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
    }

    // Bölüm açıldıktan (veri yüklendikten) sonra tüm tabloların sütun düzenini kurar.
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

    // Tarih/sayı/kutucuk sütunları sabit dar; uzun metin sütunları geniş ve çok satırlı;
    // geri kalanı esnek. Pencere ya da yan menü boyutu değişince sadece esnek sütunlar orantılı genişler.
    public static void AutoLayoutColumns(GridControl grid, GridView view)
    {
        if (view.Columns.Count == 0) return;

        view.OptionsView.ColumnAutoWidth = true;
        view.OptionsView.RowAutoHeight = true;

        RepositoryItemMemoEdit? memo = null;

        foreach (GridColumn col in view.Columns)
        {
            Type raw = col.ColumnType ?? typeof(object);
            Type type = Nullable.GetUnderlyingType(raw) ?? raw;
            string field = col.FieldName ?? string.Empty;

            if (type == typeof(DateTime))
            {
                col.OptionsColumn.FixedWidth = true;
                col.Width = 112;
            }
            else if (type == typeof(bool))
            {
                col.OptionsColumn.FixedWidth = true;
                col.Width = 72;
            }
            else if (type == typeof(int) || type == typeof(long) || type == typeof(double) || type == typeof(decimal))
            {
                col.OptionsColumn.FixedWidth = true;
                col.Width = 100;
            }
            else if (type == typeof(string) && LongTextHints.Any(h => field.Contains(h, StringComparison.OrdinalIgnoreCase)))
            {
                col.OptionsColumn.FixedWidth = false;
                col.Width = 460;
                if (col.ColumnEdit is null)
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
                col.Width = 180;
            }
        }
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
