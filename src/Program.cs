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
      var archive1 = ArchiveFactory.OpenArchive(file1);
      var archive2 = ArchiveFactory.OpenArchive(file2);

      if ((archive1.Entries.Count() == 1)
        && (archive2.Entries.Count() == 1))
      {
        ExecuteDiff(
          archive1.Entries.First(),
          archive2.Entries.First());
      }
      else
      {
        var newArchivesContent = new ArchivesContent();
        newArchivesContent.SetArchives(archive1, archive2);
        Application.Run(newArchivesContent);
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
