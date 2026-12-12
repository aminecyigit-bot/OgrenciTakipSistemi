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
    private readonly LabelControl _lblStatus = new();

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
        ClientSize = new Size(1060, 640);

        // Üst ayar şeridi
        var pnlTop = new PanelControl { Dock = DockStyle.Top, Height = 92 };

        var lblTopic = new LabelControl { Text = "Konu", Location = new Point(15, 12) };
        _cmbTopic.SetBounds(15, 32, 260, 24);
        _cmbTopic.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        _cmbTopic.Properties.Items.AddRange(_catalog.GetTopics().ToArray());
        if (_cmbTopic.Properties.Items.Count > 0) _cmbTopic.SelectedIndex = 0;

        var lblDiff = new LabelControl { Text = "Zorluk", Location = new Point(285, 12) };
        _cmbDifficulty.SetBounds(285, 32, 110, 24);
        _cmbDifficulty.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        _cmbDifficulty.Properties.Items.AddRange(new[] { "Kolay", "Orta", "Zor" });
        _cmbDifficulty.SelectedIndex = 1;

        var lblCount = new LabelControl { Text = "Soru (1-30)", Location = new Point(405, 12) };
        _spnCount.SetBounds(405, 32, 85, 24);
        _spnCount.Properties.IsFloatValue = false;
        _spnCount.Properties.MinValue = 1;
        _spnCount.Properties.MaxValue = 30;
        _spnCount.Value = 5;

        _btnGenerate.Text = "AI ile Soru Üret";
        _btnGenerate.SetBounds(505, 26, 150, 34);
        _btnGenerate.Appearance.BackColor = Color.FromArgb(92, 110, 200);
        _btnGenerate.Appearance.ForeColor = Color.White;
        _btnGenerate.Click += async (s, e) => await GenerateAsync();

        _btnSubmit.Text = "Testi Bitir ve Kontrol Et";
        _btnSubmit.SetBounds(665, 26, 175, 34);
        _btnSubmit.Enabled = false;
        _btnSubmit.Click += (s, e) => SubmitQuiz();

        _lblStatus.Location = new Point(15, 65);
        _lblStatus.AutoSizeMode = LabelAutoSizeMode.Horizontal;
        _lblStatus.Appearance.ForeColor = Color.DimGray;

        pnlTop.Controls.AddRange(new Control[]
        {
            lblTopic, _cmbTopic, lblDiff, _cmbDifficulty, lblCount, _spnCount,
            _btnGenerate, _btnSubmit, _lblStatus
        });

        // Ortam değişkeni yoksa yedek API Key kutusu göster
        if (!_aiService.HasEnvironmentApiKey())
        {
            var lblKey = new LabelControl { Text = "Gemini API Key", Location = new Point(850, 12) };
            _txtApiKey.SetBounds(850, 32, 190, 24);
            _txtApiKey.Properties.UseSystemPasswordChar = true;
            pnlTop.Controls.AddRange(new Control[] { lblKey, _txtApiKey });
            _lblStatus.Text = "Ortam değişkeninde GEMINI_API_KEY görülmedi; sağ üstteki kutuya yapıştırabilirsiniz.";
        }
        else
        {
            _lblStatus.Text = "GEMINI_API_KEY hazır. Konu ve soru sayısı seçip 'AI ile Soru Üret' butonuna basın.";
        }

        // Sol geçmiş listesi
        var pnlLeft = new PanelControl { Dock = DockStyle.Left, Width = 310 };
        var lblHist = new LabelControl
        {
            Text = "Üretilen Test Geçmişim",
            Dock = DockStyle.Top,
            Padding = new Padding(10, 8, 10, 8)
        };
        lblHist.Appearance.Font = new Font("Segoe UI", 10, FontStyle.Bold);

        _gridHistory.Dock = DockStyle.Fill;
        _gridHistory.MainView = _viewHistory;
        _gridHistory.ViewCollection.Add(_viewHistory);
        _viewHistory.GridControl = _gridHistory;
        _viewHistory.OptionsBehavior.Editable = false;
        _viewHistory.OptionsView.ShowGroupPanel = false;
        _viewHistory.OptionsView.ColumnAutoWidth = true;
        _viewHistory.Columns.AddVisible(nameof(AiQuizSummary.TopicName), "Konu");
        _viewHistory.Columns.AddVisible(nameof(AiQuizSummary.Difficulty), "Zorluk");
        _viewHistory.Columns.AddVisible(nameof(AiQuizSummary.QuestionCount), "Soru");
        _viewHistory.Columns.AddVisible(nameof(AiQuizSummary.CorrectCount), "Doğru");
        _viewHistory.FocusedRowChanged += (s, e) => OpenSelectedHistory();

        pnlLeft.Controls.Add(_gridHistory);
        pnlLeft.Controls.Add(lblHist);

        // Sağ/Orta soru çözme alanı
        _pnlQuestions.Dock = DockStyle.Fill;
        _pnlQuestions.AutoScroll = true;
        _pnlQuestions.Padding = new Padding(16);

        Controls.Add(_pnlQuestions);
        Controls.Add(pnlLeft);
        Controls.Add(pnlTop);

        Load += (s, e) => LoadHistory();
    }

    private void LoadHistory(int? selectQuizId = null)
    {
        var list = _aiService.GetHistory(_session.Id).ToList();
        _gridHistory.DataSource = list;

        if (selectQuizId.HasValue)
        {
            int idx = list.FindIndex(x => x.QuizId == selectQuizId.Value);
            if (idx >= 0) _viewHistory.FocusedRowHandle = idx;
        }
    }

    private void OpenSelectedHistory()
    {
        if (_viewHistory.GetFocusedRow() is not AiQuizSummary summary) return;
        var detail = _aiService.GetQuizDetail(_session.Id, summary.QuizId);
        if (detail is not null) RenderQuiz(detail);
    }

    private async Task GenerateAsync()
    {
        if (_cmbTopic.SelectedItem is not TopicListItem topic)
        {
            XtraMessageBox.Show("Lütfen önce bir konu seçin.");
            return;
        }

        _btnGenerate.Enabled = false;
        _btnSubmit.Enabled = false;
        _lblStatus.Appearance.ForeColor = Color.FromArgb(92, 110, 200);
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
        LoadHistory(quiz.QuizId);
        RenderQuiz(quiz);
    }

    private void RenderQuiz(AiQuizDetail quiz)
    {
        _currentQuiz = quiz;
        _selectedAnswers.Clear();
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
        header.Appearance.ForeColor = quiz.IsCompleted ? Color.ForestGreen : Color.FromArgb(74, 83, 140);
        _pnlQuestions.Controls.Add(header);
        y += 36;

        foreach (var q in quiz.Questions)
        {
            var card = new PanelControl
            {
                Location = new Point(16, y),
                Width = Math.Max(640, _pnlQuestions.ClientSize.Width - 55),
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
                    rb.CheckedChanged += (s, e) =>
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
        _btnSubmit.Enabled = !quiz.IsCompleted && quiz.Questions.Count > 0;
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
        LoadHistory(_currentQuiz.QuizId);
        var updated = _aiService.GetQuizDetail(_session.Id, _currentQuiz.QuizId);
        if (updated is not null) RenderQuiz(updated);
    }
}
