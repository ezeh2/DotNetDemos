using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.IO;
using System.Linq;
using System.Collections.Generic; // For List

namespace WpfFileExplorer
{
    public class MainViewModel : ViewModelBase
    {
        private readonly FileSystemService _fileSystemService; 

        // History fields
        private List<string> _history = new List<string>();
        private int _historyIndex = -1;
        private bool _isNavigatingHistory = false; // Flag to prevent feedback loop

        private string _currentPath;
        public string CurrentPath
        {
            get => _currentPath;
            set
            {
                if (_currentPath == value) return; // No change

                // string previousPath = _currentPath; // Store previous for history logic - Not strictly needed with current logic
                _currentPath = value;
                OnPropertyChanged(); // Notify UI first

                if (!_isNavigatingHistory)
                {
                    // If we are navigating to a path that's already "forward" in history via non-button means (e.g. typing, selection)
                    if (_historyIndex < _history.Count - 1 && _history[_historyIndex + 1] == _currentPath)
                    {
                        _historyIndex++;
                    }
                    else // New path or path diverging from forward history
                    {
                        // If we are not at the end of the history list, remove items after current index (diverging path)
                        if (_historyIndex < _history.Count - 1)
                        {
                            _history.RemoveRange(_historyIndex + 1, _history.Count - (_historyIndex + 1));
                        }
                        // Add new path if it's different from current top of history or history is empty
                        if (_history.Count == 0 || _history[_historyIndex] != _currentPath)
                        {
                            _history.Add(_currentPath);
                            _historyIndex = _history.Count - 1;
                        }
                    }
                }
                
                // Load contents for the new path
                LoadDirectoryContents(_currentPath);

                // Update CanExecute for navigation commands
                ((RelayCommand)NavigateBackCommand).ChangeCanExecute();
                if (NavigateForwardCommand != null && NavigateForwardCommand is RelayCommand) // Check for null during init
                    ((RelayCommand)NavigateForwardCommand).ChangeCanExecute();
                ((RelayCommand)NavigateUpCommand).ChangeCanExecute();
            }
        }


        private ObservableCollection<DirectoryItemViewModel> _directoryTreeRootNodes;
        public ObservableCollection<DirectoryItemViewModel> DirectoryTreeRootNodes
        {
            get => _directoryTreeRootNodes;
            set
            {
                _directoryTreeRootNodes = value;
                OnPropertyChanged();
            }
        }

        private ObservableCollection<FileSystemItemViewModel> _selectedDirectoryChildren;
        public ObservableCollection<FileSystemItemViewModel> SelectedDirectoryChildren
        {
            get => _selectedDirectoryChildren;
            set
            {
                _selectedDirectoryChildren = value;
                OnPropertyChanged();
            }
        }

        private FileSystemItemViewModel _selectedListViewItem; 
        public FileSystemItemViewModel SelectedListViewItem
        {
            get => _selectedListViewItem;
            set
            {
                _selectedListViewItem = value;
                OnPropertyChanged();
            }
        }

        private DirectoryItemViewModel _selectedTreeViewItem;
        public DirectoryItemViewModel SelectedTreeViewItem
        {
            get => _selectedTreeViewItem;
            set
            {
                if (_selectedTreeViewItem != value)
                {
                    _selectedTreeViewItem = value;
                    OnPropertyChanged();
                    if (_selectedTreeViewItem != null && _selectedTreeViewItem.FullPath != "Placeholder")
                    {
                        _isNavigatingHistory = true; // Temporarily set flag if selection changes path
                        CurrentPath = _selectedTreeViewItem.FullPath; 
                        _isNavigatingHistory = false;
                        
                        if (_selectedTreeViewItem.IsExpanded && 
                            (_selectedTreeViewItem.Children.Count == 0 || 
                             (_selectedTreeViewItem.Children.Count == 1 && _selectedTreeViewItem.Children[0].FullPath == "Placeholder")))
                        {
                            LoadSubdirectories(_selectedTreeViewItem);
                        }
                    }
                }
            }
        }
        
        public ICommand NavigateBackCommand { get; private set; }
        public ICommand NavigateUpCommand { get; private set; }
        public ICommand NavigateToPathCommand { get; private set; }
        public ICommand OpenItemCommand { get; private set; }
        public ICommand ExpandTreeNodeCommand { get; private set; }
        public ICommand NavigateForwardCommand { get; private set; } // Added


        public MainViewModel()
        {
            _fileSystemService = new FileSystemService(); 

            DirectoryTreeRootNodes = new ObservableCollection<DirectoryItemViewModel>();
            SelectedDirectoryChildren = new ObservableCollection<FileSystemItemViewModel>();
            
            NavigateBackCommand = new RelayCommand(ExecuteNavigateBack, CanExecuteNavigateBack);
            NavigateForwardCommand = new RelayCommand(ExecuteNavigateForward, CanExecuteNavigateForward); // Initialize here
            NavigateUpCommand = new RelayCommand(ExecuteNavigateUp, CanExecuteNavigateUp);
            NavigateToPathCommand = new RelayCommand(ExecuteNavigateToPath); 
            OpenItemCommand = new RelayCommand(ExecuteOpenItem, CanExecuteOpenItem);
            ExpandTreeNodeCommand = new RelayCommand(ExecuteExpandTreeNode);

            string initialPath;
            try 
            {
                initialPath = Directory.GetCurrentDirectory(); 
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine($"Error getting current directory: {ex.Message}");
                initialPath = "C:\\"; // Fallback for Windows
                if (!Directory.Exists(initialPath) && DriveInfo.GetDrives().Any(d => d.IsReady))
                {
                    initialPath = DriveInfo.GetDrives().First(d => d.IsReady).RootDirectory.FullName;
                }
                else if (!Directory.Exists(initialPath)) // Absolute fallback for non-Windows or if C:\ not suitable
                {
                    initialPath = Path.GetPathRoot(System.Reflection.Assembly.GetExecutingAssembly().Location) ?? "/";
                     if (!Directory.Exists(initialPath) && initialPath == "/") // Try home dir if root is not accessible
                     {
                        initialPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                        if (!Directory.Exists(initialPath)) initialPath = "/"; // Last resort
                     }
                }
            }
            // Set CurrentPath directly first. Its setter will handle history.
            CurrentPath = initialPath; 
            
            LoadDriveNodes();
            // LoadDirectoryContents is called by CurrentPath setter.
        }

        private void LoadDriveNodes()
        {
            DirectoryTreeRootNodes.Clear();
            var drives = _fileSystemService.GetLogicalDrives();
            foreach (var driveVm in drives)
            {
                try
                {
                    if (Directory.EnumerateDirectories(driveVm.FullPath).Any())
                    {
                         driveVm.Children.Add(new DirectoryItemViewModel { Name = "Placeholder", FullPath = "Placeholder" });
                    }
                }
                catch(Exception ex)
                {
                    System.Console.WriteLine($"Error checking subdirectories for drive {driveVm.FullPath}: {ex.Message}");
                }
                DirectoryTreeRootNodes.Add(driveVm);
            }
        }

        public void LoadDirectoryContents(string path)
        {
            SelectedDirectoryChildren.Clear();
            if (string.IsNullOrEmpty(path) || !Directory.Exists(path))
            {
                System.Console.WriteLine($"LoadDirectoryContents: Path is null, empty, or does not exist: '{path}'");
                return;
            }
            try
            {
                var contents = _fileSystemService.GetDirectoryContents(path);
                foreach (var itemVm in contents)
                {
                    SelectedDirectoryChildren.Add(itemVm);
                }
            }
            catch (Exception ex)
            {
                System.Console.WriteLine($"Error loading directory contents for {path}: {ex.Message}");
            }
        }

        public void LoadSubdirectories(DirectoryItemViewModel parentNode)
        {
            if (parentNode == null || parentNode.FullPath == "Placeholder") return;
            parentNode.Children.Clear(); 
            try
            {
                var subdirectories = _fileSystemService.GetSubdirectories(parentNode.FullPath);
                foreach (var dirVm in subdirectories)
                {
                     try
                     {
                        if (Directory.EnumerateDirectories(dirVm.FullPath).Any())
                        {
                            dirVm.Children.Add(new DirectoryItemViewModel { Name = "Placeholder", FullPath = "Placeholder" });
                        }
                     }
                     catch(Exception ex)
                     {
                        System.Console.WriteLine($"Error checking subdirectories for {dirVm.FullPath}: {ex.Message}");
                     }
                    parentNode.Children.Add(dirVm);
                }
            }
            catch (Exception ex)
            {
                 System.Console.WriteLine($"Error loading subdirectories for {parentNode.FullPath}: {ex.Message}");
            }
        }
        
        private void ExecuteExpandTreeNode(object parameter)
        {
            if (parameter is DirectoryItemViewModel treeNode)
            {
                if (treeNode.Children.Count == 1 && treeNode.Children[0].FullPath == "Placeholder")
                {
                     LoadSubdirectories(treeNode);
                }
            }
        }

        // History Navigation Commands
        private void ExecuteNavigateBack(object parameter)
        {
            _isNavigatingHistory = true;
            CurrentPath = _history[--_historyIndex];
            _isNavigatingHistory = false;
        }
        private bool CanExecuteNavigateBack(object parameter) => _historyIndex > 0;

        private void ExecuteNavigateForward(object parameter)
        {
            _isNavigatingHistory = true;
            CurrentPath = _history[++_historyIndex];
            _isNavigatingHistory = false;
        }
        private bool CanExecuteNavigateForward(object parameter) => _historyIndex < _history.Count - 1;


        private void ExecuteNavigateUp(object parameter)
        {
            if (string.IsNullOrEmpty(CurrentPath)) return;
            string parentDir = null;
            try
            {
                 parentDir = Path.GetDirectoryName(CurrentPath);
            }
            catch (Exception ex)
            {
                System.Console.WriteLine($"Error getting parent directory for {CurrentPath}: {ex.Message}");
                return;
            }

            if (!string.IsNullOrEmpty(parentDir))
            {
                CurrentPath = parentDir;
            }
        }
        private bool CanExecuteNavigateUp(object parameter)
        {
            if (string.IsNullOrEmpty(CurrentPath)) return false;
            try
            {
                return Path.GetDirectoryName(CurrentPath) != null;
            }
            catch { return false; }
        }

        private void ExecuteNavigateToPath(object parameter)
        {
            if (parameter is string path && !string.IsNullOrWhiteSpace(path))
            {
                if (Directory.Exists(path))
                {
                    CurrentPath = path;
                }
                else if (File.Exists(path)) 
                {
                    CurrentPath = Path.GetDirectoryName(path);
                    SelectedListViewItem = SelectedDirectoryChildren.FirstOrDefault(f => f.FullPath == path);
                }
                else
                {
                    System.Console.WriteLine($"Path not found: {path}");
                }
            }
        }

        private void ExecuteOpenItem(object parameter)
        {
            FileSystemItemViewModel itemToOpen = parameter as FileSystemItemViewModel ?? SelectedListViewItem;
            if (itemToOpen != null)
            {
                if (itemToOpen.IsDirectory)
                {
                    CurrentPath = itemToOpen.FullPath;
                }
                else
                {
                    try
                    {
                        System.Console.WriteLine($"Attempting to open file: {itemToOpen.FullPath}");
                    }
                    catch (System.Exception ex)
                    {
                        System.Console.WriteLine($"Error opening file '{itemToOpen.FullPath}': {ex.Message}");
                    }
                }
            }
        }
        private bool CanExecuteOpenItem(object parameter) => (parameter as FileSystemItemViewModel ?? SelectedListViewItem) != null;
    }
}
