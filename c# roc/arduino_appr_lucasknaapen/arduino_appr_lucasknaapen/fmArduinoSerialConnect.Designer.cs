namespace arduino_appr_lucasknaapen
{
    partial class fmArduinoSerialConnect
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
            this.serialPortArduinoConnection = new System.IO.Ports.SerialPort(this.components);
            this.tmrMain = new System.Windows.Forms.Timer(this.components);
            this.msiScaLocation = new System.Windows.Forms.ToolStripMenuItem();
            this.msiScaAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.msiScaQuit = new System.Windows.Forms.ToolStripMenuItem();
            this.msiScaReleaseNotes = new System.Windows.Forms.ToolStripMenuItem();
            this.locationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.msiFile = new System.Windows.Forms.ToolStripMenuItem();
            this.msiEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.msiView = new System.Windows.Forms.ToolStripMenuItem();
            this.msiViewCustom = new System.Windows.Forms.ToolStripMenuItem();
            this.msiViewSerialCommunication = new System.Windows.Forms.ToolStripMenuItem();
            this.msiViewTestGround = new System.Windows.Forms.ToolStripMenuItem();
            this.msiQuickGuide = new System.Windows.Forms.ToolStripMenuItem();
            this.msiHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.msiLogging = new System.Windows.Forms.ToolStripMenuItem();
            this.msiManualLkna = new System.Windows.Forms.ToolStripMenuItem();
            this.msiPlayerLkna = new System.Windows.Forms.ToolStripMenuItem();
            this.mstMain = new System.Windows.Forms.MenuStrip();
            this.tbpPlayer = new System.Windows.Forms.TabPage();
            this.btnPlayerNameLkna = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.txbPlayerNameLkna = new System.Windows.Forms.TextBox();
            this.tbpQuickGuide = new System.Windows.Forms.TabPage();
            this.label6 = new System.Windows.Forms.Label();
            this.tbpAstroidinatorByLucas = new System.Windows.Forms.TabPage();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.lblPlayerNameLkna = new System.Windows.Forms.Label();
            this.lblMissCounterLkna = new System.Windows.Forms.Label();
            this.pnlMissLkna = new System.Windows.Forms.Panel();
            this.pnlCroshairLkna = new System.Windows.Forms.Panel();
            this.lblHitsLkna = new System.Windows.Forms.Label();
            this.btnStartTimer = new System.Windows.Forms.Button();
            this.pnlFlakLkna = new System.Windows.Forms.Panel();
            this.pnlFlakBatteryLkna = new System.Windows.Forms.Panel();
            this.label = new System.Windows.Forms.Label();
            this.pbxGameFieldLkna = new System.Windows.Forms.PictureBox();
            this.tbpTestGround = new System.Windows.Forms.TabPage();
            this.rbnKeyFromKeyBoard = new System.Windows.Forms.RadioButton();
            this.rbnKeyFormArduino = new System.Windows.Forms.RadioButton();
            this.btnResetArduino = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.btnWriteDefault = new System.Windows.Forms.Button();
            this.txbWriteCustom = new System.Windows.Forms.TextBox();
            this.lblSent = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnRead = new System.Windows.Forms.Button();
            this.lblReturned = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnWrite = new System.Windows.Forms.Button();
            this.tbpSerCom = new System.Windows.Forms.TabPage();
            this.gbxConnectionDkal = new System.Windows.Forms.GroupBox();
            this.btnAboutDkal = new System.Windows.Forms.Button();
            this.btClearInOutBuffer = new System.Windows.Forms.Button();
            this.cbxNewLine = new System.Windows.Forms.CheckBox();
            this.cbxCarriageReturn = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.cbSelectIfDangerShieldIsUsed = new System.Windows.Forms.CheckBox();
            this.lblArduinoConnectionSettingsHelpDkal = new System.Windows.Forms.Label();
            this.btnScanPortsDkal = new System.Windows.Forms.Button();
            this.cbbSerialPortsDkal = new System.Windows.Forms.ComboBox();
            this.cbbBaudRateDkal = new System.Windows.Forms.ComboBox();
            this.label17 = new System.Windows.Forms.Label();
            this.btnSerialPortOpenDkal = new System.Windows.Forms.Button();
            this.gbxLoggingDkal = new System.Windows.Forms.GroupBox();
            this.rtbLogging = new System.Windows.Forms.RichTextBox();
            this.tbpStartUpScreen = new System.Windows.Forms.TabPage();
            this.label8 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnStartApplication = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.tbcMain = new System.Windows.Forms.TabControl();
            this.mstMain.SuspendLayout();
            this.tbpPlayer.SuspendLayout();
            this.tbpQuickGuide.SuspendLayout();
            this.tbpAstroidinatorByLucas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbxGameFieldLkna)).BeginInit();
            this.tbpTestGround.SuspendLayout();
            this.tbpSerCom.SuspendLayout();
            this.gbxConnectionDkal.SuspendLayout();
            this.gbxLoggingDkal.SuspendLayout();
            this.tbpStartUpScreen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.tbcMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // serialPortArduinoConnection
            // 
            this.serialPortArduinoConnection.BaudRate = 115200;
            this.serialPortArduinoConnection.DtrEnable = true;
            this.serialPortArduinoConnection.ReadBufferSize = 19200;
            this.serialPortArduinoConnection.ReadTimeout = 5000;
            this.serialPortArduinoConnection.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.serialPortArduinoConnection_DataReceived);
            // 
            // tmrMain
            // 
            this.tmrMain.Interval = 10;
            this.tmrMain.Tick += new System.EventHandler(this.tmrMain_Tick);
            // 
            // msiScaLocation
            // 
            this.msiScaLocation.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.msiScaAbout,
            this.msiScaQuit,
            this.msiScaReleaseNotes,
            this.locationToolStripMenuItem});
            this.msiScaLocation.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.msiScaLocation.Name = "msiScaLocation";
            this.msiScaLocation.Size = new System.Drawing.Size(62, 29);
            this.msiScaLocation.Text = "SCA";
            // 
            // msiScaAbout
            // 
            this.msiScaAbout.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.msiScaAbout.Name = "msiScaAbout";
            this.msiScaAbout.Size = new System.Drawing.Size(261, 34);
            this.msiScaAbout.Text = "About..";
            this.msiScaAbout.Click += new System.EventHandler(this.btnAboutDkal_Click);
            // 
            // msiScaQuit
            // 
            this.msiScaQuit.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.msiScaQuit.Name = "msiScaQuit";
            this.msiScaQuit.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
            | System.Windows.Forms.Keys.Q)));
            this.msiScaQuit.Size = new System.Drawing.Size(261, 34);
            this.msiScaQuit.Text = "Quit";
            this.msiScaQuit.Click += new System.EventHandler(this.msiScaQuit_Click);
            // 
            // msiScaReleaseNotes
            // 
            this.msiScaReleaseNotes.Name = "msiScaReleaseNotes";
            this.msiScaReleaseNotes.Size = new System.Drawing.Size(261, 34);
            this.msiScaReleaseNotes.Text = "release notes";
            this.msiScaReleaseNotes.Click += new System.EventHandler(this.releaseNotesToolStripMenuItem_Click);
            // 
            // locationToolStripMenuItem
            // 
            this.locationToolStripMenuItem.Name = "locationToolStripMenuItem";
            this.locationToolStripMenuItem.Size = new System.Drawing.Size(261, 34);
            this.locationToolStripMenuItem.Text = "location";
            this.locationToolStripMenuItem.Click += new System.EventHandler(this.locationToolStripMenuItem_Click);
            // 
            // msiFile
            // 
            this.msiFile.Name = "msiFile";
            this.msiFile.Size = new System.Drawing.Size(54, 29);
            this.msiFile.Text = "File";
            // 
            // msiEdit
            // 
            this.msiEdit.Name = "msiEdit";
            this.msiEdit.Size = new System.Drawing.Size(58, 29);
            this.msiEdit.Text = "Edit";
            // 
            // msiView
            // 
            this.msiView.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.msiViewCustom,
            this.msiViewSerialCommunication,
            this.msiViewTestGround,
            this.msiQuickGuide});
            this.msiView.Name = "msiView";
            this.msiView.Size = new System.Drawing.Size(65, 29);
            this.msiView.Text = "View";
            // 
            // msiViewCustom
            // 
            this.msiViewCustom.Name = "msiViewCustom";
            this.msiViewCustom.Size = new System.Drawing.Size(287, 34);
            this.msiViewCustom.Text = "astroidinator by lucas";
            this.msiViewCustom.Click += new System.EventHandler(this.msiViewCustom_Click);
            // 
            // msiViewSerialCommunication
            // 
            this.msiViewSerialCommunication.Name = "msiViewSerialCommunication";
            this.msiViewSerialCommunication.Size = new System.Drawing.Size(287, 34);
            this.msiViewSerialCommunication.Text = "Serial Communication";
            this.msiViewSerialCommunication.Click += new System.EventHandler(this.msiViewSerialCommunication_Click);
            // 
            // msiViewTestGround
            // 
            this.msiViewTestGround.Name = "msiViewTestGround";
            this.msiViewTestGround.Size = new System.Drawing.Size(287, 34);
            this.msiViewTestGround.Text = "Test Ground";
            this.msiViewTestGround.Click += new System.EventHandler(this.msiViewTestGround_Click);
            // 
            // msiQuickGuide
            // 
            this.msiQuickGuide.Name = "msiQuickGuide";
            this.msiQuickGuide.Size = new System.Drawing.Size(287, 34);
            this.msiQuickGuide.Text = "Quick guide";
            this.msiQuickGuide.Click += new System.EventHandler(this.msiQuickGuide_Click);
            // 
            // msiHelp
            // 
            this.msiHelp.Name = "msiHelp";
            this.msiHelp.Size = new System.Drawing.Size(65, 29);
            this.msiHelp.Text = "Help";
            this.msiHelp.Click += new System.EventHandler(this.msiHelp_Click);
            // 
            // msiLogging
            // 
            this.msiLogging.CheckOnClick = true;
            this.msiLogging.Name = "msiLogging";
            this.msiLogging.Size = new System.Drawing.Size(94, 29);
            this.msiLogging.Text = "Logging";
            this.msiLogging.Click += new System.EventHandler(this.msiLogging_Click);
            // 
            // msiManualLkna
            // 
            this.msiManualLkna.Name = "msiManualLkna";
            this.msiManualLkna.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
            | System.Windows.Forms.Keys.M)));
            this.msiManualLkna.Size = new System.Drawing.Size(86, 29);
            this.msiManualLkna.Text = "manual";
            this.msiManualLkna.Click += new System.EventHandler(this.msiManualLkna_Click);
            // 
            // msiPlayerLkna
            // 
            this.msiPlayerLkna.Name = "msiPlayerLkna";
            this.msiPlayerLkna.Size = new System.Drawing.Size(76, 29);
            this.msiPlayerLkna.Text = "player";
            this.msiPlayerLkna.Click += new System.EventHandler(this.msiPlayerLkna_Click);
            // 
            // mstMain
            // 
            this.mstMain.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.mstMain.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.mstMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.msiScaLocation,
            this.msiFile,
            this.msiEdit,
            this.msiView,
            this.msiHelp,
            this.msiLogging,
            this.msiManualLkna,
            this.msiPlayerLkna});
            this.mstMain.Location = new System.Drawing.Point(0, 0);
            this.mstMain.Name = "mstMain";
            this.mstMain.Padding = new System.Windows.Forms.Padding(7, 2, 0, 2);
            this.mstMain.Size = new System.Drawing.Size(962, 33);
            this.mstMain.TabIndex = 27;
            this.mstMain.Text = "menuStrip1";
            // 
            // tbpPlayer
            // 
            this.tbpPlayer.Controls.Add(this.btnPlayerNameLkna);
            this.tbpPlayer.Controls.Add(this.label11);
            this.tbpPlayer.Controls.Add(this.txbPlayerNameLkna);
            this.tbpPlayer.Location = new System.Drawing.Point(4, 29);
            this.tbpPlayer.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbpPlayer.Name = "tbpPlayer";
            this.tbpPlayer.Size = new System.Drawing.Size(934, 472);
            this.tbpPlayer.TabIndex = 6;
            this.tbpPlayer.Text = "player";
            this.tbpPlayer.UseVisualStyleBackColor = true;
            // 
            // btnPlayerNameLkna
            // 
            this.btnPlayerNameLkna.Location = new System.Drawing.Point(73, 111);
            this.btnPlayerNameLkna.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnPlayerNameLkna.Name = "btnPlayerNameLkna";
            this.btnPlayerNameLkna.Size = new System.Drawing.Size(177, 29);
            this.btnPlayerNameLkna.TabIndex = 2;
            this.btnPlayerNameLkna.Text = "select";
            this.btnPlayerNameLkna.UseVisualStyleBackColor = true;
            this.btnPlayerNameLkna.Click += new System.EventHandler(this.btnPlayerNameLkna_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(58, 58);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(92, 20);
            this.label11.TabIndex = 1;
            this.label11.Text = "insert name";
            // 
            // txbPlayerNameLkna
            // 
            this.txbPlayerNameLkna.Location = new System.Drawing.Point(160, 51);
            this.txbPlayerNameLkna.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txbPlayerNameLkna.Name = "txbPlayerNameLkna";
            this.txbPlayerNameLkna.Size = new System.Drawing.Size(112, 26);
            this.txbPlayerNameLkna.TabIndex = 0;
            // 
            // tbpQuickGuide
            // 
            this.tbpQuickGuide.Controls.Add(this.label6);
            this.tbpQuickGuide.Location = new System.Drawing.Point(4, 29);
            this.tbpQuickGuide.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbpQuickGuide.Name = "tbpQuickGuide";
            this.tbpQuickGuide.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbpQuickGuide.Size = new System.Drawing.Size(934, 472);
            this.tbpQuickGuide.TabIndex = 4;
            this.tbpQuickGuide.Text = "Quick guide";
            this.tbpQuickGuide.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(7, 15);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(325, 20);
            this.label6.TabIndex = 0;
            this.label6.Text = "Create a workflow here to quickly get started!";
            // 
            // tbpAstroidinatorByLucas
            // 
            this.tbpAstroidinatorByLucas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.tbpAstroidinatorByLucas.Controls.Add(this.label14);
            this.tbpAstroidinatorByLucas.Controls.Add(this.label13);
            this.tbpAstroidinatorByLucas.Controls.Add(this.label12);
            this.tbpAstroidinatorByLucas.Controls.Add(this.lblPlayerNameLkna);
            this.tbpAstroidinatorByLucas.Controls.Add(this.lblMissCounterLkna);
            this.tbpAstroidinatorByLucas.Controls.Add(this.pnlMissLkna);
            this.tbpAstroidinatorByLucas.Controls.Add(this.pnlCroshairLkna);
            this.tbpAstroidinatorByLucas.Controls.Add(this.lblHitsLkna);
            this.tbpAstroidinatorByLucas.Controls.Add(this.btnStartTimer);
            this.tbpAstroidinatorByLucas.Controls.Add(this.pnlFlakLkna);
            this.tbpAstroidinatorByLucas.Controls.Add(this.pnlFlakBatteryLkna);
            this.tbpAstroidinatorByLucas.Controls.Add(this.label);
            this.tbpAstroidinatorByLucas.Controls.Add(this.pbxGameFieldLkna);
            this.tbpAstroidinatorByLucas.Location = new System.Drawing.Point(4, 29);
            this.tbpAstroidinatorByLucas.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbpAstroidinatorByLucas.Name = "tbpAstroidinatorByLucas";
            this.tbpAstroidinatorByLucas.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbpAstroidinatorByLucas.Size = new System.Drawing.Size(934, 472);
            this.tbpAstroidinatorByLucas.TabIndex = 2;
            this.tbpAstroidinatorByLucas.Text = "astroidinator by lucas knaapen";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(417, 22);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(58, 20);
            this.label14.TabIndex = 12;
            this.label14.Text = "WASD";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(309, 22);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(69, 20);
            this.label13.TabIndex = 11;
            this.label13.Text = "hit score";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(192, 24);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(84, 20);
            this.label12.TabIndex = 10;
            this.label12.Text = "miss score";
            // 
            // lblPlayerNameLkna
            // 
            this.lblPlayerNameLkna.AutoSize = true;
            this.lblPlayerNameLkna.Location = new System.Drawing.Point(73, 24);
            this.lblPlayerNameLkna.Name = "lblPlayerNameLkna";
            this.lblPlayerNameLkna.Size = new System.Drawing.Size(49, 20);
            this.lblPlayerNameLkna.TabIndex = 9;
            this.lblPlayerNameLkna.Text = "name";
            // 
            // lblMissCounterLkna
            // 
            this.lblMissCounterLkna.AutoSize = true;
            this.lblMissCounterLkna.Location = new System.Drawing.Point(280, 24);
            this.lblMissCounterLkna.Name = "lblMissCounterLkna";
            this.lblMissCounterLkna.Size = new System.Drawing.Size(24, 20);
            this.lblMissCounterLkna.TabIndex = 8;
            this.lblMissCounterLkna.Text = "---";
            // 
            // pnlMissLkna
            // 
            this.pnlMissLkna.BackColor = System.Drawing.Color.Red;
            this.pnlMissLkna.Location = new System.Drawing.Point(25, 24);
            this.pnlMissLkna.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlMissLkna.Name = "pnlMissLkna";
            this.pnlMissLkna.Size = new System.Drawing.Size(1, 409);
            this.pnlMissLkna.TabIndex = 7;
            // 
            // pnlCroshairLkna
            // 
            this.pnlCroshairLkna.BackColor = System.Drawing.Color.LightCyan;
            this.pnlCroshairLkna.Location = new System.Drawing.Point(47, 52);
            this.pnlCroshairLkna.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlCroshairLkna.Name = "pnlCroshairLkna";
            this.pnlCroshairLkna.Size = new System.Drawing.Size(778, 5);
            this.pnlCroshairLkna.TabIndex = 6;
            // 
            // lblHitsLkna
            // 
            this.lblHitsLkna.AutoSize = true;
            this.lblHitsLkna.Location = new System.Drawing.Point(380, 24);
            this.lblHitsLkna.Name = "lblHitsLkna";
            this.lblHitsLkna.Size = new System.Drawing.Size(24, 20);
            this.lblHitsLkna.TabIndex = 5;
            this.lblHitsLkna.Text = "---";
            // 
            // btnStartTimer
            // 
            this.btnStartTimer.BackColor = System.Drawing.Color.White;
            this.btnStartTimer.Location = new System.Drawing.Point(529, 18);
            this.btnStartTimer.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnStartTimer.Name = "btnStartTimer";
            this.btnStartTimer.Size = new System.Drawing.Size(84, 29);
            this.btnStartTimer.TabIndex = 4;
            this.btnStartTimer.Text = "start";
            this.btnStartTimer.UseVisualStyleBackColor = false;
            this.btnStartTimer.Click += new System.EventHandler(this.btnStartTimer_Click);
            // 
            // pnlFlakLkna
            // 
            this.pnlFlakLkna.BackColor = System.Drawing.Color.Blue;
            this.pnlFlakLkna.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlFlakLkna.Location = new System.Drawing.Point(831, 34);
            this.pnlFlakLkna.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlFlakLkna.Name = "pnlFlakLkna";
            this.pnlFlakLkna.Size = new System.Drawing.Size(42, 41);
            this.pnlFlakLkna.TabIndex = 3;
            // 
            // pnlFlakBatteryLkna
            // 
            this.pnlFlakBatteryLkna.BackColor = System.Drawing.Color.Blue;
            this.pnlFlakBatteryLkna.Location = new System.Drawing.Point(892, 24);
            this.pnlFlakBatteryLkna.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlFlakBatteryLkna.Name = "pnlFlakBatteryLkna";
            this.pnlFlakBatteryLkna.Size = new System.Drawing.Size(16, 409);
            this.pnlFlakBatteryLkna.TabIndex = 2;
            // 
            // label
            // 
            this.label.AutoSize = true;
            this.label.Location = new System.Drawing.Point(478, 24);
            this.label.Name = "label";
            this.label.Size = new System.Drawing.Size(24, 20);
            this.label.TabIndex = 1;
            this.label.Text = "---";
            // 
            // pbxGameFieldLkna
            // 
            this.pbxGameFieldLkna.BackColor = System.Drawing.Color.White;
            this.pbxGameFieldLkna.Location = new System.Drawing.Point(7, 8);
            this.pbxGameFieldLkna.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pbxGameFieldLkna.Name = "pbxGameFieldLkna";
            this.pbxGameFieldLkna.Size = new System.Drawing.Size(919, 454);
            this.pbxGameFieldLkna.TabIndex = 0;
            this.pbxGameFieldLkna.TabStop = false;
            this.pbxGameFieldLkna.MouseClick += new System.Windows.Forms.MouseEventHandler(this.pbxGameFieldLkna_MouseClick);
            // 
            // tbpTestGround
            // 
            this.tbpTestGround.Controls.Add(this.rbnKeyFromKeyBoard);
            this.tbpTestGround.Controls.Add(this.rbnKeyFormArduino);
            this.tbpTestGround.Controls.Add(this.btnResetArduino);
            this.tbpTestGround.Controls.Add(this.label3);
            this.tbpTestGround.Controls.Add(this.btnWriteDefault);
            this.tbpTestGround.Controls.Add(this.txbWriteCustom);
            this.tbpTestGround.Controls.Add(this.lblSent);
            this.tbpTestGround.Controls.Add(this.label2);
            this.tbpTestGround.Controls.Add(this.btnRead);
            this.tbpTestGround.Controls.Add(this.lblReturned);
            this.tbpTestGround.Controls.Add(this.label4);
            this.tbpTestGround.Controls.Add(this.btnWrite);
            this.tbpTestGround.Location = new System.Drawing.Point(4, 29);
            this.tbpTestGround.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbpTestGround.Name = "tbpTestGround";
            this.tbpTestGround.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbpTestGround.Size = new System.Drawing.Size(934, 472);
            this.tbpTestGround.TabIndex = 1;
            this.tbpTestGround.Text = "TestGround";
            this.tbpTestGround.UseVisualStyleBackColor = true;
            // 
            // rbnKeyFromKeyBoard
            // 
            this.rbnKeyFromKeyBoard.AutoSize = true;
            this.rbnKeyFromKeyBoard.Checked = true;
            this.rbnKeyFromKeyBoard.Location = new System.Drawing.Point(130, 252);
            this.rbnKeyFromKeyBoard.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.rbnKeyFromKeyBoard.Name = "rbnKeyFromKeyBoard";
            this.rbnKeyFromKeyBoard.Size = new System.Drawing.Size(101, 24);
            this.rbnKeyFromKeyBoard.TabIndex = 27;
            this.rbnKeyFromKeyBoard.TabStop = true;
            this.rbnKeyFromKeyBoard.Text = "Keyboard";
            this.rbnKeyFromKeyBoard.UseVisualStyleBackColor = true;
            this.rbnKeyFromKeyBoard.CheckedChanged += new System.EventHandler(this.rbnKeyFromKeyBoard_CheckedChanged);
            // 
            // rbnKeyFormArduino
            // 
            this.rbnKeyFormArduino.AutoSize = true;
            this.rbnKeyFormArduino.Location = new System.Drawing.Point(14, 252);
            this.rbnKeyFormArduino.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.rbnKeyFormArduino.Name = "rbnKeyFormArduino";
            this.rbnKeyFormArduino.Size = new System.Drawing.Size(89, 24);
            this.rbnKeyFormArduino.TabIndex = 28;
            this.rbnKeyFormArduino.Text = "Arduino";
            this.rbnKeyFormArduino.UseVisualStyleBackColor = true;
            this.rbnKeyFormArduino.CheckedChanged += new System.EventHandler(this.rbnKeyFormArduino_CheckedChanged);
            // 
            // btnResetArduino
            // 
            this.btnResetArduino.Location = new System.Drawing.Point(8, 9);
            this.btnResetArduino.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnResetArduino.Name = "btnResetArduino";
            this.btnResetArduino.Size = new System.Drawing.Size(112, 35);
            this.btnResetArduino.TabIndex = 20;
            this.btnResetArduino.Text = "Reset Arduino";
            this.btnResetArduino.UseVisualStyleBackColor = true;
            this.btnResetArduino.Click += new System.EventHandler(this.btnResetArduino_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(129, 61);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(65, 20);
            this.label3.TabIndex = 19;
            this.label3.Text = "custom:";
            // 
            // btnWriteDefault
            // 
            this.btnWriteDefault.Location = new System.Drawing.Point(8, 98);
            this.btnWriteDefault.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnWriteDefault.Name = "btnWriteDefault";
            this.btnWriteDefault.Size = new System.Drawing.Size(112, 35);
            this.btnWriteDefault.TabIndex = 18;
            this.btnWriteDefault.Text = "Write default";
            this.btnWriteDefault.UseVisualStyleBackColor = true;
            this.btnWriteDefault.Click += new System.EventHandler(this.btnWriteDefault_Click);
            // 
            // txbWriteCustom
            // 
            this.txbWriteCustom.Location = new System.Drawing.Point(224, 56);
            this.txbWriteCustom.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txbWriteCustom.Name = "txbWriteCustom";
            this.txbWriteCustom.Size = new System.Drawing.Size(163, 26);
            this.txbWriteCustom.TabIndex = 17;
            // 
            // lblSent
            // 
            this.lblSent.AutoSize = true;
            this.lblSent.Location = new System.Drawing.Point(219, 105);
            this.lblSent.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSent.Name = "lblSent";
            this.lblSent.Size = new System.Drawing.Size(24, 20);
            this.lblSent.TabIndex = 16;
            this.lblSent.Text = "---";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(129, 105);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 20);
            this.label2.TabIndex = 15;
            this.label2.Text = "Sent:";
            // 
            // btnRead
            // 
            this.btnRead.Location = new System.Drawing.Point(8, 142);
            this.btnRead.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnRead.Name = "btnRead";
            this.btnRead.Size = new System.Drawing.Size(112, 35);
            this.btnRead.TabIndex = 14;
            this.btnRead.Text = "Read";
            this.btnRead.UseVisualStyleBackColor = true;
            this.btnRead.Click += new System.EventHandler(this.btnRead_Click);
            // 
            // lblReturned
            // 
            this.lblReturned.AutoSize = true;
            this.lblReturned.Location = new System.Drawing.Point(219, 150);
            this.lblReturned.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblReturned.Name = "lblReturned";
            this.lblReturned.Size = new System.Drawing.Size(24, 20);
            this.lblReturned.TabIndex = 12;
            this.lblReturned.Text = "---";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(129, 150);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(80, 20);
            this.label4.TabIndex = 13;
            this.label4.Text = "Returned:";
            // 
            // btnWrite
            // 
            this.btnWrite.Location = new System.Drawing.Point(8, 52);
            this.btnWrite.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnWrite.Name = "btnWrite";
            this.btnWrite.Size = new System.Drawing.Size(112, 35);
            this.btnWrite.TabIndex = 11;
            this.btnWrite.Text = "Write";
            this.btnWrite.UseVisualStyleBackColor = true;
            this.btnWrite.Click += new System.EventHandler(this.btnWrite_Click);
            // 
            // tbpSerCom
            // 
            this.tbpSerCom.Controls.Add(this.gbxConnectionDkal);
            this.tbpSerCom.Controls.Add(this.gbxLoggingDkal);
            this.tbpSerCom.Location = new System.Drawing.Point(4, 29);
            this.tbpSerCom.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbpSerCom.Name = "tbpSerCom";
            this.tbpSerCom.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbpSerCom.Size = new System.Drawing.Size(934, 472);
            this.tbpSerCom.TabIndex = 0;
            this.tbpSerCom.Text = "SerCom";
            this.tbpSerCom.UseVisualStyleBackColor = true;
            // 
            // gbxConnectionDkal
            // 
            this.gbxConnectionDkal.Controls.Add(this.btnAboutDkal);
            this.gbxConnectionDkal.Controls.Add(this.btClearInOutBuffer);
            this.gbxConnectionDkal.Controls.Add(this.cbxNewLine);
            this.gbxConnectionDkal.Controls.Add(this.cbxCarriageReturn);
            this.gbxConnectionDkal.Controls.Add(this.label1);
            this.gbxConnectionDkal.Controls.Add(this.label7);
            this.gbxConnectionDkal.Controls.Add(this.cbSelectIfDangerShieldIsUsed);
            this.gbxConnectionDkal.Controls.Add(this.lblArduinoConnectionSettingsHelpDkal);
            this.gbxConnectionDkal.Controls.Add(this.btnScanPortsDkal);
            this.gbxConnectionDkal.Controls.Add(this.cbbSerialPortsDkal);
            this.gbxConnectionDkal.Controls.Add(this.cbbBaudRateDkal);
            this.gbxConnectionDkal.Controls.Add(this.label17);
            this.gbxConnectionDkal.Controls.Add(this.btnSerialPortOpenDkal);
            this.gbxConnectionDkal.Location = new System.Drawing.Point(8, 14);
            this.gbxConnectionDkal.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbxConnectionDkal.Name = "gbxConnectionDkal";
            this.gbxConnectionDkal.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbxConnectionDkal.Size = new System.Drawing.Size(215, 444);
            this.gbxConnectionDkal.TabIndex = 24;
            this.gbxConnectionDkal.TabStop = false;
            this.gbxConnectionDkal.Text = "Arduino connection";
            // 
            // btnAboutDkal
            // 
            this.btnAboutDkal.Location = new System.Drawing.Point(12, 390);
            this.btnAboutDkal.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnAboutDkal.Name = "btnAboutDkal";
            this.btnAboutDkal.Size = new System.Drawing.Size(188, 35);
            this.btnAboutDkal.TabIndex = 26;
            this.btnAboutDkal.Text = "About";
            this.btnAboutDkal.UseVisualStyleBackColor = true;
            this.btnAboutDkal.Click += new System.EventHandler(this.btnAboutDkal_Click);
            // 
            // btClearInOutBuffer
            // 
            this.btClearInOutBuffer.Location = new System.Drawing.Point(12, 346);
            this.btClearInOutBuffer.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btClearInOutBuffer.Name = "btClearInOutBuffer";
            this.btClearInOutBuffer.Size = new System.Drawing.Size(188, 35);
            this.btClearInOutBuffer.TabIndex = 30;
            this.btClearInOutBuffer.Text = "Clear InOut Buffer";
            this.btClearInOutBuffer.UseVisualStyleBackColor = true;
            this.btClearInOutBuffer.Click += new System.EventHandler(this.btClearInOutBuffer_Click);
            // 
            // cbxNewLine
            // 
            this.cbxNewLine.AutoSize = true;
            this.cbxNewLine.Location = new System.Drawing.Point(17, 266);
            this.cbxNewLine.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbxNewLine.Name = "cbxNewLine";
            this.cbxNewLine.Size = new System.Drawing.Size(117, 24);
            this.cbxNewLine.TabIndex = 29;
            this.cbxNewLine.Text = "new line:  \\n";
            this.cbxNewLine.UseVisualStyleBackColor = true;
            // 
            // cbxCarriageReturn
            // 
            this.cbxCarriageReturn.AutoSize = true;
            this.cbxCarriageReturn.Location = new System.Drawing.Point(17, 231);
            this.cbxCarriageReturn.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbxCarriageReturn.Name = "cbxCarriageReturn";
            this.cbxCarriageReturn.Size = new System.Drawing.Size(155, 24);
            this.cbxCarriageReturn.TabIndex = 28;
            this.cbxCarriageReturn.Text = "carriage return: \\r";
            this.cbxCarriageReturn.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 206);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(161, 20);
            this.label1.TabIndex = 27;
            this.label1.Text = "line ending in Tx data:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(9, 114);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(42, 20);
            this.label7.TabIndex = 26;
            this.label7.Text = "Port:";
            // 
            // cbSelectIfDangerShieldIsUsed
            // 
            this.cbSelectIfDangerShieldIsUsed.AutoSize = true;
            this.cbSelectIfDangerShieldIsUsed.Location = new System.Drawing.Point(14, 74);
            this.cbSelectIfDangerShieldIsUsed.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbSelectIfDangerShieldIsUsed.Name = "cbSelectIfDangerShieldIsUsed";
            this.cbSelectIfDangerShieldIsUsed.Size = new System.Drawing.Size(187, 24);
            this.cbSelectIfDangerShieldIsUsed.TabIndex = 11;
            this.cbSelectIfDangerShieldIsUsed.Text = "remove last character";
            this.cbSelectIfDangerShieldIsUsed.UseVisualStyleBackColor = true;
            // 
            // lblArduinoConnectionSettingsHelpDkal
            // 
            this.lblArduinoConnectionSettingsHelpDkal.AutoSize = true;
            this.lblArduinoConnectionSettingsHelpDkal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.lblArduinoConnectionSettingsHelpDkal.Location = new System.Drawing.Point(567, 0);
            this.lblArduinoConnectionSettingsHelpDkal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblArduinoConnectionSettingsHelpDkal.Name = "lblArduinoConnectionSettingsHelpDkal";
            this.lblArduinoConnectionSettingsHelpDkal.Size = new System.Drawing.Size(18, 20);
            this.lblArduinoConnectionSettingsHelpDkal.TabIndex = 10;
            this.lblArduinoConnectionSettingsHelpDkal.Text = "?";
            // 
            // btnScanPortsDkal
            // 
            this.btnScanPortsDkal.Location = new System.Drawing.Point(14, 29);
            this.btnScanPortsDkal.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnScanPortsDkal.Name = "btnScanPortsDkal";
            this.btnScanPortsDkal.Size = new System.Drawing.Size(192, 35);
            this.btnScanPortsDkal.TabIndex = 3;
            this.btnScanPortsDkal.Text = "Scan USB ports";
            this.btnScanPortsDkal.UseVisualStyleBackColor = true;
            this.btnScanPortsDkal.Click += new System.EventHandler(this.btnScanPortsDkal_Click);
            // 
            // cbbSerialPortsDkal
            // 
            this.cbbSerialPortsDkal.FormattingEnabled = true;
            this.cbbSerialPortsDkal.Location = new System.Drawing.Point(62, 109);
            this.cbbSerialPortsDkal.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbbSerialPortsDkal.Name = "cbbSerialPortsDkal";
            this.cbbSerialPortsDkal.Size = new System.Drawing.Size(138, 28);
            this.cbbSerialPortsDkal.TabIndex = 2;
            this.cbbSerialPortsDkal.SelectedIndexChanged += new System.EventHandler(this.cbbSerialPortsDkal_SelectedIndexChanged);
            // 
            // cbbBaudRateDkal
            // 
            this.cbbBaudRateDkal.FormattingEnabled = true;
            this.cbbBaudRateDkal.Items.AddRange(new object[] {
            "select..",
            "9600",
            "19200",
            "38400",
            "57600",
            "115200"});
            this.cbbBaudRateDkal.Location = new System.Drawing.Point(14, 171);
            this.cbbBaudRateDkal.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbbBaudRateDkal.Name = "cbbBaudRateDkal";
            this.cbbBaudRateDkal.Size = new System.Drawing.Size(185, 28);
            this.cbbBaudRateDkal.TabIndex = 4;
            this.cbbBaudRateDkal.SelectedIndexChanged += new System.EventHandler(this.cbbBaudRateDkal_SelectedIndexChanged);
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Enabled = false;
            this.label17.Location = new System.Drawing.Point(9, 146);
            this.label17.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(184, 20);
            this.label17.TabIndex = 5;
            this.label17.Text = "select Arduino Baudrate:";
            // 
            // btnSerialPortOpenDkal
            // 
            this.btnSerialPortOpenDkal.Enabled = false;
            this.btnSerialPortOpenDkal.Location = new System.Drawing.Point(12, 301);
            this.btnSerialPortOpenDkal.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnSerialPortOpenDkal.Name = "btnSerialPortOpenDkal";
            this.btnSerialPortOpenDkal.Size = new System.Drawing.Size(188, 35);
            this.btnSerialPortOpenDkal.TabIndex = 6;
            this.btnSerialPortOpenDkal.Text = "Open port";
            this.btnSerialPortOpenDkal.UseVisualStyleBackColor = true;
            this.btnSerialPortOpenDkal.Click += new System.EventHandler(this.btnSerialPortOpenDkal_Click);
            // 
            // gbxLoggingDkal
            // 
            this.gbxLoggingDkal.Controls.Add(this.rtbLogging);
            this.gbxLoggingDkal.Location = new System.Drawing.Point(231, 14);
            this.gbxLoggingDkal.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbxLoggingDkal.Name = "gbxLoggingDkal";
            this.gbxLoggingDkal.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbxLoggingDkal.Size = new System.Drawing.Size(692, 444);
            this.gbxLoggingDkal.TabIndex = 25;
            this.gbxLoggingDkal.TabStop = false;
            this.gbxLoggingDkal.Text = "Logging: double click to clear";
            // 
            // rtbLogging
            // 
            this.rtbLogging.BackColor = System.Drawing.Color.White;
            this.rtbLogging.Location = new System.Drawing.Point(9, 29);
            this.rtbLogging.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.rtbLogging.Name = "rtbLogging";
            this.rtbLogging.Size = new System.Drawing.Size(671, 404);
            this.rtbLogging.TabIndex = 0;
            this.rtbLogging.Text = "";
            this.rtbLogging.WordWrap = false;
            this.rtbLogging.DoubleClick += new System.EventHandler(this.rtbLogging_DoubleClick);
            // 
            // tbpStartUpScreen
            // 
            this.tbpStartUpScreen.Controls.Add(this.label8);
            this.tbpStartUpScreen.Controls.Add(this.label5);
            this.tbpStartUpScreen.Controls.Add(this.btnStartApplication);
            this.tbpStartUpScreen.Controls.Add(this.pictureBox1);
            this.tbpStartUpScreen.Location = new System.Drawing.Point(4, 29);
            this.tbpStartUpScreen.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbpStartUpScreen.Name = "tbpStartUpScreen";
            this.tbpStartUpScreen.Size = new System.Drawing.Size(934, 472);
            this.tbpStartUpScreen.TabIndex = 3;
            this.tbpStartUpScreen.Text = "StartUpScreen";
            this.tbpStartUpScreen.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(32, 354);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(112, 20);
            this.label8.TabIndex = 3;
            this.label8.Text = "lucas knaapen";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Turquoise;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(14, 66);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(857, 46);
            this.label5.TabIndex = 2;
            this.label5.Text = "Serial Communication Arduino (SCA) Template";
            // 
            // btnStartApplication
            // 
            this.btnStartApplication.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStartApplication.Location = new System.Drawing.Point(21, 134);
            this.btnStartApplication.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnStartApplication.Name = "btnStartApplication";
            this.btnStartApplication.Size = new System.Drawing.Size(158, 59);
            this.btnStartApplication.TabIndex = 1;
            this.btnStartApplication.Text = "Start";
            this.btnStartApplication.UseVisualStyleBackColor = true;
            this.btnStartApplication.Click += new System.EventHandler(this.btnStartApplication_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Turquoise;
            this.pictureBox1.Location = new System.Drawing.Point(3, 4);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(926, 461);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // tbcMain
            // 
            this.tbcMain.Controls.Add(this.tbpStartUpScreen);
            this.tbcMain.Controls.Add(this.tbpSerCom);
            this.tbcMain.Controls.Add(this.tbpTestGround);
            this.tbcMain.Controls.Add(this.tbpAstroidinatorByLucas);
            this.tbcMain.Controls.Add(this.tbpQuickGuide);
            this.tbcMain.Controls.Add(this.tbpPlayer);
            this.tbcMain.Location = new System.Drawing.Point(14, 38);
            this.tbcMain.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbcMain.Name = "tbcMain";
            this.tbcMain.SelectedIndex = 0;
            this.tbcMain.Size = new System.Drawing.Size(942, 505);
            this.tbcMain.TabIndex = 26;
            this.tbcMain.Click += new System.EventHandler(this.tbcMain_Click);
            this.tbcMain.MouseClick += new System.Windows.Forms.MouseEventHandler(this.pbxGameFieldLkna_MouseClick);
            // 
            // fmArduinoSerialConnect
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(962, 558);
            this.Controls.Add(this.tbcMain);
            this.Controls.Add(this.mstMain);
            this.KeyPreview = true;
            this.MainMenuStrip = this.mstMain;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "fmArduinoSerialConnect";
            this.Text = "Arduino Serial Connect";
            this.Load += new System.EventHandler(this.fmArduinoSerialConnect_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.fmArduinoSerialConnect_KeyDown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.fmArduinoSerialConnect_KeyUp);
            this.mstMain.ResumeLayout(false);
            this.mstMain.PerformLayout();
            this.tbpPlayer.ResumeLayout(false);
            this.tbpPlayer.PerformLayout();
            this.tbpQuickGuide.ResumeLayout(false);
            this.tbpQuickGuide.PerformLayout();
            this.tbpAstroidinatorByLucas.ResumeLayout(false);
            this.tbpAstroidinatorByLucas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbxGameFieldLkna)).EndInit();
            this.tbpTestGround.ResumeLayout(false);
            this.tbpTestGround.PerformLayout();
            this.tbpSerCom.ResumeLayout(false);
            this.gbxConnectionDkal.ResumeLayout(false);
            this.gbxConnectionDkal.PerformLayout();
            this.gbxLoggingDkal.ResumeLayout(false);
            this.tbpStartUpScreen.ResumeLayout(false);
            this.tbpStartUpScreen.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.tbcMain.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.IO.Ports.SerialPort serialPortArduinoConnection;
        private System.Windows.Forms.Timer tmrMain;
        private System.Windows.Forms.ToolStripMenuItem msiScaLocation;
        private System.Windows.Forms.ToolStripMenuItem msiScaAbout;
        private System.Windows.Forms.ToolStripMenuItem msiScaQuit;
        private System.Windows.Forms.ToolStripMenuItem msiFile;
        private System.Windows.Forms.ToolStripMenuItem msiEdit;
        private System.Windows.Forms.ToolStripMenuItem msiView;
        private System.Windows.Forms.ToolStripMenuItem msiViewCustom;
        private System.Windows.Forms.ToolStripMenuItem msiViewSerialCommunication;
        private System.Windows.Forms.ToolStripMenuItem msiViewTestGround;
        private System.Windows.Forms.ToolStripMenuItem msiQuickGuide;
        private System.Windows.Forms.ToolStripMenuItem msiHelp;
        private System.Windows.Forms.ToolStripMenuItem msiLogging;
        private System.Windows.Forms.ToolStripMenuItem msiManualLkna;
        private System.Windows.Forms.ToolStripMenuItem msiPlayerLkna;
        private System.Windows.Forms.MenuStrip mstMain;
        private System.Windows.Forms.TabPage tbpPlayer;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txbPlayerNameLkna;
        private System.Windows.Forms.TabPage tbpQuickGuide;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TabPage tbpAstroidinatorByLucas;
        private System.Windows.Forms.Label lblPlayerNameLkna;
        private System.Windows.Forms.Label lblMissCounterLkna;
        private System.Windows.Forms.Panel pnlMissLkna;
        private System.Windows.Forms.Panel pnlCroshairLkna;
        private System.Windows.Forms.Label lblHitsLkna;
        private System.Windows.Forms.Button btnStartTimer;
        private System.Windows.Forms.Panel pnlFlakLkna;
        private System.Windows.Forms.Panel pnlFlakBatteryLkna;
        private System.Windows.Forms.Label label;
        private System.Windows.Forms.PictureBox pbxGameFieldLkna;
        private System.Windows.Forms.TabPage tbpTestGround;
        private System.Windows.Forms.Button btnResetArduino;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnWriteDefault;
        private System.Windows.Forms.TextBox txbWriteCustom;
        private System.Windows.Forms.Label lblSent;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnRead;
        private System.Windows.Forms.Label lblReturned;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnWrite;
        private System.Windows.Forms.TabPage tbpSerCom;
        private System.Windows.Forms.GroupBox gbxConnectionDkal;
        private System.Windows.Forms.Button btnAboutDkal;
        private System.Windows.Forms.Button btClearInOutBuffer;
        private System.Windows.Forms.CheckBox cbxNewLine;
        private System.Windows.Forms.CheckBox cbxCarriageReturn;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.CheckBox cbSelectIfDangerShieldIsUsed;
        private System.Windows.Forms.Label lblArduinoConnectionSettingsHelpDkal;
        private System.Windows.Forms.Button btnScanPortsDkal;
        private System.Windows.Forms.ComboBox cbbSerialPortsDkal;
        private System.Windows.Forms.ComboBox cbbBaudRateDkal;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Button btnSerialPortOpenDkal;
        private System.Windows.Forms.GroupBox gbxLoggingDkal;
        private System.Windows.Forms.RichTextBox rtbLogging;
        private System.Windows.Forms.TabPage tbpStartUpScreen;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnStartApplication;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TabControl tbcMain;
        private System.Windows.Forms.Button btnPlayerNameLkna;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ToolStripMenuItem msiScaReleaseNotes;
        private System.Windows.Forms.ToolStripMenuItem locationToolStripMenuItem;
        private System.Windows.Forms.RadioButton rbnKeyFromKeyBoard;
        private System.Windows.Forms.RadioButton rbnKeyFormArduino;
    }
}