using Microsoft.Win32;
using Notepad__.Model;
using Notepad__.ViewModel;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Notepad__
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        internal ViewModel.MainViewModel MainVM { get; set; }
        public MainWindow()
        {
            InitializeComponent();
            MainVM = new ViewModel.MainViewModel();
            this.DataContext = MainVM;
        }

        private void AboutCommand(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("\nNotepad++ is a free source code editor and Notepad replacement that supports several languages.\n\n Created by Drăgoi Mihai-Bogdan.\n\n Email: mihai.dragoi@student.unitbv.ro\n", "About Notepad++", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        private void FolderExpanded(object sender, RoutedEventArgs e)
        {
            var item = e.OriginalSource as TreeViewItem;
            if (item != null && item.Header is DirectoryItem directoryItem)
            {
                if (directoryItem.Children.Count == 1 && string.IsNullOrEmpty(directoryItem.Children[0].Name))
                {
                    directoryItem.Children.Clear();
                    try
                    {
                        foreach (var s in Directory.GetDirectories(directoryItem.Path))
                        {
                            var dir = new DirectoryItem { Name = System.IO.Path.GetFileName(s), Path = s, isFile = false };
                            dir.Children.Add(new DirectoryItem()); 
                            directoryItem.Children.Add(dir);
                        }

                        foreach (var f in Directory.GetFiles(directoryItem.Path))
                        {
                            directoryItem.Children.Add(new DirectoryItem { Name = System.IO.Path.GetFileName(f), Path = f, isFile = true });
                        }
                    }
                    catch (System.Exception)
                    {

                    }
                }
            }
        }


        private void FolderMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (sender is TreeView treeView && treeView.SelectedItem is DirectoryItem selected && selected.isFile)
            {
                try
                {
                    string content = File.ReadAllText(selected.Path);

                    var existingTab = MainVM.Tabs.FirstOrDefault(t => t.FilePath == selected.Path);
                    if (existingTab != null)
                    {
                        MainVM.SelectedTab = existingTab;
                        return;
                    }

                    var newTab = new ViewModel.FileTab
                    {
                        FileName = selected.Name,
                        FilePath = selected.Path,
                        Content = content,
                        IsSaved = true
                    };

                    MainVM.Tabs.Add(newTab);
                    MainVM.SelectedTab = newTab;
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show($"Nu s-a putut deschide fișierul: {ex.Message}");
                }
            }
        }
    }

}