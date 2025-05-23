using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace WpfFileExplorer
{
    public class FileSystemService
    {
        public List<DirectoryItemViewModel> GetLogicalDrives()
        {
            var drives = new List<DirectoryItemViewModel>();
            try
            {
                foreach (var drive in DriveInfo.GetDrives())
                {
                    if (drive.IsReady)
                    {
                        drives.Add(new DirectoryItemViewModel { FullPath = drive.RootDirectory.FullName });
                    }
                }
            }
            catch (Exception ex) // Catch potential exceptions like IOException or UnauthorizedAccessException
            {
                Console.WriteLine($"Error getting drives: {ex.Message}");
                // Optionally, add a placeholder or error node to the UI
            }
            return drives;
        }

        public List<DirectoryItemViewModel> GetSubdirectories(string path, bool includeHidden = false)
        {
            var subdirectories = new List<DirectoryItemViewModel>();
            try
            {
                var dirInfo = new DirectoryInfo(path);
                foreach (var directory in dirInfo.GetDirectories())
                {
                    if (!includeHidden && (directory.Attributes & FileAttributes.Hidden) == FileAttributes.Hidden)
                        continue;
                    
                    // Corrected: Simply add the directory item. Lazy loading will handle children.
                    subdirectories.Add(new DirectoryItemViewModel { FullPath = directory.FullName });
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Access denied to: {path}. {ex.Message}");
            }
            catch (DirectoryNotFoundException ex)
            {
                Console.WriteLine($"Directory not found: {path}. {ex.Message}");
            }
            catch (Exception ex) 
            {
                Console.WriteLine($"Error getting subdirectories for {path}: {ex.Message}");
            }
            return subdirectories;
        }

        public List<FileSystemItemViewModel> GetDirectoryContents(string path, bool includeHidden = false)
        {
            var items = new List<FileSystemItemViewModel>();
            try
            {
                var dirInfo = new DirectoryInfo(path);

                foreach (var directory in dirInfo.GetDirectories())
                {
                    if (!includeHidden && (directory.Attributes & FileAttributes.Hidden) == FileAttributes.Hidden)
                        continue;
                    
                    items.Add(new FileSystemItemViewModel
                    {
                        Name = directory.Name,
                        FullPath = directory.FullName,
                        IsDirectory = true,
                        DateModified = directory.LastWriteTime
                    });
                }

                foreach (var file in dirInfo.GetFiles())
                {
                    if (!includeHidden && (file.Attributes & FileAttributes.Hidden) == FileAttributes.Hidden)
                        continue;

                    items.Add(new FileSystemItemViewModel
                    {
                        Name = file.Name,
                        FullPath = file.FullName,
                        IsDirectory = false,
                        Size = file.Length,
                        DateModified = file.LastWriteTime
                    });
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Access denied to: {path}. {ex.Message}");
            }
            catch (DirectoryNotFoundException ex)
            {
                Console.WriteLine($"Directory not found: {path}. {ex.Message}");
            }
            catch (Exception ex)
            {
                 Console.WriteLine($"Error getting directory contents for {path}: {ex.Message}");
            }
            return items.OrderByDescending(item => item.IsDirectory).ThenBy(item => item.Name).ToList();
        }
        
        public FileSystemItemViewModel GetFileSystemItem(string path)
        {
            try
            {
                if (Directory.Exists(path))
                {
                    var dirInfo = new DirectoryInfo(path);
                    return new FileSystemItemViewModel
                    {
                        Name = dirInfo.Name,
                        FullPath = dirInfo.FullName,
                        IsDirectory = true,
                        DateModified = dirInfo.LastWriteTime
                    };
                }
                else if (File.Exists(path))
                {
                    var fileInfo = new FileInfo(path);
                    return new FileSystemItemViewModel
                    {
                        Name = fileInfo.Name,
                        FullPath = fileInfo.FullName,
                        IsDirectory = false,
                        Size = fileInfo.Length,
                        DateModified = fileInfo.LastWriteTime
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting file system item for {path}: {ex.Message}");
            }
            return null; 
        }
    }
}
