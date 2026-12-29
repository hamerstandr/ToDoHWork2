using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
namespace ToDoHWork2
{
    public partial class Page : UserControl
    {
        private Tasks _tasks = null!;
        internal event EventHandler? ProgressChanged;
        internal double CompletedFraction => _tasks == null || _tasks.Items.Count == 0 ? 0 : (double)_tasks.Items.Count(x=>x.Complte)/_tasks.Items.Count;
        public Tasks Tasks
        {
            get => _tasks;
            set { _tasks=value; List1.ItemsSource=_tasks.Items; RefreshProgress(); }
        }
        public Page() { InitializeComponent(); }
        internal void RefreshProgress()
        {
            if(_tasks == null) return;
            var count = _tasks.Items.Count;
            var done = _tasks.Items.Count(x=>x.Complte);
            ProgressText.Text = $"{count} کار";
            ProgressCaption.Text = $"{done} انجام‌شده";
            Completion.Value = CompletedFraction;
            ProgressChanged?.Invoke(this, EventArgs.Empty);
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if(!string.IsNullOrWhiteSpace(Text1.Text))
            {
                Tasks.Add(Text1.Text); List1.Items.Refresh(); Text1.Clear(); RefreshProgress();
            }
        }
        private void Completion_Click(object sender, RoutedEventArgs e)
        {
            RefreshProgress();
        }
        private void DelItem_Click(object sender, RoutedEventArgs e)
        {
            if((sender as Button)?.DataContext is Task item)
            {
                Tasks.Items.Remove(item); List1.Items.Refresh(); RefreshProgress();
            }
        }
    }
}