using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shell;
namespace ToDoHWork2
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            H.UI.Glass.Install(true);
            base.OnStartup(e);
            if(e.Args.Length==2 && e.Args[0]=="--test-layout")
            {
                TestLayout(e.Args[1]);
                return;
            }
            Services.Dashboard.DashboardAddonService.Instance.Initialize();
            MainWindow = new MainWindow();
            MainWindow.Show();
        }
        private void TestLayout(string path)
        {
            try
            {
                Directory.CreateDirectory(path);
                using var report=new StreamWriter(Path.Combine(path,"report.txt"));
                var book=new WorkBook();
                var t=book.Add("کارهای آزمایشی");
                t.Add("عنوان کوتاه");
                t.Add("عنوان بلند برای آزمودن خوانایی و نمایش کامل چند خط در پنجره کوچک");
                t.Items[0].Complte=true;
                var w=new MainWindow(book);
                MainWindow=w;
                w.ShowInTaskbar=false; w.Opacity=0; w.WindowStartupLocation=WindowStartupLocation.Manual; w.Left=-10000; w.Top=-10000; w.Show();
                foreach(var size in new[]{new Size(420,480),new Size(620,520),new Size(760,560),new Size(1200,750)})
                {
                    w.Width=size.Width; w.Height=size.Height; w.UpdateLayout();
                    w.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.ApplicationIdle,new Action(()=>{}));w.UpdateLayout();
                    if(w.WorkList.SelectedItem is not TabItem {Content: Page p} || p.List1.ActualHeight<70 || p.Text1.ActualWidth<80 || w.Icon==null || w.TaskbarItemInfo.ThumbButtonInfos.Count!=1 || Math.Abs(w.TaskbarItemInfo.ProgressValue-.5)>.01) throw new InvalidOperationException("Layout or taskbar " + size);
                    var root=w.LayoutRoot;
                    var png=new RenderTargetBitmap((int)root.ActualWidth,(int)root.ActualHeight,96,96,PixelFormats.Pbgra32);
                    png.Render(root);var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(png));using(var f=File.Create(Path.Combine(path,$"layout-{size.Width}.png")))enc.Save(f);
                    report.WriteLine($"PASS {size}: list {p.List1.ActualWidth:0}x{p.List1.ActualHeight:0}; input {p.Text1.ActualWidth:0}; taskbar 50%");
                }
                var page=(Page)((TabItem)w.WorkList.SelectedItem).Content;
                page.Text1.Text="کار سوم";page.AddBtn.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                if(t.Items.Count!=3 || Math.Abs(w.TaskbarItemInfo.ProgressValue-1.0/3)>.01) throw new InvalidOperationException("Add or progress");
                var check=new CheckBox { IsChecked=true };
                t.Items[1].Complte=true; page.RefreshProgress();
                if(Math.Abs(w.TaskbarItemInfo.ProgressValue-2.0/3)>.01) throw new InvalidOperationException("Completion");
                w.AddNewWork("فهرست دوم");
                if(book.Works.Count!=2 || w.TaskbarItemInfo.ProgressState!=TaskbarItemProgressState.None)throw new InvalidOperationException("New list");
                var dialog=new InputDialog("نام برنامه آزمایشی"){Owner=w,Opacity=0};
                dialog.Show();dialog.UpdateLayout();
                if(dialog.Icon==null || dialog.InputTextBox.ActualWidth<100)throw new InvalidOperationException("Dialog");
                dialog.Close();
                report.WriteLine("PASS synthetic add, progress, new list, dialog icon and size; no database or publisher");
                w.Close();Shutdown(0);
            }
            catch(Exception ex){File.WriteAllText(Path.Combine(path,"error.txt"),ex.ToString());Shutdown(1);}
        }
    }
}