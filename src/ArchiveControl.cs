// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ArchiveControl.cs" company="Silverseed.de">
//    (c) 2010 Markus Hastreiter @ Silverseed.de
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

using System.Linq;

namespace Silverseed.ArchiveDiffViewer
{
  using System;
  using System.ComponentModel;
  using System.Windows.Forms;
  using SharpCompress.Archives;

  public partial class ArchiveControl : UserControl
  {
    private readonly BindingList<string> files = new BindingList<string>();

    /// <summary>
    /// Initializes a new instance of the <see cref="ArchiveControl"/> class.
    /// </summary>
    public ArchiveControl()
    {
      InitializeComponent();

      uxFilesListBox.DataSource = this.files;
    }

    public void SetArchive(IArchive archive)
    {
      //TODOuxArchiveNameTextBox.Text = archive.FileName;
      uxStatusLabel.Text = $"{archive.Entries.Count()} file(s)";
      this.files.Clear();
      foreach (var file in archive.Entries.Select(x => x.Key))
      {
        this.files.Add(file);
      }
    }

    public string GetSelectedFile()
    {
      if ((uxFilesListBox.SelectedIndex > -1)
        && (uxFilesListBox.SelectedIndex < this.files.Count))
      {
        return this.files[this.uxFilesListBox.SelectedIndex];
      }

      return String.Empty;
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