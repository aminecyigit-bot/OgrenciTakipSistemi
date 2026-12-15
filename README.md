# Rota — Öğrenci Takip, Koçluk ve Yapay Zekâ Destekli Sınav Hazırlık Sistemi

**Rota**, öğrencilerin çalışma süreçlerini, soru çözümlerini, deneme sınavı soluçlarını ve konu ilerlemelerini takip edebilmeleri; koçların ve yöneticilerin ise öğrencilere ödev atayıp görüşme notları ve duyurularla süreci yönetebilmeleri amacıyla geliştirilmiş **C# Windows Forms** tabanlı masaüstü uygulamasıdır.

## Kullanılan Teknolojiler

* **Dil ve Platform:** C# / .NET 10 (Windows Forms)
* **Geliştirme Ortamı:** Visual Studio 2026
* **Kullanıcı Araxüzü (UI):** DevExpress WinForms (GridControl, GridView, XtraForm, SimpleButton, TextEdit, ComboBoxEdit, SpinEdit, DateEdit, PanelControl, XtraMessageBox)
* **Veritabanı ve ORM:** SQLite & Entity Framework Core (AppDbContext)
* **Yapay Zekâ Entegrasyonu:** Google Gemini API (HttpClient tabanlı GeminiQuizService)
* **Sürüm Kontrolü:** Git & GitHub

## Mimari ve Nesne Tabanlı Programlama (OOP) Yapısı

* **OgrenciTakip.Data:** Varlık sınınları (User, StudentProfile, CoachStudentAssignment, Course, Topic, TopicProgress, StudyLog, StudyTask, ExamResult, AiQuiz, AiQuestion, CoachingNote, Announcement) ve AppDbContext yapılandırması.
* **OgrenciTakip.Business:** Arayüzler (IAuthService, ICatalogService, IPlannerService, IStudentService, IAiQuizService), kapsülleme (UserSession, OperationResult), koleksiyonlar ve yetki denetimleri.
* **OgrenciTakip.UI:** XtraForm ve Control kalıtımİ���位�э����ѥ͹���ٹ�ѥ���ٔ�����ɕ�́�Ʌ����х��������}����ɤ�((���-��ձմ�ٔ����}��ɵ���ŵ����((ĸ�����ԁ�������Ÿ聁��Ё�����������輽��ѡՈ�����������奝�е��н=�ɕ���Q����M��ѕ�����р(ȸ�������A$�����х�Ż��ā��х����}�}��������Ʌ��х�ŵ���Ÿ聁͕��5%9%}A%}-d��A%}9!QI%9%h��(̸��ɱ�奸�ٔ�����}���Ÿ聁��ѹ�Ё�ե����ٔ����ѹ�Ё�ո����ɽ���Ё=�ɕ���Q�����U%
