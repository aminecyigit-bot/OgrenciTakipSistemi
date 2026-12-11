using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using OgrenciTakip.Business.Services;

namespace OgrenciTakip.UI;

public class FrmUsers : XtraForm
{
    private readonly IUserService _users;
    private readonly IAuthService _auth;
    private readonly UserSession _session;
    private readonly GridControl _grid = new();
    private readonly GridView _view = new();

    public FrmUsers(IUserService users, IAuthService auth, UserSession session)
    {
        _users = users;
        _auth = auth;
        _session = session;

        Text = "Kullanıcı Yönetimi";
        ClientSize = new Size(860, 480);
        StartPosition = FormStartPosition.CenterParent;

        var btnNew = new SimpleButton { Text = "Yeni Kullanıcı" };
        btnNew.SetBounds(10, 10, 130, 32);
        btnNew.Click += (s, e) => AddUser();

        var btnRefresh = new SimpleButton { Text = "Yenile" };
        btnRefresh.SetBounds(150, 10, 100, 32);
        btnRefresh.Click += (s, e) => LoadData();

        var lblHint = new LabelControl
        {
            Text = "İpucu: Hesabı aktif/pasif yapmak için Aktif sütunundaki kutucuğa tıklayın.",
            Location = new Point(270, 18)
        };

        _grid.MainView = _view;
        _grid.ViewCollection.Add(_view);
        _view.GridControl = _grid;
        _grid.SetBounds(10, 52, 840, 418);
        _grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

        _view.OptionsView.ShowGroupPanel = false;
        _view.OptionsView.ColumnAutoWidth = true;
        _view.OptionsBehavior.EditorShowMode = DevExpress.Utils.EditorShowMode.MouseDown;

        _view.Columns.AddVisible(nameof(UserListItem.FullName), "Ad Soyad");
        _view.Columns.AddVisible(nameof(UserListItem.Email), "E-posta");
        _view.Columns.AddVisible(nameof(UserListItem.Role), "Rol");
        _view.Columns.AddVisible(nameof(UserListItem.StudentNumber), "Öğrenci No");
        GridColumn colActive = _view.Columns.AddVisible(nameof(UserListItem.IsActive), "Aktif");
        GridColumn colCreated = _view.Columns.AddVisible(nameof(UserListItem.CreatedAt), "Kayıt Tarihi");
        colCreated.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        colCreated.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";

        // Sadece Aktif sütunu düzenlenebilir (kutucuk).
        foreach (GridColumn column in _view.Columns)
            column.OptionsColumn.AllowEdit = false;
        colActive.OptionsColumn.AllowEdit = true;

        var chk = new RepositoryItemCheckEdit();
        chk.EditValueChanged += (s, e) => _view.PostEditor();
        _grid.RepositoryItems.Add(chk);
        colActive.ColumnEdit = chk;
        _view.CellValueChanged += OnCellValueChanged;

        Controls.AddRange(new Control[] { btnNew, btnRefresh, lblHint, _grid });
        Load += (s, e) => LoadData();
    }

    private void LoadData()
    {
        _grid.DataSource = _users.GetAll().ToList();
    }

    private void AddUser()
    {
        using var form = new FrmUserEdit(_auth);
        if (form.ShowDialog(this) == DialogResult.OK)
            LoadData();
    }

    private void OnCellValueChanged(object sender, CellValueChangedEventArgs e)
    {
        if (e.Column.FieldName != nameof(UserListItem.IsActive)) return;
        if (_view.GetRow(e.RowHandle) is not UserListItem item) return;

        var result = _users.SetActive(item.Id, item.IsActive, _session.Id);
        if (!result.Success)
            XtraMessageBox.Show(result.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        // Listeyi veritabanındaki gerçek durumla yenile (hata olduysa kutucuk eski haline döner).
        BeginInvoke(new Action(LoadData));
    }
}
