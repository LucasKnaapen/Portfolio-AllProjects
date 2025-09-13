namespace APPR___MovingPictures____22SD___lucas_knaapen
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.pnlFinishLineLkna = new System.Windows.Forms.Panel();
            this.btnResetLkna = new System.Windows.Forms.Button();
            this.btnStartLkna = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lblRaceTimeLkna = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblRacerPositionLkna = new System.Windows.Forms.Label();
            this.lblFinishLkna = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txbTimerIntervalLkna = new System.Windows.Forms.TextBox();
            this.tmrMain = new System.Windows.Forms.Timer(this.components);
            this.pbxMovingPictureLkna = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbxMovingPictureLkna)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlFinishLineLkna
            // 
            this.pnlFinishLineLkna.Location = new System.Drawing.Point(666, 0);
            this.pnlFinishLineLkna.Name = "pnlFinishLineLkna";
            this.pnlFinishLineLkna.Size = new System.Drawing.Size(24, 165);
            this.pnlFinishLineLkna.TabIndex = 0;
            // 
            // btnResetLkna
            // 
            this.btnResetLkna.Location = new System.Drawing.Point(93, 231);
            this.btnResetLkna.Name = "btnResetLkna";
            this.btnResetLkna.Size = new System.Drawing.Size(75, 23);
            this.btnResetLkna.TabIndex = 0;
            this.btnResetLkna.Text = "reset";
            this.btnResetLkna.UseVisualStyleBackColor = true;
            this.btnResetLkna.Click += new System.EventHandler(this.btnResetLkna_Click);
            // 
            // btnStartLkna
            // 
            this.btnStartLkna.Location = new System.Drawing.Point(12, 231);
            this.btnStartLkna.Name = "btnStartLkna";
            this.btnStartLkna.Size = new System.Drawing.Size(75, 23);
            this.btnStartLkna.TabIndex = 1;
            this.btnStartLkna.Text = "start";
            this.btnStartLkna.UseVisualStyleBackColor = true;
            this.btnStartLkna.Click += new System.EventHandler(this.btnStartLkna_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(174, 238);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(27, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "text";
            // 
            // lblRaceTimeLkna
            // 
            this.lblRaceTimeLkna.AutoSize = true;
            this.lblRaceTimeLkna.Location = new System.Drawing.Point(216, 238);
            this.lblRaceTimeLkna.Name = "lblRaceTimeLkna";
            this.lblRaceTimeLkna.Size = new System.Drawing.Size(19, 16);
            this.lblRaceTimeLkna.TabIndex = 3;
            this.lblRaceTimeLkna.Text = "---";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(272, 238);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(54, 16);
            this.label3.TabIndex = 4;
            this.label3.Text = "position";
            // 
            // lblRacerPositionLkna
            // 
            this.lblRacerPositionLkna.AutoSize = true;
            this.lblRacerPositionLkna.Location = new System.Drawing.Point(332, 238);
            this.lblRacerPositionLkna.Name = "lblRacerPositionLkna";
            this.lblRacerPositionLkna.Size = new System.Drawing.Size(19, 16);
            this.lblRacerPositionLkna.TabIndex = 5;
            this.lblRacerPositionLkna.Text = "---";
            // 
            // lblFinishLkna
            // 
            this.lblFinishLkna.AutoSize = true;
            this.lblFinishLkna.Location = new System.Drawing.Point(445, 238);
            this.lblFinishLkna.Name = "lblFinishLkna";
            this.lblFinishLkna.Size = new System.Drawing.Size(19, 16);
            this.lblFinishLkna.TabIndex = 6;
            this.lblFinishLkna.Text = "---";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(381, 238);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(58, 16);
            this.label6.TabIndex = 7;
            this.label6.Text = "Finished";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(499, 238);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(85, 16);
            this.label7.TabIndex = 8;
            this.label7.Text = "timer settings";
            // 
            // txbTimerIntervalLkna
            // 
            this.txbTimerIntervalLkna.Location = new System.Drawing.Point(590, 235);
            this.txbTimerIntervalLkna.Name = "txbTimerIntervalLkna";
            this.txbTimerIntervalLkna.Size = new System.Drawing.Size(100, 22);
            this.txbTimerIntervalLkna.TabIndex = 9;
            // 
            // tmrMain
            // 
            this.tmrMain.Tick += new System.EventHandler(this.tmrMain_Tick);
            // 
            // pbxMovingPictureLkna
            // 
            this.pbxMovingPictureLkna.Image = ((System.Drawing.Image)(resources.GetObject("pbxMovingPictureLkna.Image")));
            this.pbxMovingPictureLkna.Location = new System.Drawing.Point(12, 12);
            this.pbxMovingPictureLkna.Name = "pbxMovingPictureLkna";
            this.pbxMovingPictureLkna.Size = new System.Drawing.Size(129, 119);
            this.pbxMovingPictureLkna.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbxMovingPictureLkna.TabIndex = 0;
            this.pbxMovingPictureLkna.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pbxMovingPictureLkna);
            this.Controls.Add(this.txbTimerIntervalLkna);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.lblFinishLkna);
            this.Controls.Add(this.lblRacerPositionLkna);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblRaceTimeLkna);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnResetLkna);
            this.Controls.Add(this.btnStartLkna);
            this.Controls.Add(this.pnlFinishLineLkna);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pbxMovingPictureLkna)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlFinishLineLkna;
        private System.Windows.Forms.Button btnResetLkna;
        private System.Windows.Forms.Button btnStartLkna;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblRaceTimeLkna;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblRacerPositionLkna;
        private System.Windows.Forms.Label lblFinishLkna;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txbTimerIntervalLkna;
        private System.Windows.Forms.Timer tmrMain;
        private System.Windows.Forms.PictureBox pbxMovingPictureLkna;
    }
}

