namespace APPR_Sound_lucas_23SD_WstSample.zip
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
            this.btnmoofLkna = new System.Windows.Forms.Button();
            this.btntempleLkna = new System.Windows.Forms.Button();
            this.btnclearLkna = new System.Windows.Forms.Button();
            this.cbxsoundLnka = new System.Windows.Forms.CheckBox();
            this.cbxwraptextLkna = new System.Windows.Forms.CheckBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rbtloggingLkna = new System.Windows.Forms.RichTextBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnmoofLkna
            // 
            this.btnmoofLkna.Location = new System.Drawing.Point(25, 34);
            this.btnmoofLkna.Name = "btnmoofLkna";
            this.btnmoofLkna.Size = new System.Drawing.Size(75, 23);
            this.btnmoofLkna.TabIndex = 0;
            this.btnmoofLkna.Text = "moof";
            this.btnmoofLkna.UseVisualStyleBackColor = true;
            this.btnmoofLkna.Click += new System.EventHandler(this.btnmoofLkna_Click);
            // 
            // btntempleLkna
            // 
            this.btntempleLkna.Location = new System.Drawing.Point(121, 34);
            this.btntempleLkna.Name = "btntempleLkna";
            this.btntempleLkna.Size = new System.Drawing.Size(75, 23);
            this.btntempleLkna.TabIndex = 1;
            this.btntempleLkna.Text = "temple";
            this.btntempleLkna.UseVisualStyleBackColor = true;
            this.btntempleLkna.Click += new System.EventHandler(this.btntempleLkna_Click);
            // 
            // btnclearLkna
            // 
            this.btnclearLkna.Location = new System.Drawing.Point(25, 203);
            this.btnclearLkna.Name = "btnclearLkna";
            this.btnclearLkna.Size = new System.Drawing.Size(75, 23);
            this.btnclearLkna.TabIndex = 2;
            this.btnclearLkna.Text = "clear";
            this.btnclearLkna.UseVisualStyleBackColor = true;
            this.btnclearLkna.Click += new System.EventHandler(this.btnclearLkna_Click);
            // 
            // cbxsoundLnka
            // 
            this.cbxsoundLnka.AutoSize = true;
            this.cbxsoundLnka.Location = new System.Drawing.Point(202, 37);
            this.cbxsoundLnka.Name = "cbxsoundLnka";
            this.cbxsoundLnka.Size = new System.Drawing.Size(58, 20);
            this.cbxsoundLnka.TabIndex = 3;
            this.cbxsoundLnka.Text = "mute";
            this.cbxsoundLnka.UseVisualStyleBackColor = true;
            // 
            // cbxwraptextLkna
            // 
            this.cbxwraptextLkna.AutoSize = true;
            this.cbxwraptextLkna.Location = new System.Drawing.Point(130, 206);
            this.cbxwraptextLkna.Name = "cbxwraptextLkna";
            this.cbxwraptextLkna.Size = new System.Drawing.Size(81, 20);
            this.cbxwraptextLkna.TabIndex = 4;
            this.cbxwraptextLkna.Text = "wrap text";
            this.cbxwraptextLkna.UseVisualStyleBackColor = true;
            this.cbxwraptextLkna.CheckedChanged += new System.EventHandler(this.cbxwraptextLkna_CheckedChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnmoofLkna);
            this.groupBox1.Controls.Add(this.btntempleLkna);
            this.groupBox1.Controls.Add(this.cbxsoundLnka);
            this.groupBox1.Location = new System.Drawing.Point(21, 24);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(604, 81);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "audio";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rbtloggingLkna);
            this.groupBox2.Controls.Add(this.btnclearLkna);
            this.groupBox2.Controls.Add(this.cbxwraptextLkna);
            this.groupBox2.Location = new System.Drawing.Point(21, 134);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(667, 288);
            this.groupBox2.TabIndex = 6;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "logging";
            // 
            // rbtloggingLkna
            // 
            this.rbtloggingLkna.Location = new System.Drawing.Point(25, 48);
            this.rbtloggingLkna.Name = "rbtloggingLkna";
            this.rbtloggingLkna.Size = new System.Drawing.Size(455, 149);
            this.rbtloggingLkna.TabIndex = 5;
            this.rbtloggingLkna.Text = "";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnmoofLkna;
        private System.Windows.Forms.Button btntempleLkna;
        private System.Windows.Forms.Button btnclearLkna;
        private System.Windows.Forms.CheckBox cbxsoundLnka;
        private System.Windows.Forms.CheckBox cbxwraptextLkna;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RichTextBox rbtloggingLkna;
    }
}

