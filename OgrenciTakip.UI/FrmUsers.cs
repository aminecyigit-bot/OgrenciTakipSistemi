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
        BackColor = UiTheme.PageBg;

        var topBar = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = UiTheme.PageBg };

        var btnNew = new SimpleButton { Text = "+ Yeni Kullanıcı" };
        btnNew.SetBounds(4, 8, 138, 34);
        btnNew.Cursor = Cursors.Hand;
        UiTheme.StyleFlatButton(btnNew, UiTheme.OrangeAccent, Color.White, new Font("Segoe UI", 9f, FontStyle.Bold));
        btnNew.Click += (_, _) => AddUser();

        var btnEditUserName = new SimpleButton { Text = "✏️ Adını Düzenle" };
        btnEditUserName.SetBounds(152, 8, 144, 34);
        btnEditUserName.Cursor = Cursors.Hand;
        UiTheme.StyleFlatButton(btnEditUserName, Color.FromArgb(30, 170, 120), Color.White, new Font("Segoe UI", 9f, FontStyle.Bold));
        btnEditUserName.Click += (_, _) => EditSelectedUserName();

        var btnDeleteUser = new SimpleButton { Text = "🗑️ Sil" };
        btnDeleteUser.SetBounds(306, 8, 88, 34);
        btnDeleteUser.Cursor = Cursors.Hand;
        UiTheme.StyleFlatButton(btnDeleteUser, UiTheme.LogoutRed, Color.White, new Font("Segoe UI", 9f, FontStyle.Bold));
        btnDeleteUser.Click += (_, _) => DeleteSelectedUser();

        var lblHint = new LabelControl
        {
            Text = "Satır sonundaki (i) simgesine tıklayarak kullanıcı detayını görüntüleyebilirsiniz.",
            Location = new Point(408, 16)
        };
        lblHint.Appearance.ForeColor = UiTheme.TextMuted;

        var btnRefresh = new CircularRefreshButton
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Location = new Point(topBar.Width - 40, 9)
        };
        btnRefresh.Click += (_, _) => LoadData();

        topBar.Controls.AddRange(new Control[] { btnNew, btnEditUserName, btnDeleteUser, lblHint, btnRefresh });

        var gridHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(4), BackColor = UiTheme.PageBg };
        _grid.Dock = DockStyle.Fill;
        _grid.MainView = _view;
        _grid.ViewCollection.Add(_view);
        _view.GridControl = _grid;
        _view.OptionsView.ShowGroupPanel = false;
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
        chk.EditValueChanged += (_, _) => _view.PostEditor();
        _grid.RepositoryItems.Add(chk);
        colActive.ColumnEdit = chk;
        _view.CellValueChanged += OnCellValueChanged;

        UiTheme.AttachCircularInfoColumn(_grid, _view, OpenUserDetail);

        _view.DoubleClick += (_, _) =>
        {
            var hit = _view.CalcHitInfo(_grid.PointToClient(Control.MousePosition));
            if (hit.InRow || hit.InRowCell) OpenUserDetail();
        };

        gridHost.Controls.Add(_grid);
        Controls.Add(gridHost);
        Controls.Add(topBar);
        Load += (_, _) => LoadData();
    }

    private void LoadData() => _grid.DataSource = _users.GetAll().ToList();

    private void OpenUserDetail()
    {
        if (_view.GetFocusedRow() is not UserListItem selected) return;
        using var dialog = FrmUserDetail.ForUserAccount(selected);
        dialog.ShowDialog(this);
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

    private void OnCellValueChanged(object sender, CellValueChangedEventArgs e)
    {
        if (e.Column.FieldName != nameof(UserListItem.IsActive)) return;
        if (_view.GetRow(e.RowHandle) is not UserListItem item) return;

        var result = _users.SetActive(item.Id, item.IsActive, _session.Id);
        if (!result.Success)
            XtraMessageBox.Show(result.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        BeginInvoke(new Action(LoadData));
    }
}
