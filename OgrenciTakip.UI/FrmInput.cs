using DevExpress.XtraEditors;

namespace OgrenciTakip.UI;

// Tek satırlık metin soran küçük pencere.
public class FrmInput : XtraForm
{
    private readonly TextEdit _txt = new();

    public string Value => _txt.Text.Trim();

    public FrmInput(string title, string prompt)
    {
        Text = title;
        ClientSize = new Size(340, 150);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        var lbl = new LabelControl { Text = prompt, Location = new Point(20, 15) };
        _txt.SetBounds(20, 38, 300, 24);

        var btnOk = new SimpleButton { Text = "Tamam" };
        btnOk.SetBounds(20, 90, 145, 38);
        btnOk.Click += (s, e) => { DialogResult = DialogResult.OK; Close(); };
        AcceptButton = btnOk;

        var btnCancel = new SimpleButton { Text = "Vazgeç" };
        btnCancel.SetBounds(175, 90, 145, 38);
        btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

        Controls.AddRange(new Control[] { lbl, _txt, btnOk, btnCancel });
    }
}
