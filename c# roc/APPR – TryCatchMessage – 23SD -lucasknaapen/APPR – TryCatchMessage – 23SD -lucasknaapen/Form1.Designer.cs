namespace APPR___TryCatchMessage___23SD__lucasknaapen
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
            this.lblinfolkna = new System.Windows.Forms.Label();
            this.txbAgelnYeardlkna = new System.Windows.Forms.TextBox();
            this.btnConvertAgeInYearsToDayslkna = new System.Windows.Forms.Button();
            this.lblAgeInDays = new System.Windows.Forms.Label();
            this.txbmonthslkna = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lblinfolkna
            // 
            this.lblinfolkna.AutoSize = true;
            this.lblinfolkna.Location = new System.Drawing.Point(39, 68);
            this.lblinfolkna.Name = "lblinfolkna";
            this.lblinfolkna.Size = new System.Drawing.Size(49, 16);
            this.lblinfolkna.TabIndex = 0;
            this.lblinfolkna.Text = "maand";
            // 
            // txbAgelnYeardlkna
            // 
            this.txbAgelnYeardlkna.Location = new System.Drawing.Point(106, 116);
            this.txbAgelnYeardlkna.Name = "txbAgelnYeardlkna";
            this.txbAgelnYeardlkna.Size = new System.Drawing.Size(100, 22);
            this.txbAgelnYeardlkna.TabIndex = 1;
            // 
            // btnConvertAgeInYearsToDayslkna
            // 
            this.btnConvertAgeInYearsToDayslkna.Location = new System.Drawing.Point(106, 174);
            this.btnConvertAgeInYearsToDayslkna.Name = "btnConvertAgeInYearsToDayslkna";
            this.btnConvertAgeInYearsToDayslkna.Size = new System.Drawing.Size(75, 23);
            this.btnConvertAgeInYearsToDayslkna.TabIndex = 2;
            this.btnConvertAgeInYearsToDayslkna.Text = "button1";
            this.btnConvertAgeInYearsToDayslkna.UseVisualStyleBackColor = true;
            this.btnConvertAgeInYearsToDayslkna.Click += new System.EventHandler(this.btnConvertAgeInYearsToDayslkna_Click);
            // 
            // lblAgeInDays
            // 
            this.lblAgeInDays.AutoSize = true;
            this.lblAgeInDays.Location = new System.Drawing.Point(378, 217);
            this.lblAgeInDays.Name = "lblAgeInDays";
            this.lblAgeInDays.Size = new System.Drawing.Size(44, 16);
            this.lblAgeInDays.TabIndex = 3;
            this.lblAgeInDays.Text = "label2";
            // 
            // txbmonthslkna
            // 
            this.txbmonthslkna.Location = new System.Drawing.Point(106, 68);
            this.txbmonthslkna.Name = "txbmonthslkna";
            this.txbmonthslkna.Size = new System.Drawing.Size(100, 22);
            this.txbmonthslkna.TabIndex = 4;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txbmonthslkna);
            this.Controls.Add(this.lblAgeInDays);
            this.Controls.Add(this.btnConvertAgeInYearsToDayslkna);
            this.Controls.Add(this.txbAgelnYeardlkna);
            this.Controls.Add(this.lblinfolkna);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblinfolkna;
        private System.Windows.Forms.TextBox txbAgelnYeardlkna;
        private System.Windows.Forms.Button btnConvertAgeInYearsToDayslkna;
        private System.Windows.Forms.Label lblAgeInDays;
        private System.Windows.Forms.TextBox txbmonthslkna;
    }
}

