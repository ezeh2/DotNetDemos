using System; // Required for DateTime
using System.IO; // Required for Path

namespace WpfFileExplorer
{
    public class FileSystemItemViewModel : ViewModelBase
    {
        public string Name { get; set; }
        public string FullPath { get; set; }
        public bool IsDirectory { get; set; }
        public long Size { get; set; } // In bytes
        public DateTime DateModified { get; set; }
        // public string Icon { get; set; } // We'll add icon logic later

        public string DisplaySize => IsDirectory ? "<DIR>" : FormatSize(Size);
        public string Type => IsDirectory ? "Folder" : Path.GetExtension(Name);


        private string FormatSize(long size)
        {
            if (size < 1024) return $"{size} B";
            if (size < 1024 * 1024) return $"{size / 1024} KB";
            if (size < 1024 * 1024 * 1024) return $"{size / (1024 * 1024)} MB";
            return $"{size / (1024 * 1024 * 1024)} GB";
        }
    }
}
