using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shell;
namespace ToDoHWork2
{
    public partial class MainWindow : Window
    {
        public static MainWindow? Me { get; private set; }
        private readonly Database? _database;
        private readonly WorkBook _book;
        internal Database Database => _database ?? throw new InvalidOperationException("No database in layout fixture");
        public MainWindow() : this(null) { }
        internal MainWindow(WorkBook? fixture)
        {
            _database = fixture == null ? new Database() : null;
            _book = fixture ?? Database.Data;
            InitializeComponent();
            H.UI.Glass.Attach(this,true);
            Title = "H Suite  •  " + Title;
            WorkList.SelectionChanged += (_, e) => { if(e.Source == WorkList) RefreshTaskbar(); };
            var glyph = new DrawingImage(new GeometryDrawing(Brushes.White, new Pen(Brushes.Black, .8), Geometry.Parse("M9,2 H15 V9 H22 V15 H15 V22 H9 V15 H2 V9 H9 Z")));
            glyph.Freeze();
            var add = new ThumbButtonInfo { Description="فهرست جدید", ImageSource=glyph, DismissWhenClicked=true };
            add.Click += (_, _) => Add_Click(this,new RoutedEventArgs());
            TaskbarItemInfo = new TaskbarItemInfo();
            TaskbarItemInfo.ThumbButtonInfos.Add(add);
            if(fixture == null)
            {
                Me = this;
                Closing += (_, _) => Database.Save();
                var publisher = new CompanionStatus.Publisher("todo", () => WorkList.Items.Count);
                Closed += (_, _) => { publisher.Dispose(); Me = null; };
            }
            foreach (var tasks in _book.Works) AddWorkBook(new Page { Tasks = tasks });
            RefreshTaskbar();
        }
        private void AddWorkBook(Page page)
        {
            var tabItem = new TabItem { Header=CreateHeader(page.Tasks), Content=page, Tag=page };
            page.ProgressChanged += (_, _) => RefreshTaskbar();
            WorkList.Items.Add(tabItem);
            WorkList.SelectedItem = tabItem;
        }
        private StackPanel CreateHeader(Tasks tasks)
        {
            var panel = new StackPanel { MaxWidth=165, MinWidth=86 };
            var title = new TextBlock { Text=tasks.Title, FontSize=13, FontWeight=FontWeights.SemiBold, TextTrimming=TextTrimming.CharacterEllipsis, ToolTip=tasks.Title, Foreground=(Brush)FindResource("TaskInk") };
            var date = new TextBlock { Text=tasks.Date.ToString("yyyy-MM-dd HH:mm"), FontSize=10, Foreground=(Brush)FindResource("TaskMuted") };
            panel.Children.Add(title); panel.Children.Add(date);
            return panel;
        }
        internal void RefreshTaskbar()
        {
            if(TaskbarItemInfo == null) return;
            if(WorkList.SelectedItem is TabItem { Content: Page page } && page.Tasks.Items.Count > 0)
            {
                TaskbarItemInfo.ProgressValue = page.CompletedFraction;
                TaskbarItemInfo.ProgressState = TaskbarItemProgressState.Normal;
                TaskbarItemInfo.Description = "پیشرفت فهرست: " + page.Tasks.Title;
            }
            else
            {
                TaskbarItemInfo.ProgressState = TaskbarItemProgressState.None;
                TaskbarItemInfo.Description = "مدیریت کارها";
            }
        }
        internal void Remove(TabItem tabItem)
        {
            WorkList.Items.Remove(tabItem);
            if(tabItem.Content is Page page) _book.Works.Remove(page.Tasks);
            RefreshTaskbar();
        }
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new InputDialog("نام فهرست جدید را وارد کنید:") { Owner=this };
            if(dialog.ShowDialog() == true && !string.IsNullOrWhiteSpace(dialog.Result))
                AddNewWork(dialog.Result);
        }
        internal void AddNewWork(string title)
        {
            if(!string.IsNullOrWhiteSpace(title)) AddWorkBook(new Page { Tasks=_book.Add(title.Trim()) });
        }
    }
}