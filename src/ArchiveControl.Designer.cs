namespace Silverseed.ArchiveDiffViewer
{
  partial class ArchiveControl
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

    #region Component Designer generated code

    /// <summary> 
    /// Required method for Designer support - do not modify 
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
      this.uxTopPanel = new System.Windows.Forms.Panel();
      this.uxArchiveNameTextBox = new System.Windows.Forms.TextBox();
      this.uxFilesListBox = new System.Windows.Forms.ListBox();
      this.uxBottomPanel = new System.Windows.Forms.Panel();
      this.uxStatusLabel = new System.Windows.Forms.Label();
      this.uxTopPanel.SuspendLayout();
      this.uxBottomPanel.SuspendLayout();
      this.SuspendLayout();
      // 
      // uxTopPanel
      // 
      this.uxTopPanel.Controls.Add(this.uxArchiveNameTextBox);
      this.uxTopPanel.Dock = System.Windows.Forms.DockStyle.Top;
      this.uxTopPanel.Location = new System.Drawing.Point(0, 0);
      this.uxTopPanel.Name = "uxTopPanel";
      this.uxTopPanel.Size = new System.Drawing.Size(389, 27);
      this.uxTopPanel.TabIndex = 0;
      // 
      // uxArchiveNameTextBox
      // 
      this.uxArchiveNameTextBox.Dock = System.Windows.Forms.DockStyle.Top;
      this.uxArchiveNameTextBox.Location = new System.Drawing.Point(0, 0);
      this.uxArchiveNameTextBox.Name = "uxArchiveNameTextBox";
      this.uxArchiveNameTextBox.ReadOnly = true;
      this.uxArchiveNameTextBox.Size = new System.Drawing.Size(389, 20);
      this.uxArchiveNameTextBox.TabIndex = 0;
      this.uxArchiveNameTextBox.TabStop = false;
      // 
      // uxFilesListBox
      // 
      this.uxFilesListBox.Dock = System.Windows.Forms.DockStyle.Fill;
      this.uxFilesListBox.FormattingEnabled = true;
      this.uxFilesListBox.Location = new System.Drawing.Point(0, 27);
      this.uxFilesListBox.Name = "uxFilesListBox";
      this.uxFilesListBox.Size = new System.Drawing.Size(389, 368);
      this.uxFilesListBox.TabIndex = 1;
      this.uxFilesListBox.DoubleClick += new System.EventHandler(this.uxFilesListBox_DoubleClick);
      // 
      // uxBottomPanel
      // 
      this.uxBottomPanel.Controls.Add(this.uxStatusLabel);
      this.uxBottomPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
      this.uxBottomPanel.Location = new System.Drawing.Point(0, 399);
      this.uxBottomPanel.Name = "uxBottomPanel";
      this.uxBottomPanel.Size = new System.Drawing.Size(389, 20);
      this.uxBottomPanel.TabIndex = 2;
      // 
      // uxStatusLabel
      // 
      this.uxStatusLabel.AutoSize = true;
      this.uxStatusLabel.Location = new System.Drawing.Point(3, 0);
      this.uxStatusLabel.Name = "uxStatusLabel";
      this.uxStatusLabel.Size = new System.Drawing.Size(35, 13);
      this.uxStatusLabel.TabIndex = 0;
      this.uxStatusLabel.Text = "label1";
      // 
      // ArchiveControl
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.Controls.Add(this.uxFilesListBox);
      this.Controls.Add(this.uxBottomPanel);
      this.Controls.Add(this.uxTopPanel);
      this.Name = "ArchiveControl";
      this.Size = new System.Drawing.Size(389, 419);
      this.uxTopPanel.ResumeLayout(false);
      this.uxTopPanel.PerformLayout();
      this.uxBottomPanel.ResumeLayout(false);
      this.uxBottomPanel.PerformLayout();
      this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.Panel uxTopPanel;
    private System.Windows.Forms.TextBox uxArchiveNameTextBox;
    private System.Windows.Forms.ListBox uxFilesListBox;
    private System.Windows.Forms.Panel uxBottomPanel;
    private System.Windows.Forms.Label uxStatusLabel;
  }
}
