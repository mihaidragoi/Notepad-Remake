using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notepad__.Model
{
    class DirectoryItem
    {
        public string Name { get; set; }
        public string Path { get; set; }
        public bool isFile { get; set; }

        public ObservableCollection<DirectoryItem> Children { get; set; }

        public DirectoryItem()
        {
            Children = new ObservableCollection<DirectoryItem>();
        }


    }
}
