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
        ClientSize = new Size(920, 500);
        StartPosition = FormStartPosition.CenterParent;

        var btnNew = new SimpleButton { Text = "+ Yeni Kullanıcı" };
        btnNew.SetBounds(10, 10, 138, 34);
        UiTheme.StyleFlatButton(btnNew, UiTheme.OrangeAccent, Color.White, new Font("Segoe UI", 9f, FontStyle.Bold));
        btnNew.Click += (s, e) => AddUser();

        var btnRefresh = new CircularRefreshButton { Location = new Point(156, 10) };
        btnRefresh.Click += (s, e) => LoadData();

        var btnEditUserName = new SimpleButton { Text = "✏️ Adını Düzenle" };
        btnEditUserName.SetBounds(200, 10, 150, 34);
        UiTheme.StyleFlatButton(btnEditUserName, Color.FromArgb(30, 170, 120), Color.White, new Font("Segoe UI", 9f, FontStyle.Bold));
        btnEditUserName.Click += (s, e) => EditSelectedUserName();

        var lblHint = new LabelControl
        {
            Text = "İpucu: Hesabı aktif/pasif yapmak için Aktif sütunundaki kutucuğa tıklayın.",
            Location = new Point(464, 19)
        };
        lblHint.Appearance.ForeColor = UiTheme.TextMuted;

        _grid.MainView = _view;
        _grid.ViewCollection.Add(_view);
        _view.GridControl = _grid;
        _grid.SetBounds(10, 54, 900, 436);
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

        foreach (GridColumn column in _view.Columns)
            column.OptionsColumn.AllowEdit = false;
        colActive.OptionsColumn.AllowEdit = true;

        var chk = new RepositoryItemCheckEdit();
        chk.EditValueChanged += (s, e) => _view.PostEditor();
        _grid.RepositoryItems.Add(chk);
        colActive.ColumnEdit = chk;
        _view.CellValueChanged += OnCellValueChanged;

        var btnDeleteUser = new SimpleButton { Text = "🗑️ Sil" };
        btnDeleteUser.SetBounds(360, 10, 92, 34);
        UiTheme.StyleFlatButton(btnDeleteUser, UiTheme.LogoutRed, Color.White, new Font("Segoe UI", 9f, FontStyle.Bold));
        btnDeleteUser.Click += (s, e) => DeleteSelectedUser();
        Controls.AddRange(new Control[] { btnNew, btnRefresh, btnEditUserName, btnDeleteUser, lblHint, _grid });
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

    private void EditSelectedUserName()
    {
        if (_view.GetFocusedRow() is not UserListItem selected)
        {
            XtraMessageBox.Show("Önce listeden bir kullanıcı seçin.");
            return;
        }

        string? newName = XtraInputBox.Show("Yeni Ad Soyad bilgisini girin:", "Kullanıcı Adını Düzenle", selected.FullName);
        if (string.IsNullOrWhiteSpace(newName) || newName.Trim() == selected.FullName) return;

        var res = _users.UpdateUser(_session, selected.Id, newName);
        if (!res.Success)
            XtraMessageBox.Show(res.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        else
            LoadData();
    }

    private void OnCellValueChanged(object sender, CellValueChangedEventArgs e)
    {
        if (e.Column.FieldName != nameof(UserListItem.IsActive)) return;
        if (_view.GetRow(e.RowHandle) is not UserListItem item) return;

        var result = _users.SetActive(item.Id, item.IsActive, _session.Id);
        if (!result.Success)
            XtraMessageBox.Show(result.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        BeginInvoke(new Action(LoadData));
    }

    private void DeleteSelectedUser()
    {
        if (_view.GetFocusedRow() is not UserListItem selected)
        {
            XtraMessageBox.Show("Önce listeden bir kullanıcı seçin.");
            return;
        }
        if (XtraMessageBox.Show($"'{selected.FullName}' kullanıcısını silmek istediğinize emin misiniz?", "Silme Onayı",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        var res = _users.DeleteUser(_session, selected.Id);
        if (!res.Success)
            XtraMessageBox.Show(res.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        else
            LoadData();
    }
}
