using System.Collections.ObjectModel;
using System.IO; // Required for Path

namespace WpfFileExplorer
{
    public class DirectoryItemViewModel : ViewModelBase
    {
        private string _name;
        public string Name
        {
            get => _name;
            set
            {
                _name = value;
                OnPropertyChanged();
            }
        }

        private string _fullPath;
        public string FullPath
        {
            get => _fullPath;
            set
            {
                _fullPath = value;
                OnPropertyChanged();
                Name = string.IsNullOrEmpty(_fullPath) ? string.Empty : Path.GetFileName(_fullPath);
                if (string.IsNullOrEmpty(Name) && !string.IsNullOrEmpty(_fullPath)) // For drives like C:
                {
                    Name = _fullPath;
                }
            }
        }

        private ObservableCollection<DirectoryItemViewModel> _children;
        public ObservableCollection<DirectoryItemViewModel> Children
        {
            get => _children;
            set
            {
                _children = value;
                OnPropertyChanged();
            }
        }

        // Placeholder for lazy loading children
        private bool _isExpanded;
        public bool IsExpanded
        {
            get => _isExpanded;
            set
            {
                if (_isExpanded != value)
                {
                    _isExpanded = value;
                    OnPropertyChanged();
                    // Logic to load children will be added here later
                    if (_isExpanded && (Children == null || Children.Count == 0 && Name != "Placeholder")) // Avoid reloading if already populated, unless it's a placeholder
                    {
                        // This is where we'd call a method to load children
                        // For now, we can add a dummy child to show expansion
                        // LoadChildren(); // This method will be implemented later
                    }
                }
            }
        }
        
        // Constructor
        public DirectoryItemViewModel()
        {
            Children = new ObservableCollection<DirectoryItemViewModel>(); // Initialize here or when loading
        }
    }
}
