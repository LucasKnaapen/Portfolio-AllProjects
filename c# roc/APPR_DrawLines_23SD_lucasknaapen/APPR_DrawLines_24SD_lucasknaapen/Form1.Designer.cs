namespace APPR_DrawLines_24SD_lucasknaapen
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
            this.components = new System.ComponentModel.Container();
            this.btnDrawGraphLkna = new System.Windows.Forms.Button();
            this.btnRefreshLkna = new System.Windows.Forms.Button();
            this.pnlCanvasLkna = new System.Windows.Forms.Panel();
            this.lblStatusLkna = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblXPositionLkna = new System.Windows.Forms.Label();
            this.lblyPositionLkna = new System.Windows.Forms.Label();
            this.tmrGraphLkna = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // btnDrawGraphLkna
            // 
            this.btnDrawGraphLkna.Location = new System.Drawing.Point(14, 360);
            this.btnDrawGraphLkna.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnDrawGraphLkna.Name = "btnDrawGraphLkna";
            this.btnDrawGraphLkna.Size = new System.Drawing.Size(84, 29);
            this.btnDrawGraphLkna.TabIndex = 0;
            this.btnDrawGraphLkna.Text = "draw";
            this.btnDrawGraphLkna.UseVisualStyleBackColor = true;
            this.btnDrawGraphLkna.Click += new System.EventHandler(this.btnDrawGraphLkna_Click);
            // 
            // btnRefreshLkna
            // 
            this.btnRefreshLkna.Location = new System.Drawing.Point(105, 360);
            this.btnRefreshLkna.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnRefreshLkna.Name = "btnRefreshLkna";
            this.btnRefreshLkna.Size = new System.Drawing.Size(84, 29);
            this.btnRefreshLkna.TabIndex = 1;
            this.btnRefreshLkna.Text = "reresh";
            this.btnRefreshLkna.UseVisualStyleBackColor = true;
            this.btnRefreshLkna.Click += new System.EventHandler(this.btnRefreshLkna_Click);
            // 
            // pnlCanvasLkna
            // 
            this.pnlCanvasLkna.Location = new System.Drawing.Point(14, 14);
            this.pnlCanvasLkna.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlCanvasLkna.Name = "pnlCanvasLkna";
            this.pnlCanvasLkna.Size = new System.Drawing.Size(713, 338);
            this.pnlCanvasLkna.TabIndex = 2;
            this.pnlCanvasLkna.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pnlCanvasLkna_MouseMove);
            // 
            // lblStatusLkna
            // 
            this.lblStatusLkna.AutoSize = true;
            this.lblStatusLkna.Location = new System.Drawing.Point(196, 364);
            this.lblStatusLkna.Name = "lblStatusLkna";
            this.lblStatusLkna.Size = new System.Drawing.Size(53, 20);
            this.lblStatusLkna.TabIndex = 3;
            this.lblStatusLkna.Text = "status";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(278, 364);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 20);
            this.label1.TabIndex = 4;
            this.label1.Text = "running";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(393, 364);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(16, 20);
            this.label2.TabIndex = 5;
            this.label2.Text = "x";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(470, 364);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(16, 20);
            this.label3.TabIndex = 6;
            this.label3.Text = "y";
            // 
            // lblXPositionLkna
            // 
            this.lblXPositionLkna.AutoSize = true;
            this.lblXPositionLkna.Location = new System.Drawing.Point(414, 364);
            this.lblXPositionLkna.Name = "lblXPositionLkna";
            this.lblXPositionLkna.Size = new System.Drawing.Size(21, 20);
            this.lblXPositionLkna.TabIndex = 7;
            this.lblXPositionLkna.Text = "...";
            // 
            // lblyPositionLkna
            // 
            this.lblyPositionLkna.AutoSize = true;
            this.lblyPositionLkna.Location = new System.Drawing.Point(493, 369);
            this.lblyPositionLkna.Name = "lblyPositionLkna";
            this.lblyPositionLkna.Size = new System.Drawing.Size(21, 20);
            this.lblyPositionLkna.TabIndex = 8;
            this.lblyPositionLkna.Text = "...";
            // 
            // tmrGraphLkna
            // 
            this.tmrGraphLkna.Tick += new System.EventHandler(this.tmrGraphLkna_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(753, 424);
            this.Controls.Add(this.lblyPositionLkna);
            this.Controls.Add(this.lblXPositionLkna);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblStatusLkna);
            this.Controls.Add(this.pnlCanvasLkna);
            this.Controls.Add(this.btnRefreshLkna);
            this.Controls.Add(this.btnDrawGraphLkna);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnDrawGraphLkna;
        private System.Windows.Forms.Button btnRefreshLkna;
        private System.Windows.Forms.Panel pnlCanvasLkna;
        private System.Windows.Forms.Label lblStatusLkna;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblXPositionLkna;
        private System.Windows.Forms.Label lblyPositionLkna;
        private System.Windows.Forms.Timer tmrGraphLkna;
    }
}

