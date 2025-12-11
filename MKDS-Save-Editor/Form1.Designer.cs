
namespace MKDS_Save_Editor
{
	partial class Form1
	{
		/// <summary>
		///  Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		///  Clean up any resources being used.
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
		///  Required method for Designer support - do not modify
		///  the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			numGhostId1 = new System.Windows.Forms.NumericUpDown();
			btnSaveGhost = new System.Windows.Forms.Button();
			button1 = new System.Windows.Forms.Button();
			lblDetails1 = new System.Windows.Forms.Label();
			btnDeleteGhost = new System.Windows.Forms.Button();
			menuStrip1 = new System.Windows.Forms.MenuStrip();
			fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			saveAsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
			exportEmblemToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			importEmblemToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			ghostsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			loadAsPersonalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			loadAsDownloadedToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			label1 = new System.Windows.Forms.Label();
			file1Panel = new System.Windows.Forms.Panel();
			fileLabel = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)numGhostId1).BeginInit();
			menuStrip1.SuspendLayout();
			file1Panel.SuspendLayout();
			SuspendLayout();
			// 
			// numGhostId1
			// 
			numGhostId1.Location = new System.Drawing.Point(59, 3);
			numGhostId1.Maximum = new decimal(new int[] { 41, 0, 0, 0 });
			numGhostId1.Name = "numGhostId1";
			numGhostId1.Size = new System.Drawing.Size(57, 23);
			numGhostId1.TabIndex = 2;
			numGhostId1.ValueChanged += numGhostId1_ValueChanged;
			// 
			// btnSaveGhost
			// 
			btnSaveGhost.Location = new System.Drawing.Point(154, 3);
			btnSaveGhost.Name = "btnSaveGhost";
			btnSaveGhost.Size = new System.Drawing.Size(75, 23);
			btnSaveGhost.TabIndex = 3;
			btnSaveGhost.Text = "Save";
			btnSaveGhost.UseVisualStyleBackColor = true;
			btnSaveGhost.Click += btnSaveGhost_Click;
			// 
			// button1
			// 
			button1.Location = new System.Drawing.Point(41, 315);
			button1.Name = "button1";
			button1.Size = new System.Drawing.Size(75, 23);
			button1.TabIndex = 5;
			button1.Text = "test";
			button1.UseVisualStyleBackColor = true;
			button1.Click += btnSaveEmblem_Click;
			// 
			// lblDetails1
			// 
			lblDetails1.AutoSize = true;
			lblDetails1.BackColor = System.Drawing.SystemColors.Control;
			lblDetails1.Location = new System.Drawing.Point(12, 31);
			lblDetails1.Name = "lblDetails1";
			lblDetails1.Size = new System.Drawing.Size(38, 15);
			lblDetails1.TabIndex = 6;
			lblDetails1.Text = "label1";
			// 
			// btnDeleteGhost
			// 
			btnDeleteGhost.Location = new System.Drawing.Point(154, 32);
			btnDeleteGhost.Name = "btnDeleteGhost";
			btnDeleteGhost.Size = new System.Drawing.Size(75, 23);
			btnDeleteGhost.TabIndex = 8;
			btnDeleteGhost.Text = "Delete";
			btnDeleteGhost.UseVisualStyleBackColor = true;
			btnDeleteGhost.Click += btnDeleteGhost_Click;
			// 
			// menuStrip1
			// 
			menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { fileToolStripMenuItem, ghostsToolStripMenuItem });
			menuStrip1.Location = new System.Drawing.Point(0, 0);
			menuStrip1.Name = "menuStrip1";
			menuStrip1.Size = new System.Drawing.Size(242, 24);
			menuStrip1.TabIndex = 9;
			menuStrip1.Text = "menuStrip1";
			// 
			// fileToolStripMenuItem
			// 
			fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { openToolStripMenuItem, saveToolStripMenuItem, saveAsToolStripMenuItem, toolStripSeparator1, exportEmblemToolStripMenuItem, importEmblemToolStripMenuItem });
			fileToolStripMenuItem.Name = "fileToolStripMenuItem";
			fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
			fileToolStripMenuItem.Text = "File";
			// 
			// openToolStripMenuItem
			// 
			openToolStripMenuItem.Name = "openToolStripMenuItem";
			openToolStripMenuItem.Size = new System.Drawing.Size(166, 22);
			openToolStripMenuItem.Text = "Open";
			openToolStripMenuItem.Click += btnMenuOpenFile_Click;
			// 
			// saveToolStripMenuItem
			// 
			saveToolStripMenuItem.Name = "saveToolStripMenuItem";
			saveToolStripMenuItem.Size = new System.Drawing.Size(166, 22);
			saveToolStripMenuItem.Text = "Save";
			saveToolStripMenuItem.Click += saveToolStripMenuItem_Click;
			// 
			// saveAsToolStripMenuItem
			// 
			saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
			saveAsToolStripMenuItem.Size = new System.Drawing.Size(166, 22);
			saveAsToolStripMenuItem.Text = "Save As...";
			saveAsToolStripMenuItem.Click += menuSaveAs_Click;
			// 
			// toolStripSeparator1
			// 
			toolStripSeparator1.Name = "toolStripSeparator1";
			toolStripSeparator1.Size = new System.Drawing.Size(163, 6);
			// 
			// exportEmblemToolStripMenuItem
			// 
			exportEmblemToolStripMenuItem.Name = "exportEmblemToolStripMenuItem";
			exportEmblemToolStripMenuItem.Size = new System.Drawing.Size(166, 22);
			exportEmblemToolStripMenuItem.Text = "Export Emblem...";
			exportEmblemToolStripMenuItem.Click += exportEmblemToolStripMenuItem_Click;
			// 
			// importEmblemToolStripMenuItem
			// 
			importEmblemToolStripMenuItem.Name = "importEmblemToolStripMenuItem";
			importEmblemToolStripMenuItem.Size = new System.Drawing.Size(166, 22);
			importEmblemToolStripMenuItem.Text = "Import Emblem...";
			importEmblemToolStripMenuItem.Click += importEmblemToolStripMenuItem_Click;
			// 
			// ghostsToolStripMenuItem
			// 
			ghostsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { loadAsPersonalToolStripMenuItem, loadAsDownloadedToolStripMenuItem });
			ghostsToolStripMenuItem.Name = "ghostsToolStripMenuItem";
			ghostsToolStripMenuItem.Size = new System.Drawing.Size(55, 20);
			ghostsToolStripMenuItem.Text = "Ghosts";
			// 
			// loadAsPersonalToolStripMenuItem
			// 
			loadAsPersonalToolStripMenuItem.Name = "loadAsPersonalToolStripMenuItem";
			loadAsPersonalToolStripMenuItem.Size = new System.Drawing.Size(184, 22);
			loadAsPersonalToolStripMenuItem.Text = "Load as Personal";
			loadAsPersonalToolStripMenuItem.Click += btnLoadGhostPersonal_Click;
			// 
			// loadAsDownloadedToolStripMenuItem
			// 
			loadAsDownloadedToolStripMenuItem.Name = "loadAsDownloadedToolStripMenuItem";
			loadAsDownloadedToolStripMenuItem.Size = new System.Drawing.Size(184, 22);
			loadAsDownloadedToolStripMenuItem.Text = "Load as Downloaded";
			loadAsDownloadedToolStripMenuItem.Click += btnLoadGhostDownloaded_Click;
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Location = new System.Drawing.Point(12, 5);
			label1.Name = "label1";
			label1.Size = new System.Drawing.Size(41, 15);
			label1.TabIndex = 10;
			label1.Text = "Ghost:";
			// 
			// file1Panel
			// 
			file1Panel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			file1Panel.Controls.Add(btnSaveGhost);
			file1Panel.Controls.Add(label1);
			file1Panel.Controls.Add(numGhostId1);
			file1Panel.Controls.Add(btnDeleteGhost);
			file1Panel.Controls.Add(lblDetails1);
			file1Panel.Enabled = false;
			file1Panel.Location = new System.Drawing.Point(0, 44);
			file1Panel.Name = "file1Panel";
			file1Panel.Size = new System.Drawing.Size(242, 209);
			file1Panel.TabIndex = 11;
			// 
			// fileLabel
			// 
			fileLabel.AutoSize = true;
			fileLabel.Location = new System.Drawing.Point(11, 25);
			fileLabel.Name = "fileLabel";
			fileLabel.Size = new System.Drawing.Size(100, 15);
			fileLabel.TabIndex = 12;
			fileLabel.Text = "Loaded file: None";
			// 
			// Form1
			// 
			AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			ClientSize = new System.Drawing.Size(242, 253);
			Controls.Add(fileLabel);
			Controls.Add(file1Panel);
			Controls.Add(button1);
			Controls.Add(menuStrip1);
			MainMenuStrip = menuStrip1;
			Name = "Form1";
			Text = "MKDS Ghost Transfer";
			((System.ComponentModel.ISupportInitialize)numGhostId1).EndInit();
			menuStrip1.ResumeLayout(false);
			menuStrip1.PerformLayout();
			file1Panel.ResumeLayout(false);
			file1Panel.PerformLayout();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private System.Windows.Forms.NumericUpDown numGhostId1;
		private System.Windows.Forms.Button btnSaveGhost;
		private System.Windows.Forms.Button button1;
		private System.Windows.Forms.Label lblDetails1;
		private System.Windows.Forms.Button btnDeleteGhost;
		private System.Windows.Forms.MenuStrip menuStrip1;
		private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem saveAsToolStripMenuItem;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.ToolStripMenuItem ghostsToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem loadAsPersonalToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem loadAsDownloadedToolStripMenuItem;
		private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
		private System.Windows.Forms.ToolStripMenuItem exportEmblemToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem importEmblemToolStripMenuItem;
		private System.Windows.Forms.Panel file1Panel;
		private System.Windows.Forms.Label fileLabel;
	}
}

