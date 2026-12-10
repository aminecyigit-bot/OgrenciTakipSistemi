using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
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
        ClientSize = new Size(780, 480);
        StartPosition = FormStartPosition.CenterParent;

        var btnNew = new SimpleButton { Text = "Yeni Kullanıcı" };
        btnNew.SetBounds(10, 10, 130, 32);
        btnNew.Click += (s, e) => AddUser();

        var btnToggle = new SimpleButton { Text = "Aktif / Pasif Yap" };
        btnToggle.SetBounds(150, 10, 150, 32);
        btnToggle.Click += (s, e) => ToggleActive();

        var btnRefresh = new SimpleButton { Text = "Yenile" };
        btnRefresh.SetBounds(310, 10, 100, 32);
        btnRefresh.Click += (s, e) => LoadData();

        _grid.MainView = _view;
        _grid.ViewCollection.Add(_view);
        _view.GridControl = _grid;
        _grid.SetBounds(10, 52, 760, 418);
        _grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

        _view.OptionsBehavior.Editable = false;
        _view.OptionsView.ShowGroupPanel = false;
        _view.OptionsView.ColumnAutoWidth = true;
        _view.Columns.AddVisible(nameof(UserListItem.FullName), "Ad Soyad");
        _view.Columns.AddVisible(nameof(UserListItem.Email), "E-posta");
        _view.Columns.AddVisible(nameof(UserListItem.Role), "Rol");
        _view.Columns.AddVisible(nameof(UserListItem.IsActive), "Aktif");
        _view.Columns.AddVisible(nameof(UserListItem.CreatedAt), "Kayıt Tarihi");

        Controls.AddRange(new Control[] { btnNew, btnToggle, btnRefresh, _grid });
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

    private void ToggleActive()
    {
        if (_view.GetFocusedRow() is not UserListItem item)
        {
            XtraMessageBox.Show("Önce listeden bir kullanıcı seçin.");
            return;
        }

        var result = _users.SetActive(item.Id, !item.IsActive, _session.Id);
        if (!result.Success)
            XtraMessageBox.Show(result.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        LoadData();
    }
}
