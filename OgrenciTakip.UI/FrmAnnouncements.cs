using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using OgrenciTakip.Business.Services;

namespace OgrenciTakip.UI;

public sealed record AnnouncementDisplayRow(
    int Id,
    DateTime CreatedAt,
    string Audience,
    string Title,
    string Content);

public class FrmAnnouncements : XtraForm
{
    private readonly IPlannerService _planner;
    private readonly UserSession _session;

    private readonly GridControl _gridAnn = new();
    private readonly GridView _viewAnn = new();
    private readonly ComboBoxEdit _cmbAudience = new();
    private readonly TextEdit _txtAnnTitle = new();
    private readonly MemoEdit _txtAnnContent = new();

    public FrmAnnouncements(IPlannerService planner, UserSession session)
    {
        _planner = planner;
        _session = session;
        Text = "Duyurular";
        BackColor = UiTheme.PageBg;

        bool canPublish = _session.IsAdmin || _session.IsCoach;
        var header = new PanelControl { Dock = DockStyle.Top, Height = canPublish ? 172 : 44 };

        var lblHeader = new LabelControl { Text = "📢 Sistem Duyuruları", Location = new Point(12, 12) };
        lblHeader.Appearance.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        lblHeader.Appearance.ForeColor = UiTheme.NavyDark;
        header.Controls.Add(lblHeader);

        if (canPublish)
        {
            var lblAud = new LabelControl { Text = "Kime Hitaben:", Location = new Point(12, 46) };
            _cmbAudience.SetBounds(115, 42, 185, 26);
            _cmbAudience.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            _cmbAudience.Properties.Items.AddRange(new object[] { "Herkes", "Sadece Öğrenciler", "Sadece Koçlar" });
            _cmbAudience.SelectedIndex = 0;

            var lblTitle = new LabelControl { Text = "Başlık:", Location = new Point(314, 46) };
            _txtAnnTitle.SetBounds(366, 42, 300, 26);
            UiTheme.StyleInput(_txtAnnTitle, UiTheme.BorderSoft, Color.White);

            var lblBody = new LabelControl { Text = "Duyuru İçeriği:", Location = new Point(12, 78) };
            _txtAnnContent.SetBounds(115, 76, 551, 52);
            _txtAnnContent.Properties.ScrollBars = ScrollBars.Vertical;

            var btnPublish = new SimpleButton { Text = "📢 Duyuru Yayınla" };
            btnPublish.SetBounds(516, 134, 150, 28);
            UiTheme.StyleFlatButton(btnPublish, UiTheme.OrangeAccent, Color.White, new Font("Segoe UI", 9f, FontStyle.Bold));
            btnPublish.Click += (_, _) => PublishAnnouncement();

            header.Controls.AddRange(new Control[]
            {
                lblAud, _cmbAudience, lblTitle, _txtAnnTitle, lblBody, _txtAnnContent, btnPublish
            });
        }

        _gridAnn.Dock = DockStyle.Fill;
        _gridAnn.MainView = _viewAnn;
        _gridAnn.ViewCollection.Add(_viewAnn);
        _viewAnn.GridControl = _gridAnn;
        _viewAnn.OptionsBehavior.Editable = false;
        _viewAnn.OptionsView.ShowGroupPanel = false;
        _viewAnn.OptionsView.RowAutoHeight = true;

        var colDate = _viewAnn.Columns.AddVisible(nameof(AnnouncementDisplayRow.CreatedAt), "Tarih");
        colDate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        colDate.DisplayFormat.FormatString = "dd.MM.yyyy";

        _viewAnn.Columns.AddVisible(nameof(AnnouncementDisplayRow.Audience), "Hedef Kitle");

        var memoAnn = new RepositoryItemMemoEdit { WordWrap = true, ScrollBars = ScrollBars.None };
        _gridAnn.RepositoryItems.Add(memoAnn);

        var colTitle = _viewAnn.Columns.AddVisible(nameof(AnnouncementDisplayRow.Title), "Başlık");
        colTitle.ColumnEdit = memoAnn;

        var colContent = _viewAnn.Columns.AddVisible(nameof(AnnouncementDisplayRow.Content), "İçerik (Tam Metin)");
        colContent.ColumnEdit = memoAnn;

        Controls.Add(_gridAnn);
        Controls.Add(header);
        Load += (_, _) => LoadAnnouncements();
    }

    private void PublishAnnouncement()
    {
        string audience = _cmbAudience.Text;
        string rawTitle = (_txtAnnTitle.Text ?? string.Empty).Trim();
        if (rawTitle.Length < 2)
        {
            XtraMessageBox.Show("Lütfen duyuru başlığı girin.");
            return;
        }

        string taggedTitle = $"[{audience}] {rawTitle}";
        var res = _planner.AddAnnouncement(_session, taggedTitle, _txtAnnContent.Text);
        if (!res.Success)
        {
            XtraMessageBox.Show(res.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        _txtAnnTitle.Text = _txtAnnContent.Text = string.Empty;
        LoadAnnouncements();
    }

    private void LoadAnnouncements()
    {
        var raw = _planner.GetAnnouncements();
        var list = new List<AnnouncementDisplayRow>();

        foreach (var a in raw)
        {
            string audience = "Herkes";
            string cleanTitle = a.Title ?? string.Empty;

            if (cleanTitle.StartsWith("[") && cleanTitle.Contains("] "))
            {
                int end = cleanTitle.IndexOf("] ", StringComparison.Ordinal);
                audience = cleanTitle.Substring(1, end - 1);
                cleanTitle = cleanTitle.Substring(end + 2);
            }

            if (_session.IsStudent && audience == "Sadece Koçlar") continue;
            if (_session.IsCoach && audience == "Sadece Öğrenciler") continue;

            list.Add(new AnnouncementDisplayRow(a.Id, a.CreatedAt, audience, cleanTitle, a.Content));
        }

        _gridAnn.DataSource = list;
        _viewAnn.LayoutChanged();
    }
}
