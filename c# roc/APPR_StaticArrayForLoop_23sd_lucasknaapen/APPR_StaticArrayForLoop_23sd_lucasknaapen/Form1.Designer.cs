namespace APPR_StaticArrayForLoop_23sd_lucasknaapen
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
            this.btnModifyNameLkna = new System.Windows.Forms.Button();
            this.btnShowAllLkna = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lblSelectedLineLkna = new System.Windows.Forms.Label();
            this.rbtNamesLkna = new System.Windows.Forms.RichTextBox();
            this.txbFindLkna = new System.Windows.Forms.TextBox();
            this.txbNamesLkna = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cbbIndexLkna = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // btnModifyNameLkna
            // 
            this.btnModifyNameLkna.Location = new System.Drawing.Point(41, 30);
            this.btnModifyNameLkna.Name = "btnModifyNameLkna";
            this.btnModifyNameLkna.Size = new System.Drawing.Size(75, 29);
            this.btnModifyNameLkna.TabIndex = 0;
            this.btnModifyNameLkna.Text = "modify";
            this.btnModifyNameLkna.UseVisualStyleBackColor = true;
            this.btnModifyNameLkna.Click += new System.EventHandler(this.btnModifyNameLkna_Click);
            // 
            // btnShowAllLkna
            // 
            this.btnShowAllLkna.Location = new System.Drawing.Point(41, 65);
            this.btnShowAllLkna.Name = "btnShowAllLkna";
            this.btnShowAllLkna.Size = new System.Drawing.Size(75, 29);
            this.btnShowAllLkna.TabIndex = 1;
            this.btnShowAllLkna.Text = "show all";
            this.btnShowAllLkna.UseVisualStyleBackColor = true;
            this.btnShowAllLkna.Click += new System.EventHandler(this.btnShowAllLkna_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(41, 132);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(97, 20);
            this.label1.TabIndex = 3;
            this.label1.Text = "selected line";
            // 
            // lblSelectedLineLkna
            // 
            this.lblSelectedLineLkna.AutoSize = true;
            this.lblSelectedLineLkna.Location = new System.Drawing.Point(153, 132);
            this.lblSelectedLineLkna.Name = "lblSelectedLineLkna";
            this.lblSelectedLineLkna.Size = new System.Drawing.Size(24, 20);
            this.lblSelectedLineLkna.TabIndex = 4;
            this.lblSelectedLineLkna.Text = "---";
            // 
            // rbtNamesLkna
            // 
            this.rbtNamesLkna.Location = new System.Drawing.Point(41, 175);
            this.rbtNamesLkna.Name = "rbtNamesLkna";
            this.rbtNamesLkna.Size = new System.Drawing.Size(296, 123);
            this.rbtNamesLkna.TabIndex = 5;
            this.rbtNamesLkna.Text = "";
            this.rbtNamesLkna.Click += new System.EventHandler(this.rbtNamesLkna_Click);
            this.rbtNamesLkna.DoubleClick += new System.EventHandler(this.rbtNamesLkna_DoubleClick);
            // 
            // txbFindLkna
            // 
            this.txbFindLkna.Location = new System.Drawing.Point(363, 30);
            this.txbFindLkna.Name = "txbFindLkna";
            this.txbFindLkna.Size = new System.Drawing.Size(100, 26);
            this.txbFindLkna.TabIndex = 6;
            this.txbFindLkna.TextChanged += new System.EventHandler(this.txbFindLkna_TextChanged);
            // 
            // txbNamesLkna
            // 
            this.txbNamesLkna.Location = new System.Drawing.Point(363, 68);
            this.txbNamesLkna.Name = "txbNamesLkna";
            this.txbNamesLkna.Size = new System.Drawing.Size(100, 26);
            this.txbNamesLkna.TabIndex = 7;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(286, 33);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 20);
            this.label2.TabIndex = 8;
            this.label2.Text = "find";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(286, 71);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 20);
            this.label3.TabIndex = 9;
            this.label3.Text = "Name";
            // 
            // cbbIndexLkna
            // 
            this.cbbIndexLkna.FormattingEnabled = true;
            this.cbbIndexLkna.Location = new System.Drawing.Point(589, 27);
            this.cbbIndexLkna.Name = "cbbIndexLkna";
            this.cbbIndexLkna.Size = new System.Drawing.Size(121, 28);
            this.cbbIndexLkna.TabIndex = 10;
            this.cbbIndexLkna.SelectedIndexChanged += new System.EventHandler(this.cbbIndexLkna_SelectedIndexChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1028, 546);
            this.Controls.Add(this.cbbIndexLkna);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txbNamesLkna);
            this.Controls.Add(this.txbFindLkna);
            this.Controls.Add(this.rbtNamesLkna);
            this.Controls.Add(this.lblSelectedLineLkna);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnShowAllLkna);
            this.Controls.Add(this.btnModifyNameLkna);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnModifyNameLkna;
        private System.Windows.Forms.Button btnShowAllLkna;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblSelectedLineLkna;
        private System.Windows.Forms.RichTextBox rbtNamesLkna;
        private System.Windows.Forms.TextBox txbFindLkna;
        private System.Windows.Forms.TextBox txbNamesLkna;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbbIndexLkna;
    }
}

