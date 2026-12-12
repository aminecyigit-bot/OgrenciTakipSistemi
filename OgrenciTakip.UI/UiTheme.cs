using System.Drawing.Drawing2D;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace OgrenciTakip.UI;

public static class UiTheme
{
    public static readonly Color NavyDark = Color.FromArgb(66, 74, 128);
    public static readonly Color NavySoft = Color.FromArgb(82, 91, 150);
    public static readonly Color OrangeAccent = Color.FromArgb(230, 120, 85);
    public static readonly Color PageBg = Color.FromArgb(246, 246, 251);
    public static readonly Color BorderSoft = Color.FromArgb(222, 228, 238);
    public static readonly Color TextMain = Color.FromArgb(48, 56, 90);
    public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);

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

        view.Appearance.HeaderPanel.BackColor = Color.FromArgb(236, 240, 248);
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

        view.Appearance.EvenRow.BackColor = Color.FromArgb(249, 250, 253);
        view.Appearance.EvenRow.Options.UseBackColor = true;

        view.Appearance.FocusedRow.BackColor = Color.FromArgb(230, 235, 252);
        view.Appearance.FocusedRow.ForeColor = NavyDark;
        view.Appearance.FocusedRow.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        view.Appearance.FocusedRow.Options.UseBackColor = true;
        view.Appearance.FocusedRow.Options.UseForeColor = true;
        view.Appearance.FocusedRow.Options.UseFont = true;

        view.Appearance.HorzLine.BackColor = Color.FromArgb(234, 238, 245);
        view.Appearance.HorzLine.Options.UseBackColor = true;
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
