using System;
using System.Collections.Generic;
using System.IO;

internal static class Explorer
{
    public static DirectoryInfo CurrentRoot { get; private set; }
    private static List<DirectoryInfo> directory_tree = [];

    public static bool IsRoot => directory_tree.Count <= 1;

    public static IEnumerable<DirectoryInfo> DirectoyTree => directory_tree;

    public static IEnumerable<FileSystemInfo> CurrentEntires => CurrentDirectory?.EnumerateFileSystemInfos() ?? [];

    public static DirectoryInfo CurrentDirectory { get; private set; }
    private static DateTime current_dir_change;

    public static FileInfo CurrentFile { get; private set; }
    private static DateTime current_file_change;

    public static void SetRoot(DirectoryInfo di)
    {
        CurrentRoot = di;
        directory_tree = [CurrentRoot];

        CurrentDirectory = di;
        current_dir_change = default;

        CurrentFile = null;
        current_file_change = default;
    }

    public static void RefreshDirectory(Action OnRefresh = null, bool force = false)
    {
        if (CurrentDirectory == null) return;
        CurrentDirectory.Refresh();

        DateTime change = CurrentDirectory.LastWriteTimeUtc;

        if (current_dir_change != change || force)
        {
            current_dir_change = change;
            OnRefresh?.Invoke();
        }
    }

    public static void RefreshFile(Action OnRefresh = null, bool force = false)
    {
        if (CurrentFile == null) return;
        CurrentFile.Refresh();

        DateTime change = CurrentFile.LastWriteTimeUtc;

        if (current_file_change != change || force)
        {
            current_file_change = change;
            OnRefresh?.Invoke();
        }
    }

    public static void Descend(DirectoryInfo di)
    {
        directory_tree.Add(di);
        CurrentDirectory = di;

        RefreshDirectory(force: true);
    }

    public static void Ascend()
    {
        if (IsRoot) return;
        directory_tree.RemoveAt(directory_tree.Count - 1);
        CurrentDirectory = directory_tree[directory_tree.Count - 1];

        RefreshDirectory(force: true);
    }

    public static void SelectFile(FileInfo fi)
    {
        CurrentFile = fi;
        RefreshFile(force: true);
    }
}
