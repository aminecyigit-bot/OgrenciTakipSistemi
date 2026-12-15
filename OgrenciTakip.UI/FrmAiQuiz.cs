using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using OgrenciTakip.Business.Services;

namespace OgrenciTakip.UI;

public class FrmAiQuiz : XtraForm
{
    private readonly ICatalogService _catalog;
    private readonly IAiQuizService _aiService;
    private readonly UserSession _session;

    private readonly ComboBoxEdit _cmbTopic = new();
    private readonly ComboBoxEdit _cmbDifficulty = new();
    private readonly SpinEdit _spnCount = new();
    private readonly TextEdit _txtApiKey = new();
    private readonly SimpleButton _btnGenerate = new();
    private readonly SimpleButton _btnSubmit = new();
    private readonly SimpleButton _btnBackToHistory = new();
    private readonly LabelControl _lblStatus = new();

    private readonly Panel _pnlHistoryView = new();
    private readonly GridControl _gridHistory = new();
    private readonly GridView _viewHistory = new();
    private readonly PanelControl _pnlQuestions = new();

    private AiQuizDetail? _currentQuiz;
    private readonly Dictionary<int, string> _selectedAnswers = new();

    public FrmAiQuiz(ICatalogService catalog, IAiQuizService aiService, UserSession session)
    {
        _catalog = catalog;
        _aiService = aiService;
        _session = session;

        Text = "Yapay Zekâ Soru Üretimi ve Çözümü";
        BackColor = UiTheme.PageBg;
        ClientSize = new Size(1080, 650);

        // Üst soru üretme ve kontrol şeridi
        var pnlTop = new PanelControl { Dock = DockStyle.Top, Height = 96 };

        var lblTopic = new LabelControl { Text = "Konu / Kapsam", Location = new Point(15, 12) };
        _cmbTopic.SetBounds(15, 32, 265, 24);
        _cmbTopic.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        _cmbTopic.Properties.Items.Add(new TopicListItem(0, 0, "Karışık Deneme", "🌐 Tüm Konular (Karışık Test)"));
        _cmbTopic.Properties.Items.AddRange(_catalog.GetTopics().ToArray());
        if (_cmbTopic.Properties.Items.Count > 0) _cmbTopic.SelectedIndex = 0;

        var lblDiff = new LabelControl { Text = "Zorluk", Location = new Point(290, 12) };
        _cmbDifficulty.SetBounds(290, 32, 105, 24);
        _cmbDifficulty.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        _cmbDifficulty.Properties.Items.AddRange(new[] { "Kolay", "Orta", "Zor" });
        _cmbDifficulty.SelectedIndex = 1;

        var lblCount = new LabelControl { Text = "Soru (1-30)", Location = new Point(405, 12) };
        _spnCount.SetBounds(405, 32, 80, 24);
        _spnCount.Properties.IsFloatValue = false;
        _spnCount.Properties.MinValue = 1;
        _spnCount.Properties.MaxValue = 30;
        _spnCount.Value = 5;

        _btnGenerate.Text = "✨ AI ile Soru Üret";
        _btnGenerate.SetBounds(498, 26, 152, 34);
        _btnGenerate.Cursor = Cursors.Hand;
        UiTheme.StyleFlatButton(_btnGenerate, UiTheme.NavySoft, Color.White, new Font("Segoe UI", 9.5f, FontStyle.Bold));
        _btnGenerate.Click += async (_, _) => await GenerateAsync();

        _btnSubmit.Text = "✔ Testi Bitir ve Kontrol Et";
        _btnSubmit.SetBounds(660, 26, 185, 34);
        _btnSubmit.Cursor = Cursors.Hand;
        _btnSubmit.Visible = false;
        UiTheme.StyleFlatButton(_btnSubmit, Color.FromArgb(30, 170, 120), Color.White, new Font("Segoe UI", 9.5f, FontStyle.Bold));
        _btnSubmit.Click += (_, _) => SubmitQuiz();

        _btnBackToHistory.Text = "← Test Listesine Dön";
        _btnBackToHistory.SetBounds(855, 26, 165, 34);
        _btnBackToHistory.Cursor = Cursors.Hand;
        _btnBackToHistory.Visible = false;
        UiTheme.StyleFlatButton(_btnBackToHistory, UiTheme.OrangeAccent, Color.White, new Font("Segoe UI", 9.5f, FontStyle.Bold));
        _btnBackToHistory.Click += (_, _) => ShowHistoryView();

        _lblStatus.Location = new Point(15, 68);
        _lblStatus.AutoSizeMode = LabelAutoSizeMode.Horizontal;
        _lblStatus.Appearance.ForeColor = UiTheme.TextMuted;

        pnlTop.Controls.AddRange(new Control[]
        {
            lblTopic, _cmbTopic, lblDiff, _cmbDifficulty, lblCount, _spnCount,
            _btnGenerate, _btnSubmit, _btnBackToHistory, _lblStatus
        });

        if (!_aiService.HasEnvironmentApiKey())
        {
            var lblKey = new LabelControl { Text = "Gemini API Key", Location = new Point(665, 12) };
            _txtApiKey.SetBounds(665, 32, 180, 24);
            _txtApiKey.Properties.UseSystemPasswordChar = true;
            pnlTop.Controls.AddRange(new Control[] { lblKey, _txtApiKey });
            _lblStatus.Text = "Ortam değişkeninde GEMINI_API_KEY görülmedi; kutuya anahtarınızı yapıştırabilirsiniz.";
        }
        else
        {
            _lblStatus.Text = "Konu (veya 'Tüm Konular') seçip yeni test üretebilir ya da aşağıdaki listeden bir teste tıklayarak açabilirsiniz.";
        }

        // 1. Tam genislik Uretilen Test Gecmisi gorunumu (ilk acilista acik olan ekran)
        _pnlHistoryView.Dock = DockStyle.Fill;
        _pnlHistoryView.BackColor = UiTheme.PageBg;
        _pnlHistoryView.Padding = new Padding(0, 10, 0, 0);

        var lblHist = new LabelControl
        {
            Text = "📋 Üretilen Test Geçmişim (Açmak istediğiniz testin üzerine tıklayın)",
            Dock = DockStyle.Top,
            Padding = new Padding(6, 4, 6, 8)
        };
        lblHist.Appearance.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        lblHist.Appearance.ForeColor = UiTheme.NavyDark;

        _gridHistory.Dock = DockStyle.Fill;
        _gridHistory.MainView = _viewHistory;
        _gridHistory.ViewCollection.Add(_viewHistory);
        _viewHistory.GridControl = _gridHistory;
        _viewHistory.OptionsBehavior.Editable = false;
        _viewHistory.OptionsView.ShowGroupPanel = false;

        var colDate = _viewHistory.Columns.AddVisible(nameof(AiQuizSummary.CreatedAt), "Tarih");
        colDate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        colDate.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
        _viewHistory.Columns.AddVisible(nameof(AiQuizSummary.CourseName), "Ders");
        _viewHistory.Columns.AddVisible(nameof(AiQuizSummary.TopicName), "Konu");
        _viewHistory.Columns.AddVisible(nameof(AiQuizSummary.Difficulty), "Zorluk");
        _viewHistory.Columns.AddVisible(nameof(AiQuizSummary.QuestionCount), "Soru Sayısı");
        _viewHistory.Columns.AddVisible(nameof(AiQuizSummary.CorrectCount), "Doğru Sayısı");
        _viewHistory.Columns.AddVisible(nameof(AiQuizSummary.IsCompleted), "Tamamlandı");

        _viewHistory.RowClick += (_, e) =>
        {
            if (e.RowHandle >= 0 && _viewHistory.GetRow(e.RowHandle) is AiQuizSummary summary)
                OpenQuiz(summary.QuizId);
        };

        _pnlHistoryView.Controls.Add(_gridHistory);
        _pnlHistoryView.Controls.Add(lblHist);

        // 2. Soru cozme/inceleme ekrani (ilk acilista gizli; teste tiklaninca veya uretilince acilir)
        _pnlQuestions.Dock = DockStyle.Fill;
        _pnlQuestions.AutoScroll = true;
        _pnlQuestions.Padding = new Padding(16);
        _pnlQuestions.Visible = false;

        Controls.Add(_pnlQuestions);
        Controls.Add(_pnlHistoryView);
        Controls.Add(pnlTop);

        Load += (_, _) =>
        {
            LoadHistory();
            ShowHistoryView();
        };
    }

    private void ShowHistoryView()
    {
        _currentQuiz = null;
        _pnlQuestions.Visible = false;
        _pnlHistoryView.Visible = true;
        _btnSubmit.Visible = false;
        _btnBackToHistory.Visible = false;
        _viewHistory.ClearSelection();
        _viewHistory.FocusedRowHandle = GridControl.InvalidRowHandle;
        UiTheme.AutoLayoutColumns(_gridHistory, _viewHistory);
    }

    private void LoadHistory()
    {
        _gridHistory.DataSource = _aiService.GetHistory(_session.Id).ToList();
        UiTheme.AutoLayoutColumns(_gridHistory, _viewHistory);
    }

    private void OpenQuiz(int quizId)
    {
        var detail = _aiService.GetQuizDetail(_session.Id, quizId);
        if (detail is not null)
            RenderQuiz(detail);
    }

    private async Task GenerateAsync()
    {
        if (_cmbTopic.SelectedItem is not TopicListItem topic)
        {
            XtraMessageBox.Show("Lütfen önce bir konu seçin.");
            return;
        }

        _btnGenerate.Enabled = false;
        _btnSubmit.Visible = false;
        _lblStatus.Appearance.ForeColor = UiTheme.NavySoft;
        _lblStatus.Text = "Gemini yapay zekâ soruları hazırlıyor, lütfen bekleyin (5-15 sn)...";

        var (quiz, message) = await _aiService.GenerateQuizAsync(
            _session.Id, topic.Id, _cmbDifficulty.Text, (int)_spnCount.Value, _txtApiKey.Text);

        _btnGenerate.Enabled = true;

        if (quiz is null)
        {
            _lblStatus.Appearance.ForeColor = Color.Firebrick;
            _lblStatus.Text = message;
            XtraMessageBox.Show(message, "AI Soru Üretimi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _lblStatus.Appearance.ForeColor = Color.ForestGreen;
        _lblStatus.Text = message;
        LoadHistory();
        RenderQuiz(quiz);
    }

    private void RenderQuiz(AiQuizDetail quiz)
    {
        _currentQuiz = quiz;
        _selectedAnswers.Clear();

        _pnlHistoryView.Visible = false;
        _pnlQuestions.Visible = true;
        _btnBackToHistory.Visible = true;
        _btnSubmit.Visible = !quiz.IsCompleted && quiz.Questions.Count > 0;
        _btnSubmit.Enabled = _btnSubmit.Visible;

        _pnlQuestions.SuspendLayout();
        _pnlQuestions.Controls.Clear();

        int y = 12;
        var header = new LabelControl
        {
            Text = quiz.IsCompleted
                ? $"{quiz.CourseName} / {quiz.TopicName} ({quiz.Difficulty}) — Sonuç: {quiz.CorrectCount} / {quiz.QuestionCount} Doğru"
                : $"{quiz.CourseName} / {quiz.TopicName} ({quiz.Difficulty}) — {quiz.QuestionCount} Soru (Şıkları işaretleyip testi bitirin)",
            Location = new Point(16, y),
            AutoSizeMode = LabelAutoSizeMode.Horizontal
        };
        header.Appearance.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        header.Appearance.ForeColor = quiz.IsCompleted ? Color.ForestGreen : UiTheme.NavyDark;
        _pnlQuestions.Controls.Add(header);
        y += 38;

        foreach (var q in quiz.Questions)
        {
            var card = new PanelControl
            {
                Location = new Point(16, y),
                Width = Math.Max(700, _pnlQuestions.ClientSize.Width - 55),
                AutoSize = false
            };

            var lblQ = new LabelControl
            {
                Text = $"{q.OrderNo}. {q.QuestionText}",
                Location = new Point(14, 12),
                AutoSizeMode = LabelAutoSizeMode.Vertical,
                Width = card.Width - 28
            };
            lblQ.Appearance.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            card.Controls.Add(lblQ);

            int innerY = lblQ.Bottom + 10;
            var options = new[]
            {
                ("A", q.OptionA),
                ("B", q.OptionB),
                ("C", q.OptionC),
                ("D", q.OptionD)
            };

            foreach (var (letter, text) in options)
            {
                var rb = new RadioButton
                {
                    Text = $"{letter}) {text}",
                    Location = new Point(22, innerY),
                    Width = card.Width - 44,
                    AutoSize = false,
                    Height = 24,
                    Font = new Font("Segoe UI", 9.5f),
                    Enabled = !quiz.IsCompleted
                };

                if (quiz.IsCompleted)
                {
                    rb.Checked = q.StudentAnswer == letter;
                    if (letter == q.CorrectOption)
                    {
                        rb.ForeColor = Color.ForestGreen;
                        rb.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                    }
                    else if (q.StudentAnswer == letter && letter != q.CorrectOption)
                    {
                        rb.ForeColor = Color.Firebrick;
                    }
                }
                else
                {
                    int qId = q.Id;
                    string opt = letter;
                    rb.CheckedChanged += (_, _) =>
                    {
                        if (rb.Checked) _selectedAnswers[qId] = opt;
                    };
                }

                card.Controls.Add(rb);
                innerY += 26;
            }

            if (quiz.IsCompleted)
            {
                bool isRight = q.StudentAnswer == q.CorrectOption;
                var lblExp = new LabelControl
                {
                    Text = (isRight ? "✔ Doğru! " : $"✘ Yanlış (Doğru cevap: {q.CorrectOption}). ") + q.Explanation,
                    Location = new Point(22, innerY + 4),
                    AutoSizeMode = LabelAutoSizeMode.Vertical,
                    Width = card.Width - 44
                };
                lblExp.Appearance.ForeColor = isRight ? Color.DarkGreen : Color.Firebrick;
                card.Controls.Add(lblExp);
                innerY = lblExp.Bottom + 8;
            }

            card.Height = innerY + 10;
            _pnlQuestions.Controls.Add(card);
            y += card.Height + 12;
        }

        _pnlQuestions.ResumeLayout();
    }

    private void SubmitQuiz()
    {
        if (_currentQuiz is null) return;

        if (_selectedAnswers.Count < _currentQuiz.Questions.Count)
        {
            var ask = XtraMessageBox.Show(
                $"{_currentQuiz.Questions.Count} sorudan {_selectedAnswers.Count} tanesini işaretlediniz. Yine de testi bitirmek istiyor musunuz?",
                "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (ask != DialogResult.Yes) return;
        }

        var result = _aiService.SubmitAnswers(_session.Id, _currentQuiz.QuizId, _selectedAnswers);
        if (!result.Success)
        {
            XtraMessageBox.Show(result.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _lblStatus.Appearance.ForeColor = Color.ForestGreen;
        _lblStatus.Text = result.Message;
        LoadHistory();
        var updated = _aiService.GetQuizDetail(_session.Id, _currentQuiz.QuizId);
        if (updated is not null) RenderQuiz(updated);
    }
}
