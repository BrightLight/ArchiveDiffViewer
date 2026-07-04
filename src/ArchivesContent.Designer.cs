namespace Silverseed.ArchiveDiffViewer
{
  partial class ArchivesContent
  {
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
      if (disposing && (components != null))
      {
        components.Dispose();
      }
      base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
      this.uxSplitContainer = new System.Windows.Forms.SplitContainer();
      this.uxLeftArchiveControl = new Silverseed.ArchiveDiffViewer.ArchiveControl();
      this.uxRightArchiveControl = new Silverseed.ArchiveDiffViewer.ArchiveControl();
      this.uxSplitContainer.Panel1.SuspendLayout();
      this.uxSplitContainer.Panel2.SuspendLayout();
      this.uxSplitContainer.SuspendLayout();
      this.SuspendLayout();
      // 
      // uxSplitContainer
      // 
      this.uxSplitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
      this.uxSplitContainer.IsSplitterFixed = true;
      this.uxSplitContainer.Location = new System.Drawing.Point(0, 0);
      this.uxSplitContainer.Name = "uxSplitContainer";
      // 
      // uxSplitContainer.Panel1
      // 
      this.uxSplitContainer.Panel1.Controls.Add(this.uxLeftArchiveControl);
      // 
      // uxSplitContainer.Panel2
      // 
      this.uxSplitContainer.Panel2.Controls.Add(this.uxRightArchiveControl);
      this.uxSplitContainer.Size = new System.Drawing.Size(930, 458);
      this.uxSplitContainer.SplitterDistance = 446;
      this.uxSplitContainer.TabIndex = 0;
      // 
      // uxLeftArchiveControl
      // 
      this.uxLeftArchiveControl.Dock = System.Windows.Forms.DockStyle.Fill;
      this.uxLeftArchiveControl.Location = new System.Drawing.Point(0, 0);
      this.uxLeftArchiveControl.Name = "uxLeftArchiveControl";
      this.uxLeftArchiveControl.Size = new System.Drawing.Size(446, 458);
      this.uxLeftArchiveControl.TabIndex = 0;
      // 
      // uxRightArchiveControl
      // 
      this.uxRightArchiveControl.Dock = System.Windows.Forms.DockStyle.Fill;
      this.uxRightArchiveControl.Location = new System.Drawing.Point(0, 0);
      this.uxRightArchiveControl.Name = "uxRightArchiveControl";
      this.uxRightArchiveControl.Size = new System.Drawing.Size(480, 458);
      this.uxRightArchiveControl.TabIndex = 0;
      // 
      // ArchivesContent
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(930, 458);
      this.Controls.Add(this.uxSplitContainer);
      this.KeyPreview = true;
      this.Name = "ArchivesContent";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
      this.Text = "Select files to compare";
      this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ArchivesContent_KeyDown);
      this.uxSplitContainer.Panel1.ResumeLayout(false);
      this.uxSplitContainer.Panel2.ResumeLayout(false);
      this.uxSplitContainer.ResumeLayout(false);
      this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.SplitContainer uxSplitContainer;
    private ArchiveControl uxLeftArchiveControl;
    private ArchiveControl uxRightArchiveControl;
  }
}