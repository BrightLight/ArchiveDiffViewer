// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ArchivesContent.cs" company="Silverseed.de">
//    (c) 2010 Markus Hastreiter @ Silverseed.de
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

using System.Linq;

namespace Silverseed.ArchiveDiffViewer
{
  using System;
  using System.Windows.Forms;
  using SharpCompress.Archives;

  public partial class ArchivesContent : Form
  {
    private IArchive archiveLeft;

    private IArchive archiveRight;

    /// <summary>
    /// Initializes a new instance of the <see cref="ArchivesContent"/> class.
    /// </summary>
    public ArchivesContent()
    {
      InitializeComponent();

      uxLeftArchiveControl.DoubleClick += this.ArchiveControl_DoubleClick;
      uxRightArchiveControl.DoubleClick += this.ArchiveControl_DoubleClick;
    }

    public void SetArchives(IArchive leftArchive, IArchive rightArchive)
    {
      this.archiveLeft = leftArchive;
      uxLeftArchiveControl.SetArchive(leftArchive);
      this.archiveRight = rightArchive;
      uxRightArchiveControl.SetArchive(rightArchive);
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
      if (!String.IsNullOrEmpty(selectedFileLeft)
        && (!String.IsNullOrEmpty(selectedFileRight)))
      {
        var selectedEntryLeft = this.archiveLeft.Entries.FirstOrDefault(x => x.Key == selectedFileLeft);
        var selectedEntryRight = this.archiveRight.Entries.FirstOrDefault(x => x.Key == selectedFileRight);
        Program.ExecuteDiff(selectedEntryLeft, selectedEntryRight);
      }
    }
  }
}
