// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ArchivesContent.cs" company="Silverseed.de">
//    (c) 2010 Markus Hastreiter @ Silverseed.de
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

namespace Silverseed.ArchiveDiffViewer
{
  using System;
  using System.Windows.Forms;
  using SharpCompress.Archives;

  public partial class ArchivesContent : Form
  {
    /// <summary>
    /// Initializes a new instance of the <see cref="ArchivesContent"/> class.
    /// </summary>
    public ArchivesContent()
    {
      InitializeComponent();

      uxLeftArchiveControl.DoubleClick += this.ArchiveControl_DoubleClick;
      uxRightArchiveControl.DoubleClick += this.ArchiveControl_DoubleClick;
    }

    public void SetFiles(IArchiveEntry[] leftFiles, IArchiveEntry[] rightFiles)
    {
      uxLeftArchiveControl.SetFiles(leftFiles);
      uxRightArchiveControl.SetFiles(rightFiles);
    }

    private void ArchivesContent_KeyDown(object sender, KeyEventArgs e)
    {
      switch (e.KeyData)
      {
        case Keys.Return:
          this.ExecuteDiffForSelectedFiles();
          break;
        case Keys.Escape:
          this.Close();
          break;
      }
    }

    /// <summary>
    /// Handles the DoubleClick event of the ArchiveControl control.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
    private void ArchiveControl_DoubleClick(object sender, EventArgs e)
    {
      this.ExecuteDiffForSelectedFiles();
    }

    private void ExecuteDiffForSelectedFiles()
    {
      var selectedFileLeft = uxLeftArchiveControl.GetSelectedFile();
      var selectedFileRight = uxRightArchiveControl.GetSelectedFile();
      if (selectedFileLeft != null && selectedFileRight != null)
      {
        Program.ExecuteDiff(selectedFileLeft, selectedFileRight);
      }
    }
  }
}
