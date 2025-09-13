namespace APPR_TabsAndMenus_22SD_lucasknaapen
{
    partial class Form1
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
            this.tbcMainLkna = new System.Windows.Forms.TabControl();
            this.tbpRedLkna = new System.Windows.Forms.TabPage();
            this.tbpGreenLkna = new System.Windows.Forms.TabPage();
            this.tbpBlueLkna = new System.Windows.Forms.TabPage();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.msiTamLkna = new System.Windows.Forms.ToolStripMenuItem();
            this.msiTamAboutLkna = new System.Windows.Forms.ToolStripMenuItem();
            this.msiTamQuitLkna = new System.Windows.Forms.ToolStripMenuItem();
            this.msiViewLkna = new System.Windows.Forms.ToolStripMenuItem();
            this.msiViewRedLkna = new System.Windows.Forms.ToolStripMenuItem();
            this.msiViewGreenLkna = new System.Windows.Forms.ToolStripMenuItem();
            this.msiViewBlueLkna = new System.Windows.Forms.ToolStripMenuItem();
            this.yellowToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tbpYellowLkna = new System.Windows.Forms.TabPage();
            this.tbcMainLkna.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tbcMainLkna
            // 
            this.tbcMainLkna.Controls.Add(this.tbpRedLkna);
            this.tbcMainLkna.Controls.Add(this.tbpGreenLkna);
            this.tbcMainLkna.Controls.Add(this.tbpBlueLkna);
            this.tbcMainLkna.Controls.Add(this.tbpYellowLkna);
            this.tbcMainLkna.Location = new System.Drawing.Point(12, 31);
            this.tbcMainLkna.Name = "tbcMainLkna";
            this.tbcMainLkna.SelectedIndex = 0;
            this.tbcMainLkna.Size = new System.Drawing.Size(608, 326);
            this.tbcMainLkna.TabIndex = 0;
            // 
            // tbpRedLkna
            // 
            this.tbpRedLkna.Location = new System.Drawing.Point(4, 25);
            this.tbpRedLkna.Name = "tbpRedLkna";
            this.tbpRedLkna.Padding = new System.Windows.Forms.Padding(3);
            this.tbpRedLkna.Size = new System.Drawing.Size(600, 297);
            this.tbpRedLkna.TabIndex = 0;
            this.tbpRedLkna.Text = "red";
            this.tbpRedLkna.UseVisualStyleBackColor = true;
            // 
            // tbpGreenLkna
            // 
            this.tbpGreenLkna.Location = new System.Drawing.Point(4, 25);
            this.tbpGreenLkna.Name = "tbpGreenLkna";
            this.tbpGreenLkna.Padding = new System.Windows.Forms.Padding(3);
            this.tbpGreenLkna.Size = new System.Drawing.Size(600, 297);
            this.tbpGreenLkna.TabIndex = 1;
            this.tbpGreenLkna.Text = "green";
            this.tbpGreenLkna.UseVisualStyleBackColor = true;
            // 
            // tbpBlueLkna
            // 
            this.tbpBlueLkna.Location = new System.Drawing.Point(4, 25);
            this.tbpBlueLkna.Name = "tbpBlueLkna";
            this.tbpBlueLkna.Size = new System.Drawing.Size(600, 297);
            this.tbpBlueLkna.TabIndex = 2;
            this.tbpBlueLkna.Text = "blue";
            this.tbpBlueLkna.UseVisualStyleBackColor = true;
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.msiTamLkna,
            this.msiViewLkna});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(927, 28);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // msiTamLkna
            // 
            this.msiTamLkna.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.msiTamAboutLkna,
            this.msiTamQuitLkna});
            this.msiTamLkna.Name = "msiTamLkna";
            this.msiTamLkna.Size = new System.Drawing.Size(49, 24);
            this.msiTamLkna.Text = "tam";
            // 
            // msiTamAboutLkna
            // 
            this.msiTamAboutLkna.Name = "msiTamAboutLkna";
            this.msiTamAboutLkna.Size = new System.Drawing.Size(224, 26);
            this.msiTamAboutLkna.Text = "about..";
            this.msiTamAboutLkna.Click += new System.EventHandler(this.msiTamAboutLkna_Click);
            // 
            // msiTamQuitLkna
            // 
            this.msiTamQuitLkna.Name = "msiTamQuitLkna";
            this.msiTamQuitLkna.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Q)));
            this.msiTamQuitLkna.Size = new System.Drawing.Size(224, 26);
            this.msiTamQuitLkna.Text = "Quit";
            this.msiTamQuitLkna.Click += new System.EventHandler(this.msiTamQuitLkna_Click);
            // 
            // msiViewLkna
            // 
            this.msiViewLkna.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.msiViewRedLkna,
            this.msiViewGreenLkna,
            this.msiViewBlueLkna,
            this.yellowToolStripMenuItem});
            this.msiViewLkna.Name = "msiViewLkna";
            this.msiViewLkna.Size = new System.Drawing.Size(53, 24);
            this.msiViewLkna.Text = "view";
            // 
            // msiViewRedLkna
            // 
            this.msiViewRedLkna.Name = "msiViewRedLkna";
            this.msiViewRedLkna.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
            | System.Windows.Forms.Keys.R)));
            this.msiViewRedLkna.Size = new System.Drawing.Size(225, 26);
            this.msiViewRedLkna.Text = "red";
            this.msiViewRedLkna.Click += new System.EventHandler(this.msiViewRedLkna_Click);
            // 
            // msiViewGreenLkna
            // 
            this.msiViewGreenLkna.Name = "msiViewGreenLkna";
            this.msiViewGreenLkna.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
            | System.Windows.Forms.Keys.G)));
            this.msiViewGreenLkna.Size = new System.Drawing.Size(225, 26);
            this.msiViewGreenLkna.Text = "green";
            this.msiViewGreenLkna.Click += new System.EventHandler(this.msiViewGreenLkna_Click);
            // 
            // msiViewBlueLkna
            // 
            this.msiViewBlueLkna.Name = "msiViewBlueLkna";
            this.msiViewBlueLkna.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
            | System.Windows.Forms.Keys.B)));
            this.msiViewBlueLkna.Size = new System.Drawing.Size(225, 26);
            this.msiViewBlueLkna.Text = "blue";
            this.msiViewBlueLkna.Click += new System.EventHandler(this.msiViewBlueLkna_Click);
            // 
            // yellowToolStripMenuItem
            // 
            this.yellowToolStripMenuItem.Name = "yellowToolStripMenuItem";
            this.yellowToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
            | System.Windows.Forms.Keys.Y)));
            this.yellowToolStripMenuItem.Size = new System.Drawing.Size(225, 26);
            this.yellowToolStripMenuItem.Text = "yellow";
            this.yellowToolStripMenuItem.Click += new System.EventHandler(this.yellowToolStripMenuItem_Click);
            // 
            // tbpYellowLkna
            // 
            this.tbpYellowLkna.Location = new System.Drawing.Point(4, 25);
            this.tbpYellowLkna.Name = "tbpYellowLkna";
            this.tbpYellowLkna.Size = new System.Drawing.Size(600, 297);
            this.tbpYellowLkna.TabIndex = 3;
            this.tbpYellowLkna.Text = "yellow";
            this.tbpYellowLkna.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(927, 608);
            this.Controls.Add(this.tbcMainLkna);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tbcMainLkna.ResumeLayout(false);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tbcMainLkna;
        private System.Windows.Forms.TabPage tbpRedLkna;
        private System.Windows.Forms.TabPage tbpGreenLkna;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem msiTamLkna;
        private System.Windows.Forms.ToolStripMenuItem msiViewLkna;
        private System.Windows.Forms.TabPage tbpBlueLkna;
        private System.Windows.Forms.ToolStripMenuItem msiTamAboutLkna;
        private System.Windows.Forms.ToolStripMenuItem msiTamQuitLkna;
        private System.Windows.Forms.ToolStripMenuItem msiViewRedLkna;
        private System.Windows.Forms.ToolStripMenuItem msiViewGreenLkna;
        private System.Windows.Forms.ToolStripMenuItem msiViewBlueLkna;
        private System.Windows.Forms.ToolStripMenuItem yellowToolStripMenuItem;
        private System.Windows.Forms.TabPage tbpYellowLkna;
    }
}

