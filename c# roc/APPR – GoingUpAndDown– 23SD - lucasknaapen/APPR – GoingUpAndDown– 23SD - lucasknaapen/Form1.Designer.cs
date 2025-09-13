namespace APPR___GoingUpAndDown__23SD___lucasknaapen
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
            this.txbStartValuelkna = new System.Windows.Forms.TextBox();
            this.btnEnterStartValuelkna = new System.Windows.Forms.Button();
            this.btnDecrementlkna = new System.Windows.Forms.Button();
            this.btnIncrementlkna = new System.Windows.Forms.Button();
            this.lblActualValuelkna = new System.Windows.Forms.Label();
            this.btndec10Lkna = new System.Windows.Forms.Button();
            this.btninc10Lkna = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txbStartValuelkna
            // 
            this.txbStartValuelkna.Location = new System.Drawing.Point(117, 75);
            this.txbStartValuelkna.Name = "txbStartValuelkna";
            this.txbStartValuelkna.Size = new System.Drawing.Size(100, 22);
            this.txbStartValuelkna.TabIndex = 0;
            // 
            // btnEnterStartValuelkna
            // 
            this.btnEnterStartValuelkna.Location = new System.Drawing.Point(233, 75);
            this.btnEnterStartValuelkna.Name = "btnEnterStartValuelkna";
            this.btnEnterStartValuelkna.Size = new System.Drawing.Size(107, 23);
            this.btnEnterStartValuelkna.TabIndex = 1;
            this.btnEnterStartValuelkna.Text = "use start value";
            this.btnEnterStartValuelkna.UseVisualStyleBackColor = true;
            this.btnEnterStartValuelkna.Click += new System.EventHandler(this.btnEnterStartValuelkna_Click);
            // 
            // btnDecrementlkna
            // 
            this.btnDecrementlkna.Location = new System.Drawing.Point(198, 104);
            this.btnDecrementlkna.Name = "btnDecrementlkna";
            this.btnDecrementlkna.Size = new System.Drawing.Size(75, 23);
            this.btnDecrementlkna.TabIndex = 2;
            this.btnDecrementlkna.Text = "dec";
            this.btnDecrementlkna.UseVisualStyleBackColor = true;
            this.btnDecrementlkna.Click += new System.EventHandler(this.btnDecrementlkna_Click);
            // 
            // btnIncrementlkna
            // 
            this.btnIncrementlkna.Location = new System.Drawing.Point(279, 104);
            this.btnIncrementlkna.Name = "btnIncrementlkna";
            this.btnIncrementlkna.Size = new System.Drawing.Size(75, 23);
            this.btnIncrementlkna.TabIndex = 3;
            this.btnIncrementlkna.Text = "inc";
            this.btnIncrementlkna.UseVisualStyleBackColor = true;
            this.btnIncrementlkna.Click += new System.EventHandler(this.btnIncrementlkna_Click);
            // 
            // lblActualValuelkna
            // 
            this.lblActualValuelkna.AutoSize = true;
            this.lblActualValuelkna.ImageAlign = System.Drawing.ContentAlignment.BottomRight;
            this.lblActualValuelkna.Location = new System.Drawing.Point(117, 104);
            this.lblActualValuelkna.Name = "lblActualValuelkna";
            this.lblActualValuelkna.Size = new System.Drawing.Size(44, 16);
            this.lblActualValuelkna.TabIndex = 4;
            this.lblActualValuelkna.Text = "label1";
            // 
            // btndec10Lkna
            // 
            this.btndec10Lkna.Location = new System.Drawing.Point(198, 134);
            this.btndec10Lkna.Name = "btndec10Lkna";
            this.btndec10Lkna.Size = new System.Drawing.Size(75, 23);
            this.btndec10Lkna.TabIndex = 5;
            this.btndec10Lkna.Text = "dec10";
            this.btndec10Lkna.UseVisualStyleBackColor = true;
            this.btndec10Lkna.Click += new System.EventHandler(this.btndec10Lkna_Click);
            // 
            // btninc10Lkna
            // 
            this.btninc10Lkna.Location = new System.Drawing.Point(279, 134);
            this.btninc10Lkna.Name = "btninc10Lkna";
            this.btninc10Lkna.Size = new System.Drawing.Size(75, 23);
            this.btninc10Lkna.TabIndex = 6;
            this.btninc10Lkna.Text = "inc10";
            this.btninc10Lkna.UseVisualStyleBackColor = true;
            this.btninc10Lkna.Click += new System.EventHandler(this.btninc10Lkna_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btninc10Lkna);
            this.Controls.Add(this.btndec10Lkna);
            this.Controls.Add(this.lblActualValuelkna);
            this.Controls.Add(this.btnIncrementlkna);
            this.Controls.Add(this.btnDecrementlkna);
            this.Controls.Add(this.btnEnterStartValuelkna);
            this.Controls.Add(this.txbStartValuelkna);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txbStartValuelkna;
        private System.Windows.Forms.Button btnEnterStartValuelkna;
        private System.Windows.Forms.Button btnDecrementlkna;
        private System.Windows.Forms.Button btnIncrementlkna;
        private System.Windows.Forms.Label lblActualValuelkna;
        private System.Windows.Forms.Button btndec10Lkna;
        private System.Windows.Forms.Button btninc10Lkna;
    }
}

