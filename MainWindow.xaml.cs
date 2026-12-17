using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using Smart_Student_Grades_Management.Application;
using Smart_Student_Grades_Management.Domain;
using Smart_Student_Grades_Management.Infrastructure;
using Smart_Student_Grades_Management.Presentation;

namespace Smart_Student_Grades_Management;

public partial class MainWindow : Window
{
    private StudentService? _studentService;
    private MainViewModel? _viewModel;
    private ICollectionView? _studentView;
    private bool _isArabic;
    private bool _isDark;
    private StudentRecord? _selectedStudent;

    public MainWindow()
    {
        InitializeComponent();
        SizeChanged += MainWindow_SizeChanged;
        ApplyResponsiveLayout();
        try
        {
            _studentService = new StudentService(new SqliteStudentRepository());
            _viewModel = new MainViewModel(_studentService);
            DataContext = _viewModel;
            _viewModel.Refresh();
            _studentView = CollectionViewSource.GetDefaultView(_viewModel.Students);
            _studentView.Filter = MatchesSearch;
            ApplyLanguage();
            UpdateSelectionButtons();
        }
        catch (Exception exception)
        {
            MessageBox.Show($"The gradebook could not be opened.\n\n{exception.Message}", "Gradebook error", MessageBoxButton.OK, MessageBoxImage.Error);
            Close();
        }
    }

    private void MainWindow_SizeChanged(object sender, SizeChangedEventArgs e) => ApplyResponsiveLayout();

    private void ApplyResponsiveLayout()
    {
        var width = ActualWidth;
        var compact = width < 1250;
        MetricsGrid.Columns = compact ? 2 : 4;
        DashboardContentGrid.Margin = width < 1100
            ? new Thickness(16, 16, 16, 20)
            : new Thickness(24, 20, 24, 24);

        if (compact)
        {
            Grid.SetRow(SubjectPerformanceCard, 1);
            Grid.SetColumn(SubjectPerformanceCard, 0);
            SubjectPerformanceCard.Margin = new Thickness(0, 16, 0, 0);
            Grid.SetColumnSpan(RecentGradesCard, 2);
            Grid.SetColumnSpan(SubjectPerformanceCard, 2);
        }
        else
        {
            Grid.SetRow(SubjectPerformanceCard, 0);
            Grid.SetColumn(SubjectPerformanceCard, 1);
            SubjectPerformanceCard.Margin = new Thickness(12, 0, 0, 0);
            Grid.SetColumnSpan(RecentGradesCard, 1);
            Grid.SetColumnSpan(SubjectPerformanceCard, 1);
        }

        Breadcrumb.Visibility = width < 1100 ? Visibility.Collapsed : Visibility.Visible;
    }

    private void DashboardNav_Click(object sender, RoutedEventArgs e) => ShowPage("dashboard");
    private void StudentsNav_Click(object sender, RoutedEventArgs e) => ShowPage("students");
    private void AnalyticsNav_Click(object sender, RoutedEventArgs e) => ShowPage("analytics");

    private void ShowPage(string page)
    {
        DashboardView.Visibility = page == "dashboard" ? Visibility.Visible : Visibility.Collapsed;
        StudentsView.Visibility = page == "students" ? Visibility.Visible : Visibility.Collapsed;
        AnalyticsView.Visibility = page == "analytics" ? Visibility.Visible : Visibility.Collapsed;
        var selectedButton = page == "dashboard" ? DashboardNav : page == "students" ? StudentsNav : AnalyticsNav;
        foreach (var button in new[] { DashboardNav, StudentsNav, AnalyticsNav })
        {
            button.Background = button == selectedButton ? (Brush)FindResource("AccentSoftBrush") : Brushes.Transparent;
            button.Foreground = button == selectedButton ? (Brush)FindResource("AccentBrush") : (Brush)FindResource("TextSecondaryBrush");
        }

        var pageName = page == "dashboard" ? (_isArabic ? "نظرة عامة" : "Overview") : page == "students" ? (_isArabic ? "الطلاب والدرجات" : "Students & grades") : (_isArabic ? "التحليلات" : "Analytics");
        Breadcrumb.Text = _isArabic ? $"مساحة العمل  /  {pageName}" : $"Workspace  /  {pageName}";
    }

    private void AddStudent_Click(object sender, RoutedEventArgs e) => ShowStudentDialog(null);

    private void EditStudent_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedStudent is null)
        {
            MessageBox.Show(_isArabic ? "حدد سجل طالب أولاً." : "Select a student record first.", _isArabic ? "لا يوجد تحديد" : "No selection", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        ShowStudentDialog(_selectedStudent);
    }

    private void StudentsGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (_selectedStudent is not null)
        {
            ShowStudentDialog(_selectedStudent);
        }
    }

    private void DeleteStudent_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedStudent is null)
        {
            MessageBox.Show(_isArabic ? "حدد سجل طالب أولاً." : "Select a student record first.", _isArabic ? "لا يوجد تحديد" : "No selection", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var confirmation = MessageBox.Show(
            _isArabic ? $"هل تريد حذف سجل { _selectedStudent.Name }؟ لا يمكن التراجع عن هذا الإجراء." : $"Delete the grade record for {_selectedStudent.Name}? This cannot be undone.",
            _isArabic ? "تأكيد الحذف" : "Confirm deletion",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);
        if (confirmation != MessageBoxResult.Yes)
        {
            return;
        }

        try
        {
            _studentService!.Delete(_selectedStudent.Id);
            RefreshData();
        }
        catch (Exception exception)
        {
            ShowError(exception);
        }
    }

    private void StudentsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _selectedStudent = StudentsGrid.SelectedItem as StudentRecord;
        UpdateSelectionButtons();
    }

    private void UpdateSelectionButtons()
    {
        var hasSelection = _selectedStudent is not null;
        EditButton.IsEnabled = hasSelection;
        DeleteButton.IsEnabled = hasSelection;
        EditButton.Opacity = hasSelection ? 1 : 0.55;
        DeleteButton.Opacity = hasSelection ? 1 : 0.55;
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_studentView is null)
        {
            return;
        }

        SearchHint.Visibility = string.IsNullOrEmpty(SearchBox.Text) ? Visibility.Visible : Visibility.Collapsed;
        _studentView.Refresh();
    }

    private bool MatchesSearch(object item)
    {
        if (item is not StudentRecord student || string.IsNullOrWhiteSpace(SearchBox?.Text))
        {
            return true;
        }

        var search = SearchBox.Text.Trim();
        return student.Name.Contains(search, StringComparison.CurrentCultureIgnoreCase)
               || student.StudentCode.Contains(search, StringComparison.CurrentCultureIgnoreCase)
               || student.ClassName.Contains(search, StringComparison.CurrentCultureIgnoreCase)
               || student.Subject.Contains(search, StringComparison.CurrentCultureIgnoreCase);
    }

    private void ShowStudentDialog(StudentRecord? existing)
    {
        var isEdit = existing is not null;
        var dialog = new Window
        {
            Title = _isArabic ? (isEdit ? "تعديل سجل الطالب" : "إضافة طالب ودرجة") : (isEdit ? "Edit student grade" : "Add student grade"),
            Width = 480,
            Height = 620,
            MinWidth = 440,
            MinHeight = 580,
            ResizeMode = ResizeMode.NoResize,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Owner = this,
            ShowInTaskbar = false,
            FontFamily = FontFamily,
            FlowDirection = _isArabic ? FlowDirection.RightToLeft : FlowDirection.LeftToRight
        };
        dialog.SetResourceReference(BackgroundProperty, "SurfaceBrush");
        var root = new StackPanel
        {
            Margin = new Thickness(30, 25, 30, 22),
            FlowDirection = _isArabic ? FlowDirection.RightToLeft : FlowDirection.LeftToRight
        };
        var title = new TextBlock
        {
            Text = dialog.Title,
            FontSize = 22,
            FontWeight = FontWeights.Bold,
            Margin = new Thickness(0, 0, 0, 5)
        };
        title.SetResourceReference(ForegroundProperty, "TextPrimaryBrush");
        root.Children.Add(title);
        var subtitle = new TextBlock
        {
            Text = _isArabic ? "أدخل تفاصيل الطالب والدرجة أدناه." : "Enter the student and grade details below.",
            FontSize = 12,
            Margin = new Thickness(0, 0, 0, 20)
        };
        subtitle.SetResourceReference(ForegroundProperty, "TextSecondaryBrush");
        root.Children.Add(subtitle);

        var codeBox = AddInput(root, _isArabic ? "رقم الطالب" : "Student ID", existing?.StudentCode ?? string.Empty);
        var nameBox = AddInput(root, _isArabic ? "اسم الطالب" : "Student name", existing?.Name ?? string.Empty);
        var classBox = AddInput(root, _isArabic ? "الصف" : "Class / grade", existing?.ClassName ?? string.Empty);
        var subjectBox = AddInput(root, _isArabic ? "المادة" : "Subject", existing?.Subject ?? string.Empty);
        var scoreBox = AddInput(root, _isArabic ? "الدرجة (0–100)" : "Score (0–100)", existing?.Score.ToString("0.##", CultureInfo.InvariantCulture) ?? string.Empty);
        scoreBox.InputScope = new InputScope { Names = { new InputScopeName(InputScopeNameValue.Number) } };

        var actionRow = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 9, 0, 0) };
        var cancelButton = new Button { Content = _isArabic ? "إلغاء" : "Cancel", Padding = new Thickness(18, 10, 18, 10), Margin = new Thickness(0, 0, 9, 0) };
        cancelButton.SetResourceReference(BackgroundProperty, "SurfaceAltBrush");
        cancelButton.SetResourceReference(ForegroundProperty, "TextPrimaryBrush");
        cancelButton.SetResourceReference(BorderBrushProperty, "BorderBrush");
        cancelButton.Click += (_, _) => dialog.DialogResult = false;
        var saveButton = new Button { Content = _isArabic ? "حفظ السجل" : "Save record", Padding = new Thickness(20, 10, 20, 10), IsDefault = true };
        saveButton.SetResourceReference(BackgroundProperty, "AccentBrush");
        saveButton.Foreground = Brushes.White;
        saveButton.BorderThickness = new Thickness(0);
        saveButton.Click += (_, _) =>
        {
            if (!TryParseScore(scoreBox.Text, out var score))
            {
                MessageBox.Show(dialog, _isArabic ? "أدخل درجة رقمية من 0 إلى 100." : "Enter a numeric score from 0 to 100.", dialog.Title, MessageBoxButton.OK, MessageBoxImage.Warning);
                scoreBox.Focus();
                return;
            }

            var student = new StudentRecord
            {
                Id = existing?.Id ?? 0,
                StudentCode = codeBox.Text,
                Name = nameBox.Text,
                ClassName = classBox.Text,
                Subject = subjectBox.Text,
                Score = score
            };
            try
            {
                _studentService!.Save(student);
                dialog.DialogResult = true;
            }
            catch (Exception exception)
            {
                MessageBox.Show(dialog, exception.Message, _isArabic ? "تعذر حفظ السجل" : "Unable to save record", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        };
        actionRow.Children.Add(cancelButton);
        actionRow.Children.Add(saveButton);
        root.Children.Add(actionRow);
        dialog.Content = root;
        if (dialog.ShowDialog() == true)
        {
            RefreshData();
        }
    }

    private TextBox AddInput(Panel parent, string labelText, string value)
    {
        var label = new TextBlock { Text = labelText, FontSize = 12, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 0, 0, 6) };
        label.SetResourceReference(ForegroundProperty, "TextPrimaryBrush");
        parent.Children.Add(label);
        var input = new TextBox { Text = value, Height = 40, Margin = new Thickness(0, 0, 0, 14), MaxLength = 100 };
        input.SetResourceReference(BackgroundProperty, "SurfaceBrush");
        input.SetResourceReference(ForegroundProperty, "TextPrimaryBrush");
        input.SetResourceReference(BorderBrushProperty, "BorderBrush");
        parent.Children.Add(input);
        return input;
    }

    private static bool TryParseScore(string value, out double score)
    {
        return double.TryParse(value, NumberStyles.Number, CultureInfo.CurrentCulture, out score)
               || double.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out score);
    }

    private void RefreshData()
    {
        _viewModel!.Refresh();
        _studentView?.Refresh();
        _selectedStudent = null;
        StudentsGrid.SelectedItem = null;
        UpdateSelectionButtons();
    }

    private void ShowError(Exception exception)
    {
        MessageBox.Show(exception.Message, _isArabic ? "حدث خطأ" : "Something went wrong", MessageBoxButton.OK, MessageBoxImage.Error);
    }

    private void LanguageButton_Click(object sender, RoutedEventArgs e)
    {
        _isArabic = !_isArabic;
        ContentRoot.FlowDirection = _isArabic ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
        ApplyLanguage();
    }

    private void ThemeButton_Click(object sender, RoutedEventArgs e)
    {
        _isDark = !_isDark;
        var colors = _isDark
            ? new Dictionary<string, string>
            {
                ["AppBackgroundBrush"] = "#111827", ["SurfaceBrush"] = "#1B2535", ["SurfaceAltBrush"] = "#222F42",
                ["TextPrimaryBrush"] = "#F1F5F9", ["TextSecondaryBrush"] = "#A4B0C0", ["BorderBrush"] = "#344154",
                ["AccentBrush"] = "#9B8CFF", ["AccentSoftBrush"] = "#342F57", ["SuccessBrush"] = "#4AC5A0",
                ["WarningBrush"] = "#F5B55B", ["DangerBrush"] = "#F17B86"
            }
            : new Dictionary<string, string>
            {
                ["AppBackgroundBrush"] = "#F4F6FA", ["SurfaceBrush"] = "#FFFFFF", ["SurfaceAltBrush"] = "#F8FAFC",
                ["TextPrimaryBrush"] = "#182230", ["TextSecondaryBrush"] = "#7B8798", ["BorderBrush"] = "#E8ECF2",
                ["AccentBrush"] = "#6558D3", ["AccentSoftBrush"] = "#F0EEFF", ["SuccessBrush"] = "#198A69",
                ["WarningBrush"] = "#D98A29", ["DangerBrush"] = "#CE5560"
            };
        foreach (var (key, value) in colors)
        {
            System.Windows.Application.Current.Resources[key] = new SolidColorBrush((Color)ColorConverter.ConvertFromString(value));
        }

        ThemeButton.Content = _isDark ? (_isArabic ? "☀  الوضع الفاتح" : "☀  Light mode") : (_isArabic ? "☾  الوضع الداكن" : "☾  Dark mode");
    }

    private void ApplyLanguage()
    {
        LanguageButton.Content = _isArabic ? "English" : "عربي";
        ThemeButton.Content = _isDark ? (_isArabic ? "☀  الوضع الفاتح" : "☀  Light mode") : (_isArabic ? "☾  الوضع الداكن" : "☾  Dark mode");
        BrandTitle.Text = _isArabic ? "أكاديمية أستر" : "Aster Academy";
        BrandSubtitle.Text = _isArabic ? "بوابة الطلاب" : "STUDENT PORTAL";
        MenuCaption.Text = _isArabic ? "القائمة" : "MENU";
        DashboardNavText.Text = _isArabic ? "نظرة عامة" : "Overview";
        StudentsNavText.Text = _isArabic ? "الطلاب والدرجات" : "Students & grades";
        AnalyticsNavText.Text = _isArabic ? "التحليلات" : "Analytics";
        SupportLabel.Text = _isArabic ? "هل تحتاج إلى مساعدة؟" : "Need a hand?";
        SupportHint.Text = _isArabic ? "يتم حفظ دفتر الدرجات بأمان على هذا الجهاز." : "Your gradebook is saved securely on this device.";
        AdminName.Text = _isArabic ? "المسؤول" : "Administrator";
        AdminRole.Text = _isArabic ? "الطاقم الأكاديمي" : "ACADEMIC STAFF";
        WelcomeTitle.Text = _isArabic ? "مرحباً بك في دفتر الدرجات 👋" : "Welcome back to your gradebook 👋";
        WelcomeSubtitle.Text = _isArabic ? "إليك نظرة سريعة على أداء طلابك." : "Here’s what’s happening with your students today.";
        DashboardAddButton.Content = _isArabic ? "＋  إضافة طالب" : "＋  Add student";
        StudentsMetricLabel.Text = _isArabic ? "إجمالي الطلاب" : "TOTAL STUDENTS";
        StudentsMetricHint.Text = _isArabic ? "ملفات الطلاب النشطة" : "Active student profiles";
        AverageMetricLabel.Text = _isArabic ? "متوسط الدرجات" : "AVERAGE SCORE";
        AverageMetricHint.Text = _isArabic ? "من جميع الدرجات المسجلة" : "Across all recorded grades";
        PassingMetricLabel.Text = _isArabic ? "نسبة النجاح" : "PASSING RATE";
        PassingMetricHint.Text = _isArabic ? "درجة 60 أو أعلى" : "Students scoring 60 or above";
        AtRiskMetricLabel.Text = _isArabic ? "تحتاج إلى متابعة" : "NEEDS ATTENTION";
        AtRiskMetricHint.Text = _isArabic ? "درجات أقل من 60٪" : "Scores below 60%";
        RecentTitle.Text = _isArabic ? "أحدث الدرجات" : "Recent grades";
        RecentSubtitle.Text = _isArabic ? "أحدث نشاط في الصف" : "The latest activity from your classroom";
        ViewAllButton.Content = _isArabic ? "عرض الكل ←" : "View all →";
        RecentStudentColumn.Header = _isArabic ? "الطالب" : "Student";
        RecentSubjectColumn.Header = _isArabic ? "المادة" : "Subject";
        RecentScoreColumn.Header = _isArabic ? "الدرجة" : "Score";
        SubjectTitle.Text = _isArabic ? "الأداء حسب المادة" : "Subject performance";
        SubjectSubtitle.Text = _isArabic ? "متوسط الدرجات لكل مادة" : "Average score by subject";
        StudentsPageTitle.Text = _isArabic ? "الطلاب والدرجات" : "Students & grades";
        StudentsPageSubtitle.Text = _isArabic ? "أدر سجلات الطلاب واحتفظ بجميع الدرجات في مكان واحد." : "Manage student records and keep every grade in one place.";
        AddGradeButton.Content = _isArabic ? "＋  إضافة طالب / درجة" : "＋  Add student / grade";
        SearchHint.Text = _isArabic ? "ابحث بالاسم أو المادة أو الصف..." : "Search students, subjects or classes…";
        EditButton.Content = _isArabic ? "تعديل المحدد" : "Edit selected";
        DeleteButton.Content = _isArabic ? "حذف" : "Delete";
        CodeColumn.Header = _isArabic ? "رقم الطالب" : "Student ID";
        NameColumn.Header = _isArabic ? "الطالب" : "Student";
        ClassColumn.Header = _isArabic ? "الصف" : "Class";
        SubjectColumn.Header = _isArabic ? "المادة" : "Subject";
        ScoreColumn.Header = _isArabic ? "الدرجة" : "Score";
        StatusColumn.Header = _isArabic ? "الحالة" : "Status";
        AnalyticsTitle.Text = _isArabic ? "مؤشرات التعلم" : "Learning insights";
        AnalyticsSubtitle.Text = _isArabic ? "نظرة سريعة على الأداء في دفتر الدرجات." : "A quick look at performance across your gradebook.";
        AnalyticsGradesLabel.Text = _isArabic ? "سجلات الدرجات" : "GRADE ENTRIES";
        AnalyticsAverageLabel.Text = _isArabic ? "المتوسط العام" : "OVERALL AVERAGE";
        AnalyticsAttentionLabel.Text = _isArabic ? "يحتاجون إلى دعم" : "NEEDS SUPPORT";
        AnalyticsSubjectsTitle.Text = _isArabic ? "الأداء حسب المادة" : "Performance by subject";
        AnalyticsSubjectsSubtitle.Text = _isArabic ? "يتم احتساب متوسط كل مادة من الدرجات المسجلة." : "Subject averages are calculated from each recorded grade.";
        SearchBox.FlowDirection = _isArabic ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
        StudentsGrid.FlowDirection = _isArabic ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
        ShowPage(DashboardView.Visibility == Visibility.Visible ? "dashboard" : StudentsView.Visibility == Visibility.Visible ? "students" : "analytics");
    }
}
