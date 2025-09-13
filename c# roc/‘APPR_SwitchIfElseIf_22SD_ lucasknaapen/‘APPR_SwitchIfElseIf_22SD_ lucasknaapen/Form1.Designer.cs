namespace _APPR_SwitchIfElseIf_22SD__lucasknaapen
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
            this.pnlColorLkna = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.txbValueLkna = new System.Windows.Forms.TextBox();
            this.rbtSwitchLkna = new System.Windows.Forms.RadioButton();
            this.rbtIfElseIfLkna = new System.Windows.Forms.RadioButton();
            this.SuspendLayout();
            // 
            // pnlColorLkna
            // 
            this.pnlColorLkna.Location = new System.Drawing.Point(12, 59);
            this.pnlColorLkna.Name = "pnlColorLkna";
            this.pnlColorLkna.Size = new System.Drawing.Size(373, 26);
            this.pnlColorLkna.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(22, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(73, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "enter value";
            // 
            // txbValueLkna
            // 
            this.txbValueLkna.Location = new System.Drawing.Point(101, 31);
            this.txbValueLkna.Name = "txbValueLkna";
            this.txbValueLkna.Size = new System.Drawing.Size(100, 22);
            this.txbValueLkna.TabIndex = 1;
            this.txbValueLkna.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txbValueLkna_KeyUp);
            // 
            // rbtSwitchLkna
            // 
            this.rbtSwitchLkna.AutoSize = true;
            this.rbtSwitchLkna.Location = new System.Drawing.Point(218, 33);
            this.rbtSwitchLkna.Name = "rbtSwitchLkna";
            this.rbtSwitchLkna.Size = new System.Drawing.Size(64, 20);
            this.rbtSwitchLkna.TabIndex = 2;
            this.rbtSwitchLkna.TabStop = true;
            this.rbtSwitchLkna.Text = "switch";
            this.rbtSwitchLkna.UseVisualStyleBackColor = true;
            // 
            // rbtIfElseIfLkna
            // 
            this.rbtIfElseIfLkna.AutoSize = true;
            this.rbtIfElseIfLkna.Location = new System.Drawing.Point(288, 33);
            this.rbtIfElseIfLkna.Name = "rbtIfElseIfLkna";
            this.rbtIfElseIfLkna.Size = new System.Drawing.Size(75, 20);
            this.rbtIfElseIfLkna.TabIndex = 3;
            this.rbtIfElseIfLkna.TabStop = true;
            this.rbtIfElseIfLkna.Text = "if..else if";
            this.rbtIfElseIfLkna.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txbValueLkna);
            this.Controls.Add(this.rbtSwitchLkna);
            this.Controls.Add(this.rbtIfElseIfLkna);
            this.Controls.Add(this.pnlColorLkna);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlColorLkna;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txbValueLkna;
        private System.Windows.Forms.RadioButton rbtSwitchLkna;
        private System.Windows.Forms.RadioButton rbtIfElseIfLkna;
    }
}

