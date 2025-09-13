namespace APPR___random___22SD_lucasknappen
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
            this.lblRandomValue = new System.Windows.Forms.Label();
            this.btnRandomize = new System.Windows.Forms.Button();
            this.txbMaxValue = new System.Windows.Forms.TextBox();
            this.lblmax = new System.Windows.Forms.Label();
            this.lblmin = new System.Windows.Forms.Label();
            this.txbMinValue = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lblRandomValue
            // 
            this.lblRandomValue.AutoSize = true;
            this.lblRandomValue.Location = new System.Drawing.Point(307, 336);
            this.lblRandomValue.Name = "lblRandomValue";
            this.lblRandomValue.Size = new System.Drawing.Size(24, 20);
            this.lblRandomValue.TabIndex = 0;
            this.lblRandomValue.Text = "---";
            // 
            // btnRandomize
            // 
            this.btnRandomize.Location = new System.Drawing.Point(311, 272);
            this.btnRandomize.Name = "btnRandomize";
            this.btnRandomize.Size = new System.Drawing.Size(77, 32);
            this.btnRandomize.TabIndex = 1;
            this.btnRandomize.Text = "random\r\n";
            this.btnRandomize.UseVisualStyleBackColor = true;
            this.btnRandomize.Click += new System.EventHandler(this.btnRandomize_Click);
            // 
            // txbMaxValue
            // 
            this.txbMaxValue.Location = new System.Drawing.Point(137, 116);
            this.txbMaxValue.Name = "txbMaxValue";
            this.txbMaxValue.Size = new System.Drawing.Size(82, 26);
            this.txbMaxValue.TabIndex = 2;
            // 
            // lblmax
            // 
            this.lblmax.AutoSize = true;
            this.lblmax.Location = new System.Drawing.Point(52, 122);
            this.lblmax.Name = "lblmax";
            this.lblmax.Size = new System.Drawing.Size(79, 20);
            this.lblmax.TabIndex = 3;
            this.lblmax.Text = "max value";
            // 
            // lblmin
            // 
            this.lblmin.AutoSize = true;
            this.lblmin.Location = new System.Drawing.Point(52, 156);
            this.lblmin.Name = "lblmin";
            this.lblmin.Size = new System.Drawing.Size(75, 20);
            this.lblmin.TabIndex = 4;
            this.lblmin.Text = "min value";
            // 
            // txbMinValue
            // 
            this.txbMinValue.Location = new System.Drawing.Point(137, 153);
            this.txbMinValue.Name = "txbMinValue";
            this.txbMinValue.Size = new System.Drawing.Size(82, 26);
            this.txbMinValue.TabIndex = 5;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txbMinValue);
            this.Controls.Add(this.lblmin);
            this.Controls.Add(this.lblmax);
            this.Controls.Add(this.txbMaxValue);
            this.Controls.Add(this.btnRandomize);
            this.Controls.Add(this.lblRandomValue);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblRandomValue;
        private System.Windows.Forms.Button btnRandomize;
        private System.Windows.Forms.TextBox txbMaxValue;
        private System.Windows.Forms.Label lblmax;
        private System.Windows.Forms.Label lblmin;
        private System.Windows.Forms.TextBox txbMinValue;
    }
}

