namespace APPR_ClassAndObject_22SD__lucasknaapen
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnClearLogLkna = new System.Windows.Forms.Button();
            this.rbtLogLkna = new System.Windows.Forms.RichTextBox();
            this.txbSialerNameSetLkna = new System.Windows.Forms.TextBox();
            this.btnGetSailerLkna = new System.Windows.Forms.Button();
            this.btnGetAllLkna = new System.Windows.Forms.Button();
            this.btnSetSailersLkna = new System.Windows.Forms.Button();
            this.cbxIgnoreLkna = new System.Windows.Forms.CheckBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.txbSialerNameSetLkna);
            this.groupBox1.Controls.Add(this.btnGetSailerLkna);
            this.groupBox1.Controls.Add(this.btnGetAllLkna);
            this.groupBox1.Controls.Add(this.btnSetSailersLkna);
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox1.Size = new System.Drawing.Size(567, 401);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "crew";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.cbxIgnoreLkna);
            this.groupBox2.Controls.Add(this.btnClearLogLkna);
            this.groupBox2.Controls.Add(this.rbtLogLkna);
            this.groupBox2.Location = new System.Drawing.Point(7, 75);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox2.Size = new System.Drawing.Size(566, 339);
            this.groupBox2.TabIndex = 4;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "ship";
            // 
            // btnClearLogLkna
            // 
            this.btnClearLogLkna.Location = new System.Drawing.Point(377, 285);
            this.btnClearLogLkna.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnClearLogLkna.Name = "btnClearLogLkna";
            this.btnClearLogLkna.Size = new System.Drawing.Size(84, 29);
            this.btnClearLogLkna.TabIndex = 1;
            this.btnClearLogLkna.Text = "clear";
            this.btnClearLogLkna.UseVisualStyleBackColor = true;
            this.btnClearLogLkna.Click += new System.EventHandler(this.btnClearLogLkna_Click);
            // 
            // rbtLogLkna
            // 
            this.rbtLogLkna.Location = new System.Drawing.Point(9, 27);
            this.rbtLogLkna.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.rbtLogLkna.Name = "rbtLogLkna";
            this.rbtLogLkna.Size = new System.Drawing.Size(362, 274);
            this.rbtLogLkna.TabIndex = 0;
            this.rbtLogLkna.Text = "";
            // 
            // txbSialerNameSetLkna
            // 
            this.txbSialerNameSetLkna.Location = new System.Drawing.Point(14, 28);
            this.txbSialerNameSetLkna.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txbSialerNameSetLkna.Name = "txbSialerNameSetLkna";
            this.txbSialerNameSetLkna.Size = new System.Drawing.Size(112, 26);
            this.txbSialerNameSetLkna.TabIndex = 3;
            // 
            // btnGetSailerLkna
            // 
            this.btnGetSailerLkna.Location = new System.Drawing.Point(183, 26);
            this.btnGetSailerLkna.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnGetSailerLkna.Name = "btnGetSailerLkna";
            this.btnGetSailerLkna.Size = new System.Drawing.Size(84, 29);
            this.btnGetSailerLkna.TabIndex = 2;
            this.btnGetSailerLkna.Text = "get";
            this.btnGetSailerLkna.UseVisualStyleBackColor = true;
            this.btnGetSailerLkna.Click += new System.EventHandler(this.btnGetSailerLkna_Click);
            // 
            // btnGetAllLkna
            // 
            this.btnGetAllLkna.Location = new System.Drawing.Point(276, 26);
            this.btnGetAllLkna.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnGetAllLkna.Name = "btnGetAllLkna";
            this.btnGetAllLkna.Size = new System.Drawing.Size(84, 29);
            this.btnGetAllLkna.TabIndex = 1;
            this.btnGetAllLkna.Text = "get all";
            this.btnGetAllLkna.UseVisualStyleBackColor = true;
            this.btnGetAllLkna.Click += new System.EventHandler(this.btnGetAllLkna_Click);
            // 
            // btnSetSailersLkna
            // 
            this.btnSetSailersLkna.Location = new System.Drawing.Point(362, 28);
            this.btnSetSailersLkna.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnSetSailersLkna.Name = "btnSetSailersLkna";
            this.btnSetSailersLkna.Size = new System.Drawing.Size(84, 29);
            this.btnSetSailersLkna.TabIndex = 0;
            this.btnSetSailersLkna.Text = "set";
            this.btnSetSailersLkna.UseVisualStyleBackColor = true;
            this.btnSetSailersLkna.Click += new System.EventHandler(this.btnSetSailersLkna_Click);
            // 
            // cbxIgnoreLkna
            // 
            this.cbxIgnoreLkna.AutoSize = true;
            this.cbxIgnoreLkna.Location = new System.Drawing.Point(377, 76);
            this.cbxIgnoreLkna.Name = "cbxIgnoreLkna";
            this.cbxIgnoreLkna.Size = new System.Drawing.Size(113, 24);
            this.cbxIgnoreLkna.TabIndex = 3;
            this.cbxIgnoreLkna.Text = "checkBox1";
            this.cbxIgnoreLkna.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 562);
            this.Controls.Add(this.groupBox1);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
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

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txbSialerNameSetLkna;
        private System.Windows.Forms.Button btnGetSailerLkna;
        private System.Windows.Forms.Button btnGetAllLkna;
        private System.Windows.Forms.Button btnSetSailersLkna;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnClearLogLkna;
        private System.Windows.Forms.RichTextBox rbtLogLkna;
        private System.Windows.Forms.CheckBox cbxIgnoreLkna;
    }
}

