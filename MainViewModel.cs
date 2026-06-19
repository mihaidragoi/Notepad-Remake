using Microsoft.VisualBasic;
using Microsoft.Win32;
using Notepad__.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace Notepad__.ViewModel
{
    internal class MainViewModel : INotifyPropertyChanged
    {
        private string folderToCopyPath;

        public string FolderToCopyPath
        {
            get { return folderToCopyPath; }
            set
            {
                folderToCopyPath = value;
                OnPropertyChanged(nameof(FolderToCopyPath));
            }
        }

        private bool searchInAllTabs = false;

        public bool SearchInAllTabs
        {
            get { return searchInAllTabs; }
            set
            {
                searchInAllTabs = value;
                OnPropertyChanged(nameof(SearchInAllTabs));
                OnPropertyChanged(nameof(SearchTargetText));
            }
        }

        public string SearchTargetText => SearchInAllTabs ? "Search in All Tabs" : "Search in Current Tab";

        private string findText;
        public string FindText
        {
            get { return findText; }
            set
            {
                findText = value;
                OnPropertyChanged(nameof(FindText));
            }
        }

        private bool isExplorerVisible = false;
        public bool IsExplorerVisible
        {
            get { return isExplorerVisible; }
            set
            {
                isExplorerVisible = value;
                OnPropertyChanged(nameof(IsExplorerVisible));
                OnPropertyChanged(nameof(ExplorerColumnWidth));
            }
        }

        public GridLength ExplorerColumnWidth => IsExplorerVisible ? new GridLength(200) : new GridLength(0);
        public ObservableCollection<DirectoryItem> RootDirectories { get; set; }
        public ObservableCollection<FileTab> Tabs { get; set; }
        private FileTab selectedTab;

        public FileTab SelectedTab
        {
            get { return selectedTab; }
            set
            {
                selectedTab = value;
                OnPropertyChanged(nameof(SelectedTab));
            }
        }

        public ICommand NewFileCommand { get; }
        public ICommand OpenFileCommand { get; }
        public ICommand SaveFileCommand { get; }
        public ICommand SaveAsFileCommand { get; }
        public ICommand CloseAllFilesCommand { get; }
        public ICommand ExitCommand { get; }
        public ICommand FileExplorerCommand { get; }
        public ICommand StandardCommand { get; }
        public ICommand CloseTabCommand { get; }
        public ICommand FindCommand { get; }
        public ICommand ReplaceCommand { get; }
        public ICommand ReplaceAllCommand { get; }
        public ICommand ToggleSearchScopeCommand { get; }
        public ICommand NewFileInFolderCommand { get; }
        public ICommand CopyPathCommand { get; }
        public ICommand CopyFolderCommand { get; }
        public ICommand PasteFolderCommand { get; }




        public MainViewModel()
        {
            Tabs = new ObservableCollection<FileTab>();
            NewFileCommand = new RelayCommand(o => CreateNewFile());
            OpenFileCommand = new RelayCommand(o => OpenFile());
            SaveFileCommand = new RelayCommand(o => SaveFile(), o => SelectedTab != null);
            SaveAsFileCommand = new RelayCommand(o => SaveFileAs(), o => SelectedTab != null);
            CloseAllFilesCommand = new RelayCommand(o => CloseAllFiles());
            ExitCommand = new RelayCommand(o => Application.Current.Shutdown());

            FileExplorerCommand = new RelayCommand(o => IsExplorerVisible = !IsExplorerVisible);
            StandardCommand = new RelayCommand(o => IsExplorerVisible = false);

            FindCommand = new RelayCommand(o => FindMethod());

            CloseTabCommand = new RelayCommand(o => CloseSpecificTab(o as FileTab), o => o is FileTab);

            ReplaceCommand = new RelayCommand(o => ReplaceMethod(false));

            ReplaceAllCommand = new RelayCommand(o => ReplaceMethod(true));

            ToggleSearchScopeCommand = new RelayCommand(o => SearchInAllTabs = !SearchInAllTabs);

            NewFileInFolderCommand = new RelayCommand(o => NewFileInFolder(o as DirectoryItem));
            CopyPathCommand = new RelayCommand(o => { if (o is DirectoryItem di) Clipboard.SetText(di.Path); });
                                                                                                                 
            CopyFolderCommand = new RelayCommand
                (
                o => {
                if (o is DirectoryItem di)
                {
                    FolderToCopyPath = di.Path;
                }});
            PasteFolderCommand = new RelayCommand(o => PasteFolder(o as DirectoryItem),o => !string.IsNullOrEmpty(FolderToCopyPath));

            RootDirectories = new ObservableCollection<DirectoryItem>();
            LoadDrives();

            CreateNewFile();
        }

        private void NewFileInFolder(DirectoryItem target)
        {
            if (target == null || target.isFile) return;

            string fileName = Interaction.InputBox("Enter file name:", "New File", "note.txt");
            if (string.IsNullOrEmpty(fileName)) return;

            string fullPath = Path.Combine(target.Path, fileName);

            if (File.Exists(fullPath))
            {
                MessageBox.Show("A file with this name already exists!", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                File.WriteAllText(fullPath, "");

                target.Children.Add(new DirectoryItem { Name = fileName, Path = fullPath, isFile = true });

                var newTab = new FileTab
                {
                    FileName = fileName,
                    FilePath = fullPath,
                    Content = "",
                    IsSaved = true 
                };

                Tabs.Add(newTab);
                SelectedTab = newTab;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private async void PasteFolder(DirectoryItem target)
        {
            if (target == null || string.IsNullOrEmpty(FolderToCopyPath)) return;

            string sourceDir = FolderToCopyPath;
            string targetDir = Path.Combine(target.Path, Path.GetFileName(sourceDir));

            if (targetDir.StartsWith(sourceDir, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Cannot copy a folder into its own subfolder!");
                return;
            }

            try
            {
                await Task.Run(() => CopyDirectory(sourceDir, targetDir));

                target.Children.Add(new DirectoryItem
                {
                    Name = Path.GetFileName(sourceDir),
                    Path = targetDir,
                    isFile = false
                });

                MessageBox.Show("Folder pasted successfully!");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void CopyDirectory(string sourceDir, string targetDir)
        {
            Directory.CreateDirectory(targetDir);

            foreach (string file in Directory.GetFiles(sourceDir))
            {
                string dest = Path.Combine(targetDir, Path.GetFileName(file));
                File.Copy(file, dest, true);
            }

            foreach (string folder in Directory.GetDirectories(sourceDir))
            {
                string dest = Path.Combine(targetDir, Path.GetFileName(folder));
                CopyDirectory(folder, dest);
            }
        }
        private void ReplaceMethod(bool replaceAll)
        {
            if (Tabs.Count == 0)
            {
                MessageBox.Show("No files are currently open.", "Replace Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string searchText = Interaction.InputBox("Enter text to find:", "Replace", FindText);
            if (string.IsNullOrEmpty(searchText)) return;

            string replaceText = Interaction.InputBox("Enter replacement text:", "Replace", "");
            if (replaceText == null) return;

            if (SearchInAllTabs) 
            {
                foreach (var tab in Tabs)
                {
                    PerformReplaceOnTab(tab, searchText, replaceText, replaceAll);
                }
                MessageBox.Show("Operation completed in all tabs.", "Replace All Result");
            }
            else
            {
                if (SelectedTab != null)
                {
                    PerformReplaceOnTab(SelectedTab, searchText, replaceText, replaceAll);
                    MessageBox.Show("Operation completed in selected tab.", "Replace Result");
                }
            }
        }

        private void PerformReplaceOnTab(FileTab tab, string search, string replace, bool all)
        {
            if (string.IsNullOrEmpty(tab.Content)) return;

            if (all)
            {
                tab.Content = tab.Content.Replace(search, replace, StringComparison.OrdinalIgnoreCase);
            }
            else
            {
                int index = tab.Content.IndexOf(search, StringComparison.OrdinalIgnoreCase);
                if (index >= 0)
                {
                    tab.Content = tab.Content.Remove(index, search.Length).Insert(index, replace);
                }
            }
        }
        private void FindMethod()
        {
            if(SelectedTab == null)
            {
                MessageBox.Show("No file is currently open.", "Find Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string searchText = Interaction.InputBox("Enter text to find:", "Find", FindText);
            if(!string.IsNullOrEmpty(searchText))
            {
                int index = SelectedTab.Content.IndexOf(searchText, StringComparison.OrdinalIgnoreCase);
                if (index >= 0)
                {
                    MessageBox.Show($"Text found at position {index}.", "Find Result", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Text not found.", "Find Result", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void CloseSpecificTab(FileTab tab)
        {
            if (tab == null) return;
            if (!tab.IsSaved)
            {
                SelectedTab = tab;
                var result = MessageBox.Show($"Save changes to {tab.FileName}?", "Notepad++", MessageBoxButton.YesNoCancel);
                if (result == MessageBoxResult.Yes) SaveFile();
                else if (result == MessageBoxResult.Cancel) return;
            }
            Tabs.Remove(tab);
        }

        private void LoadDrives()
        {
            foreach (var drive in DriveInfo.GetDrives())
            {
                var directoryItem = new DirectoryItem
                {
                    Name = drive.Name,
                    Path = drive.Name,
                    isFile = false
                };

                directoryItem.Children.Add(new DirectoryItem());
                RootDirectories.Add(directoryItem);
            }
        }

        private void OpenFile()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            if (openFileDialog.ShowDialog() == true)
            {
                string content = File.ReadAllText(openFileDialog.FileName);
                var newTab = new FileTab
                {
                    FileName = Path.GetFileName(openFileDialog.FileName),
                    FilePath = openFileDialog.FileName,
                    Content = content,
                    IsSaved = true
                };
                Tabs.Add(newTab);
                SelectedTab = newTab;
            }
        }

        private void SaveFile()
        {
            if (string.IsNullOrEmpty(SelectedTab.FilePath))
                SaveFileAs();
            else
            {
                File.WriteAllText(SelectedTab.FilePath, SelectedTab.Content);
                SelectedTab.IsSaved = true;
            }
        }

        private void SaveFileAs()
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            if (saveFileDialog.ShowDialog() == true)
            {
                File.WriteAllText(saveFileDialog.FileName, SelectedTab.Content);
                SelectedTab.FileName = Path.GetFileName(saveFileDialog.FileName);
                SelectedTab.FilePath = saveFileDialog.FileName;
                SelectedTab.IsSaved = true;
            }
        }

        private void CloseAllFiles()
        {
            var tabList = Tabs.ToList();
            foreach (var tab in tabList)
            {
                if (!tab.IsSaved)
                {
                    SelectedTab = tab;
                    var result = MessageBox.Show($"Save changes to {tab.FileName}?", "Notepad++", MessageBoxButton.YesNoCancel);
                    if (result == MessageBoxResult.Yes) SaveFile();
                    else if (result == MessageBoxResult.Cancel) return;
                }
                Tabs.Remove(tab);
            }
        }

        private void CreateNewFile()
        {
            var newTab = new FileTab

            {
                FileName = $"NewFile{Tabs.Count + 1}.txt",
                IsSaved = false
            };
            Tabs.Add(newTab);
            SelectedTab = newTab;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

