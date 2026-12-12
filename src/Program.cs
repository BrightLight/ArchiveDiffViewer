// --------------------------------------------------------------------------------------------------------------------
// <copyright file="Program.cs" company="Silverseed.de">
//    (c) 2010 Markus Hastreiter @ Silverseed.de
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

namespace Silverseed.ArchiveDiffViewer
{
  using System;
  using System.Diagnostics;
  using System.IO;
  using System.Linq;
  using System.Windows.Forms;
  using SharpCompress.Archives;
  
  class Program
  {
    [STAThread]
    static void Main()
    {
      Application.EnableVisualStyles();
      Application.SetCompatibleTextRenderingDefault(false);

      var args = Environment.GetCommandLineArgs();
      if (CheckArgs(args))
      {
        ExecuteDiff(args[1], args[2]);
      }
    }

    private static void ExecuteDiff(string file1, string file2)
    {
      using (var archive1 = ArchiveFactory.OpenArchive(file1))
      using (var archive2 = ArchiveFactory.OpenArchive(file2))
      {
        var leftFiles = archive1.Entries.Where(entry => !entry.IsDirectory).ToArray();
        var rightFiles = archive2.Entries.Where(entry => !entry.IsDirectory).ToArray();

        if (leftFiles.Length == 0 || rightFiles.Length == 0)
        {
          var message = leftFiles.Length == 0 && rightFiles.Length == 0
            ? "Neither archive contains any files to compare."
            : $"The archive \"{Path.GetFileName(leftFiles.Length == 0 ? file1 : file2)}\" contains no files to compare.";
          MessageBox.Show(message, "Archive Diff Viewer", MessageBoxButtons.OK, MessageBoxIcon.Information);
          return;
        }

        if (leftFiles.Length == 1 && rightFiles.Length == 1)
        {
          ExecuteDiff(leftFiles[0], rightFiles[0]);
          return;
        }

        using (var archivesContent = new ArchivesContent())
        {
          archivesContent.SetFiles(leftFiles, rightFiles);
          Application.Run(archivesContent);
        }
      }
    }

    public static void ExecuteDiff(IArchiveEntry file1, IArchiveEntry file2)
    {
      if (ExtractFileFromArchive(file1, out var tempFile1))
      {
        try
        {
          if (ExtractFileFromArchive(file2, out var tempFile2))
          {
            try
            {
              CallExternalDiffViewer(tempFile1, tempFile2);
            }
            finally
            {
              File.Delete(tempFile2);
            }
          }
        }
        finally
        {
          File.Delete(tempFile1);
        }
      }
    }

    private static void CallExternalDiffViewer(string file1, string file2)
    {
      // TODO allow to pass the desired diff viewer via command line argument
      var processStartInfo = new ProcessStartInfo("TortoiseMerge.exe");
      processStartInfo.Arguments = $"\"{file1}\" \"{file2}\"";
      var process = Process.Start(processStartInfo);
      process?.WaitForExit();
    }

    private static bool ExtractFileFromArchive(IArchiveEntry archiveFile, out string tempFileName)
    {
      tempFileName = Path.GetTempFileName();
      archiveFile.WriteToFile(tempFileName);
      return File.Exists(tempFileName);
    }

    private static bool CheckArgs(string[] args)
    {
      if (args.Length != 3)
      {
        Console.WriteLine("Usage:");
        Console.WriteLine("{0} file1 file2", AppDomain.CurrentDomain.FriendlyName);
        return false;
      }

      if (!File.Exists(args[1]))
      {
        Console.WriteLine("File {0} doesn't exist.", args[1]);
        return false;
      }

      if (!File.Exists(args[2]))
      {
        Console.WriteLine("File {0} doesn't exist.", args[2]);
        return false;
      }

      return true;
    }
  }
}
