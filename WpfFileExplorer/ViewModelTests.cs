// WpfFileExplorer/ViewModelTests.cs
// Placeholder for NUnit or MSTest attributes and classes
// using NUnit.Framework; // Example if NUnit was available
// [TestFixture] // Example

using System;
using System.IO;
using System.Linq;
using System.Collections.Generic; // Required for List

// Simulating NUnit/MSTest attributes for clarity
namespace WpfFileExplorer.Tests
{
    // [TestClass] // Example for MSTest
    public class MainViewModelTests
    {
        private MainViewModel _viewModel;

        // [SetUp] or [TestInitialize]
        public void Setup()
        {
            _viewModel = new MainViewModel();
            // In a real test environment with mocking:
            // var mockFileSystemService = new Mock<IFileSystemService>(); 
            // // Setup mock behavior for GetLogicalDrives, GetSubdirectories, GetDirectoryContents
            // _viewModel = new MainViewModel(mockFileSystemService.Object);
        }

        // [Test]
        public void NavigateToPath_AddsToHistory()
        {
            Setup(); 
            string initialPath = _viewModel.CurrentPath;
            // Use a path that's likely to be valid for testing basic history, even if dir doesn't exist
            string newPath = Path.Combine(initialPath ?? "C:\\temp", "TestDir1"); 
                                                                     // Use C:	emp as fallback if initialPath is null

            _viewModel.CurrentPath = newPath; 

            bool pathIsCorrect = _viewModel.CurrentPath == newPath;
            bool canGoBack = _viewModel.NavigateBackCommand.CanExecute(null);
            bool canGoForward = _viewModel.NavigateForwardCommand.CanExecute(null);

            Console.WriteLine($"Test NavigateToPath_AddsToHistory: PathCorrect = {pathIsCorrect} (Expected True), CurrentPath = {_viewModel.CurrentPath}");
            Console.WriteLine($"CanGoBack = {canGoBack} (Expected True)");
            Console.WriteLine($"CanGoForward = {canGoForward} (Expected False)");
        }

        // [Test]
        public void Navigation_BackAndForward_Correctness()
        {
            Setup();
            string path1 = _viewModel.CurrentPath ?? "C:\\temp\\Path1"; // Fallback for initial path
            string path2 = Path.Combine(Path.GetDirectoryName(path1), "TestDirA"); // Ensure path2 is sibling of path1's parent
            string path3 = Path.Combine(Path.GetDirectoryName(path1), "TestDirB");


            _viewModel.CurrentPath = path1; // Set defined start point
            _viewModel.CurrentPath = path2; // Nav 1
            _viewModel.CurrentPath = path3; // Nav 2

            Console.WriteLine($"Initial State: CurrentPath = {_viewModel.CurrentPath} (Expected {path3})");
            Console.WriteLine($"CanGoBack = {_viewModel.NavigateBackCommand.CanExecute(null)} (Expected True)");
            Console.WriteLine($"CanGoForward = {_viewModel.NavigateForwardCommand.CanExecute(null)} (Expected False)");

            _viewModel.NavigateBackCommand.Execute(null); // Go back to path2
            Console.WriteLine($"After Back: CurrentPath = {_viewModel.CurrentPath} (Expected {path2})");
            Console.WriteLine($"CanGoBack = {_viewModel.NavigateBackCommand.CanExecute(null)} (Expected True)");
            Console.WriteLine($"CanGoForward = {_viewModel.NavigateForwardCommand.CanExecute(null)} (Expected True)");

            _viewModel.NavigateForwardCommand.Execute(null); // Go forward to path3
            Console.WriteLine($"After Forward: CurrentPath = {_viewModel.CurrentPath} (Expected {path3})");
            Console.WriteLine($"CanGoBack = {_viewModel.NavigateBackCommand.CanExecute(null)} (Expected True)");
            Console.WriteLine($"CanGoForward = {_viewModel.NavigateForwardCommand.CanExecute(null)} (Expected False)");
        }
        
        // [Test]
        public void NavigateUp_FromDirectory_GoesToParent()
        {
            Setup();
            string initialPath = Path.Combine(Path.GetTempPath(), "TestParent", "TestChild");
            // Ensure the viewModel starts with this path for the test
             _viewModel.CurrentPath = initialPath; // Set it explicitly
            string expectedParentPath = Path.GetDirectoryName(initialPath);
            
            bool canNavigateUpInitial = _viewModel.NavigateUpCommand.CanExecute(null);
            _viewModel.NavigateUpCommand.Execute(null);
            
            Console.WriteLine($"NavigateUp: InitialCanExecute = {canNavigateUpInitial} (Expected True if not root)");
            Console.WriteLine($"CurrentPath = {_viewModel.CurrentPath}, Expected = {expectedParentPath}");
        }

        // [Test]
        public void NavigateUp_AtRoot_DoesNotChangePathOrError()
        {
            Setup();
            var drives = DriveInfo.GetDrives();
            if (drives.Any(d => d.IsReady))
            {
                string rootPath = drives.First(d => d.IsReady).RootDirectory.FullName;
                _viewModel.CurrentPath = rootPath;

                bool canNavigateUpAtRoot = _viewModel.NavigateUpCommand.CanExecute(null);
                _viewModel.NavigateUpCommand.Execute(null);
                
                Console.WriteLine($"NavigateUp At Root: CanExecute = {canNavigateUpAtRoot} (Expected False or True depending on strict root def)");
                Console.WriteLine($"CurrentPath = {_viewModel.CurrentPath}, Expected = {rootPath}");
            }
            else
            {
                Console.WriteLine("NavigateUp_AtRoot_DoesNotChangePathOrError: No drives ready, test skipped.");
            }
        }
    }

    // [TestClass]
    public class FileSystemItemViewModelTests
    {
        // [Test]
        public void DisplaySize_Folder_ShowsDir()
        {
            var item = new FileSystemItemViewModel { Name = "TestFolder", IsDirectory = true };
            Console.WriteLine($"DisplaySize Folder: Actual = {item.DisplaySize}, Expected = <DIR>");
        }
        
        public void DisplaySize_File_FormatsCorrectly(long size, string expected)
        {
            var item = new FileSystemItemViewModel { Name = "TestFile.txt", IsDirectory = false, Size = size };
            Console.WriteLine($"DisplaySize File (Size: {size}): Actual = {item.DisplaySize}, Expected = {expected}");
        }
        
        public void RunDisplaySizeFileTests()
        {
             DisplaySize_File_FormatsCorrectly(500, "500 B");
             DisplaySize_File_FormatsCorrectly(1500, "1 KB"); 
             DisplaySize_File_FormatsCorrectly(1500000, "1464 KB"); 
             DisplaySize_File_FormatsCorrectly(1024*1024*2, "2 MB");
             DisplaySize_File_FormatsCorrectly(1024L*1024L*1024L*3, "3 GB");
        }

        // [Test]
        public void Type_Folder_ShowsFolder()
        {
            var item = new FileSystemItemViewModel { Name = "My Dir", IsDirectory = true };
            Console.WriteLine($"Type Folder: Actual = {item.Type}, Expected = Folder");
        }

        // [Test]
        public void Type_File_ShowsExtension()
        {
            var item = new FileSystemItemViewModel { Name = "myfile.txt", IsDirectory = false };
            Console.WriteLine($"Type File Ext (txt): Actual = {item.Type}, Expected = .txt");

            item = new FileSystemItemViewModel { Name = "archive.tar.gz", IsDirectory = false };
            Console.WriteLine($"Type File Ext (tar.gz): Actual = {item.Type}, Expected = .gz");
        }
    }
}

// Simple runner to simulate test execution for logging purposes
public static class TestRunner
{
    public static void Run()
    {
        Console.WriteLine("--- Running MainViewModelTests ---");
        var vmTests = new WpfFileExplorer.Tests.MainViewModelTests();
        vmTests.NavigateToPath_AddsToHistory();
        vmTests.Navigation_BackAndForward_Correctness();
        vmTests.NavigateUp_FromDirectory_GoesToParent();
        vmTests.NavigateUp_AtRoot_DoesNotChangePathOrError();

        Console.WriteLine("\n--- Running FileSystemItemViewModelTests ---"); // Escaped backslash
        var fsVmTests = new WpfFileExplorer.Tests.FileSystemItemViewModelTests();
        fsVmTests.DisplaySize_Folder_ShowsDir(); // Corrected method name
        fsVmTests.RunDisplaySizeFileTests(); 
        fsVmTests.Type_Folder_ShowsFolder();
        fsVmTests.Type_File_ShowsExtension();
    }
}
