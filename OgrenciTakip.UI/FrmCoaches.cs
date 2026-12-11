using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using OgrenciTakip.Business.Services;

namespace OgrenciTakip.UI;

// Yönetici için koç listesi: her koçun öğrenci sayısı ve öğrencileri.
public class FrmCoaches : XtraForm
{
    private readonly IStudentService _students;
    private readonly UserSession _session;
    private readonly GridControl _grid = new();
    private readonly GridView _view = new();

    public FrmCoaches(IStudentService students, UserSession session)
    {
        _students = students;
        _session = session;

        Text = "Koçlar";
        ClientSize = new Size(900, 480);
        StartPosition = FormStartPosition.CenterParent;

        var btnRefresh = new SimpleButton { Text = "Yenile" };
        btnRefresh.SetBounds(10, 10, 100, 32);
        btnRefresh.Click += (s, e) => LoadData();

        var lblHint = new LabelControl
        {
            Text = "Koç atamak için Öğrenciler ekranını kullanın. Yeni koç eklemek için Kullanıcı Yönetimi.",
            Location = new Point(130, 18)
        };

        _grid.MainView = _view;
        _grid.ViewCollection.Add(_view);
        _view.GridControl = _grid;
        _grid.SetBounds(10, 52, 880, 418);
        _grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _view.OptionsBehavior.Editable = false;
        _view.OptionsView.ShowGroupPanel = false;
        _view.OptionsView.ColumnAutoWidth = true;
        _view.Columns.AddVisible(nameof(CoachListItem.FullName), "Koç");
        _view.Columns.AddVisible(nameof(CoachListItem.Email), "E-posta");
        _view.Columns.AddVisible(nameof(CoachListItem.IsActive), "Aktif");
        _view.Columns.AddVisible(nameof(CoachListItem.StudentCount), "Öğrenci Sayısı");
        _view.Columns.AddVisible(nameof(CoachListItem.Students), "Öğrenciler");

        Controls.AddRange(new Control[] { btnRefresh, lblHint, _grid });
        Load += (s, e) => LoadData();
    }

    private void LoadData()
    {
        _grid.DataSource = _students.GetCoaches(_session).ToList();
    }
}
