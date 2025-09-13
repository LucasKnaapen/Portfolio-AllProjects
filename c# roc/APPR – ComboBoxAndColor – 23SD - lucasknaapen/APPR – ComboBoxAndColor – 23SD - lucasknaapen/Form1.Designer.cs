namespace APPR___ComboBoxAndColor___23SD___lucasknaapen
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
            this.cbbSelectColorNumberlkna = new System.Windows.Forms.ComboBox();
            this.lblSelectedIndexlkna = new System.Windows.Forms.Label();
            this.lblTextlkna = new System.Windows.Forms.Label();
            this.lblColorlkna = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // cbbSelectColorNumberlkna
            // 
            this.cbbSelectColorNumberlkna.FormattingEnabled = true;
            this.cbbSelectColorNumberlkna.Items.AddRange(new object[] {
            "select..(0)",
            "Red(1)",
            "Blue(2)",
            "Green(3)",
            "cyan(4)",
            "yellow(5)",
            "magenta(6)"});
            this.cbbSelectColorNumberlkna.Location = new System.Drawing.Point(162, 62);
            this.cbbSelectColorNumberlkna.Name = "cbbSelectColorNumberlkna";
            this.cbbSelectColorNumberlkna.Size = new System.Drawing.Size(121, 24);
            this.cbbSelectColorNumberlkna.TabIndex = 0;
            this.cbbSelectColorNumberlkna.SelectedIndexChanged += new System.EventHandler(this.cbbSelectColorNumberlkna_SelectedIndexChanged);
            // 
            // lblSelectedIndexlkna
            // 
            this.lblSelectedIndexlkna.AutoSize = true;
            this.lblSelectedIndexlkna.Location = new System.Drawing.Point(159, 111);
            this.lblSelectedIndexlkna.Name = "lblSelectedIndexlkna";
            this.lblSelectedIndexlkna.Size = new System.Drawing.Size(44, 16);
            this.lblSelectedIndexlkna.TabIndex = 1;
            this.lblSelectedIndexlkna.Text = "label1";
            // 
            // lblTextlkna
            // 
            this.lblTextlkna.AutoSize = true;
            this.lblTextlkna.Location = new System.Drawing.Point(159, 148);
            this.lblTextlkna.Name = "lblTextlkna";
            this.lblTextlkna.Size = new System.Drawing.Size(44, 16);
            this.lblTextlkna.TabIndex = 2;
            this.lblTextlkna.Text = "label2";
            // 
            // lblColorlkna
            // 
            this.lblColorlkna.AutoSize = true;
            this.lblColorlkna.Location = new System.Drawing.Point(159, 174);
            this.lblColorlkna.Name = "lblColorlkna";
            this.lblColorlkna.Size = new System.Drawing.Size(44, 16);
            this.lblColorlkna.TabIndex = 3;
            this.lblColorlkna.Text = "label3";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblColorlkna);
            this.Controls.Add(this.lblTextlkna);
            this.Controls.Add(this.lblSelectedIndexlkna);
            this.Controls.Add(this.cbbSelectColorNumberlkna);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cbbSelectColorNumberlkna;
        private System.Windows.Forms.Label lblSelectedIndexlkna;
        private System.Windows.Forms.Label lblTextlkna;
        private System.Windows.Forms.Label lblColorlkna;
    }
}

