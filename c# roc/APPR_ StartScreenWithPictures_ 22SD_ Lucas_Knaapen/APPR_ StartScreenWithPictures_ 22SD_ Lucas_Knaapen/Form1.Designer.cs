namespace APPR__StartScreenWithPictures__22SD__Lucas_Knaapen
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.btnMovingPicturesLkna = new System.Windows.Forms.Button();
            this.btnAboutLkna = new System.Windows.Forms.Button();
            this.pbxEschersReptilesLkna = new System.Windows.Forms.PictureBox();
            this.pbxMovingPicturesLkna = new System.Windows.Forms.PictureBox();
            this.btnBackPictureLkna = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pbxEschersReptilesLkna)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxMovingPicturesLkna)).BeginInit();
            this.SuspendLayout();
            // 
            // btnMovingPicturesLkna
            // 
            this.btnMovingPicturesLkna.Location = new System.Drawing.Point(115, 282);
            this.btnMovingPicturesLkna.Name = "btnMovingPicturesLkna";
            this.btnMovingPicturesLkna.Size = new System.Drawing.Size(75, 23);
            this.btnMovingPicturesLkna.TabIndex = 0;
            this.btnMovingPicturesLkna.Text = "move";
            this.btnMovingPicturesLkna.UseVisualStyleBackColor = true;
            this.btnMovingPicturesLkna.Click += new System.EventHandler(this.btnMovingPicturesLkna_Click);
            // 
            // btnAboutLkna
            // 
            this.btnAboutLkna.Location = new System.Drawing.Point(308, 282);
            this.btnAboutLkna.Name = "btnAboutLkna";
            this.btnAboutLkna.Size = new System.Drawing.Size(75, 23);
            this.btnAboutLkna.TabIndex = 1;
            this.btnAboutLkna.Text = "about";
            this.btnAboutLkna.UseVisualStyleBackColor = true;
            this.btnAboutLkna.Click += new System.EventHandler(this.btnAboutLkna_click);
            // 
            // pbxEschersReptilesLkna
            // 
            this.pbxEschersReptilesLkna.Image = ((System.Drawing.Image)(resources.GetObject("pbxEschersReptilesLkna.Image")));
            this.pbxEschersReptilesLkna.Location = new System.Drawing.Point(308, 126);
            this.pbxEschersReptilesLkna.Name = "pbxEschersReptilesLkna";
            this.pbxEschersReptilesLkna.Size = new System.Drawing.Size(128, 115);
            this.pbxEschersReptilesLkna.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbxEschersReptilesLkna.TabIndex = 2;
            this.pbxEschersReptilesLkna.TabStop = false;
            // 
            // pbxMovingPicturesLkna
            // 
            this.pbxMovingPicturesLkna.Image = ((System.Drawing.Image)(resources.GetObject("pbxMovingPicturesLkna.Image")));
            this.pbxMovingPicturesLkna.Location = new System.Drawing.Point(115, 126);
            this.pbxMovingPicturesLkna.Name = "pbxMovingPicturesLkna";
            this.pbxMovingPicturesLkna.Size = new System.Drawing.Size(136, 115);
            this.pbxMovingPicturesLkna.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbxMovingPicturesLkna.TabIndex = 3;
            this.pbxMovingPicturesLkna.TabStop = false;
            // 
            // btnBackPictureLkna
            // 
            this.btnBackPictureLkna.Location = new System.Drawing.Point(115, 282);
            this.btnBackPictureLkna.Name = "btnBackPictureLkna";
            this.btnBackPictureLkna.Size = new System.Drawing.Size(75, 23);
            this.btnBackPictureLkna.TabIndex = 4;
            this.btnBackPictureLkna.Text = "back";
            this.btnBackPictureLkna.UseVisualStyleBackColor = true;
            this.btnBackPictureLkna.Click += new System.EventHandler(this.btnBackPictureLkna_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnBackPictureLkna);
            this.Controls.Add(this.pbxMovingPicturesLkna);
            this.Controls.Add(this.pbxEschersReptilesLkna);
            this.Controls.Add(this.btnAboutLkna);
            this.Controls.Add(this.btnMovingPicturesLkna);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_load);
            ((System.ComponentModel.ISupportInitialize)(this.pbxEschersReptilesLkna)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxMovingPicturesLkna)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnMovingPicturesLkna;
        private System.Windows.Forms.Button btnAboutLkna;
        private System.Windows.Forms.PictureBox pbxEschersReptilesLkna;
        private System.Windows.Forms.PictureBox pbxMovingPicturesLkna;
        private System.Windows.Forms.Button btnBackPictureLkna;
    }
}

