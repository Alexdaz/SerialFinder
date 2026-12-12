namespace SerialFinder
{
    partial class frmMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            btnCopy = new Button();
            lblSerial = new Label();
            txtbSerial = new TextBox();
            btnCopyBackup = new Button();
            lblBackupSerial = new Label();
            txtbBackupSerial = new TextBox();
            btnCopyFirmware = new Button();
            lblFirmwareSerial = new Label();
            txtbFirmwareSerial = new TextBox();
            btnExport = new Button();
            SuspendLayout();
            // 
            // lblSerial
            // 
            lblSerial.AutoSize = true;
            lblSerial.Location = new Point(12, 15);
            lblSerial.Name = "lblSerial";
            lblSerial.Size = new Size(91, 20);
            lblSerial.TabIndex = 0;
            lblSerial.Text = "Product Key:";
            // 
            // txtbSerial
            // 
            txtbSerial.Location = new Point(116, 12);
            txtbSerial.Name = "txtbSerial";
            txtbSerial.PlaceholderText = "Not found";
            txtbSerial.ReadOnly = true;
            txtbSerial.Size = new Size(275, 27);
            txtbSerial.TabIndex = 1;
            // 
            // btnCopy
            // 
            btnCopy.Location = new Point(397, 11);
            btnCopy.Name = "btnCopy";
            btnCopy.Size = new Size(79, 29);
            btnCopy.TabIndex = 2;
            btnCopy.Text = "Copy";
            btnCopy.UseVisualStyleBackColor = true;
            btnCopy.Click += btnCopy_Click;
            // 
            // lblBackupSerial
            // 
            lblBackupSerial.AutoSize = true;
            lblBackupSerial.Location = new Point(12, 52);
            lblBackupSerial.Name = "lblBackupSerial";
            lblBackupSerial.Size = new Size(88, 20);
            lblBackupSerial.TabIndex = 3;
            lblBackupSerial.Text = "Backup Key:";
            // 
            // txtbBackupSerial
            // 
            txtbBackupSerial.Location = new Point(116, 49);
            txtbBackupSerial.Name = "txtbBackupSerial";
            txtbBackupSerial.PlaceholderText = "Not found";
            txtbBackupSerial.ReadOnly = true;
            txtbBackupSerial.Size = new Size(275, 27);
            txtbBackupSerial.TabIndex = 4;
            // 
            // btnCopyBackup
            // 
            btnCopyBackup.Location = new Point(397, 48);
            btnCopyBackup.Name = "btnCopyBackup";
            btnCopyBackup.Size = new Size(79, 29);
            btnCopyBackup.TabIndex = 5;
            btnCopyBackup.Text = "Copy";
            btnCopyBackup.UseVisualStyleBackColor = true;
            btnCopyBackup.Click += btnCopyBackup_Click;
            // 
            // lblFirmwareSerial
            // 
            lblFirmwareSerial.AutoSize = true;
            lblFirmwareSerial.Location = new Point(12, 89);
            lblFirmwareSerial.Name = "lblFirmwareSerial";
            lblFirmwareSerial.Size = new Size(98, 20);
            lblFirmwareSerial.TabIndex = 6;
            lblFirmwareSerial.Text = "Firmware Key:";
            // 
            // txtbFirmwareSerial
            // 
            txtbFirmwareSerial.Location = new Point(116, 86);
            txtbFirmwareSerial.Name = "txtbFirmwareSerial";
            txtbFirmwareSerial.PlaceholderText = "Not found";
            txtbFirmwareSerial.ReadOnly = true;
            txtbFirmwareSerial.Size = new Size(275, 27);
            txtbFirmwareSerial.TabIndex = 7;
            // 
            // btnCopyFirmware
            // 
            btnCopyFirmware.Location = new Point(397, 85);
            btnCopyFirmware.Name = "btnCopyFirmware";
            btnCopyFirmware.Size = new Size(79, 29);
            btnCopyFirmware.TabIndex = 8;
            btnCopyFirmware.Text = "Copy";
            btnCopyFirmware.UseVisualStyleBackColor = true;
            btnCopyFirmware.Click += btnCopyFirmware_Click;
            // 
            // btnExport
            // 
            btnExport.Location = new Point(12, 122);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(464, 29);
            btnExport.TabIndex = 9;
            btnExport.Text = "Export Keys";
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Click += btnExport_Click;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(488, 163);
            Controls.Add(btnExport);
            Controls.Add(btnCopyFirmware);
            Controls.Add(txtbFirmwareSerial);
            Controls.Add(lblFirmwareSerial);
            Controls.Add(btnCopyBackup);
            Controls.Add(txtbBackupSerial);
            Controls.Add(lblBackupSerial);
            Controls.Add(btnCopy);
            Controls.Add(txtbSerial);
            Controls.Add(lblSerial);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Serial Finder";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCopy;
        private Label lblSerial;
        private TextBox txtbSerial;
        private Button btnCopyBackup;
        private Label lblBackupSerial;
        private TextBox txtbBackupSerial;
        private Button btnCopyFirmware;
        private Label lblFirmwareSerial;
        private TextBox txtbFirmwareSerial;
        private Button btnExport;
    }
}
