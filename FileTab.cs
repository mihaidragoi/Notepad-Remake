using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO.Packaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notepad__.ViewModel
{
    internal class FileTab : INotifyPropertyChanged
    {
        private string fileName;
        private string filePath;
        private string content;
        private bool isSaved;

        public string FileName
        {
            get { return fileName; }
            set
            {
                fileName = value;
                OnPropertyChanged(nameof(Header));
            }
        }

        public string FilePath
        {
            get { return filePath; }
            set
            {
                filePath = value;
                OnPropertyChanged();
            }
        }

        public string Content
        {
            get { return content; }
            set
            {
                content = value;
                OnPropertyChanged(nameof(Content));

                if (isSaved)
                    IsSaved = false;
            }
        }

        public bool IsSaved
        {
            get { return isSaved; }
            set
            {
                isSaved = value;
                OnPropertyChanged(nameof(Header));
                OnPropertyChanged(nameof(TabColor));
                OnPropertyChanged(nameof(IsSaved));
            }
        }

        public string TabColor
        {
            get
            {
                if (isSaved)
                    return "Black";
                else
                    return "Red";
            }
        }

        public string Header
        {
            get
            {
                if (isSaved)
                {
                    return FileName;
                }
                else
                {
                    return FileName + "*";
                }
            }
        }

        public FileTab()
        {
            FileName = "NewFile";
            FilePath = "";
            Content = "";
            IsSaved = true;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        }
    }
}
