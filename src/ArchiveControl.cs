// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ArchiveControl.cs" company="Silverseed.de">
//    (c) 2010 Markus Hastreiter @ Silverseed.de
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

namespace Silverseed.ArchiveDiffViewer
{
  using System;
  using System.Windows.Forms;
  using SharpCompress.Archives;

  public partial class ArchiveControl : UserControl
  {
    /// <summary>
    /// Initializes a new instance of the <see cref="ArchiveControl"/> class.
    /// </summary>
    public ArchiveControl()
    {
      InitializeComponent();

      uxFilesListBox.Format += (sender, e) => e.Value = ((IArchiveEntry)e.ListItem).Key;
    }

    public void SetFiles(IArchiveEntry[] files)
    {
      uxStatusLabel.Text = $"{files.Length} file(s)";
      uxFilesListBox.Items.Clear();
      uxFilesListBox.Items.AddRange(files);
      if (files.Length > 0)
      {
        uxFilesListBox.SelectedIndex = 0;
      }
    }

    public IArchiveEntry GetSelectedFile()
    {
      return uxFilesListBox.SelectedItem as IArchiveEntry;
    }

    /// <summary>
    /// Handles the DoubleClick event of the uxFilesListBox control.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
    private void uxFilesListBox_DoubleClick(object sender, EventArgs e)
    {
      this.OnDoubleClick(e);
    }
  }
}
