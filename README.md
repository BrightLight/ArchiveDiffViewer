# Archive Diff Viewer

Archive Diff Viewer is a small Windows tool for comparing files inside two archives, such as two revisions of a ZIP file in TortoiseSVN. It extracts the files you want to compare and opens them in TortoiseMerge.

- If each archive contains exactly one file, the comparison opens immediately.
- If either archive contains multiple files, select one file from each list and press **Enter** or double-click a file to compare the selected pair.
- If either archive contains no files, the tool displays a message. Directory entries are ignored when counting files.

## Build from source

From the repository root on Windows, use the .NET 11 SDK to publish a framework-dependent, single-file build for 64-bit Windows:

```powershell
dotnet publish .\src\Silverseed.ArchiveDiffViewer.csproj -c Release -f net11.0-windows -p:PublishProfile=WinX64SingleFile
```

The executable is written to `src\bin\Release\net11.0-windows\win-x64\publish` and requires the .NET 11 Desktop Runtime (x64) to run. The project also targets .NET Framework 4.8.1. To publish that build, use `-f net481` and choose a separate output folder. Keep `Silverseed.ArchiveDiffViewer.exe` with the other files in its publish folder.

A Release publish with SDK 11.0.101 produced a 2,518,983-byte (2.40 MiB) executable with embedded debugging symbols; the size may vary with SDK and dependency versions.

## Configure TortoiseSVN for ZIP files

1. In Windows Explorer, right-click an SVN working copy and choose **TortoiseSVN → Settings**.
2. Go to **External Programs → Diff Viewer**. Under the settings for comparing file revisions, click **Advanced…**, then **Add…**.
3. Enter `.zip` as the extension. In the external program field, enter the following command and replace the executable path with the full path to your copy:

   ```text
   "C:\Tools\ArchiveDiffViewer\Silverseed.ArchiveDiffViewer.exe" %base %mine
   ```

   TortoiseSVN substitutes the path to the base revision for `%base` and the path to your working copy file for `%mine` when you compare against BASE. TortoiseSVN quotes the substituted paths for you.

4. Confirm the dialogs. To try it, right-click a modified, versioned `.zip` file and choose **TortoiseSVN → Diff**.

Add a separate rule for each additional archive extension you use and that [SharpCompress](https://github.com/adamhathcock/sharpcompress) can open. See the [TortoiseSVN Diff Viewer settings](https://tortoisesvn.net/docs/release/TortoiseSVN_en/tsvn-dug-settings.html#tsvn-dug-settings-progs-diff) for more about extension-specific rules and placeholders.

Archive Diff Viewer launches `TortoiseMerge.exe` by name. If the file comparison fails to open, check that TortoiseMerge is installed and that its directory is on your Windows `PATH`. The default TortoiseSVN installation typically puts it in `C:\Program Files\TortoiseSVN\bin`.

## Compare two archives directly

In PowerShell, from the publish folder, pass the two archive paths in comparison order:

```powershell
.\Silverseed.ArchiveDiffViewer.exe "C:\Archives\before.zip" "C:\Archives\after.zip"
```

## License

[MIT](LICENSE)
