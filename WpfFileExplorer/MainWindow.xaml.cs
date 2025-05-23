// WpfFileExplorer/MainWindow.xaml.cs
using System.Windows;
using System.Windows.Controls; // Required for TreeViewSelectedItemChangedEventArgs, MouseButtonEventArgs
using System.Windows.Input; // Required for MouseButtonEventArgs


namespace WpfFileExplorer
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel(); // Set DataContext
        }

        private void FolderTreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (DataContext is MainViewModel viewModel && e.NewValue is DirectoryItemViewModel selectedItem)
            {
                viewModel.SelectedTreeViewItem = selectedItem;
            }
        }

        private void FileListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is MainViewModel viewModel)
            {
                if (viewModel.OpenItemCommand.CanExecute(FileListView.SelectedItem))
                {
                    viewModel.OpenItemCommand.Execute(FileListView.SelectedItem);
                }
            }
        }
    }
}
