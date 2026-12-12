using System.Management;
using Microsoft.Win32;

namespace SerialFinder
{
    public partial class frmMain : Form
    {
        const string REGPATH = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion";
        const string BACKUP_REGPATH = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\SoftwareProtectionPlatform";

        private readonly List<string> errors = new();

        private string DecodeProductKey(byte[] digitalId)
        {
            const int keyOffset = 52;
            const string chars = "BCDFGHJKMPQRTVWXY2346789";

            var data = (byte[])digitalId.Clone();

            var last = 0;
            var key = string.Empty;

            for (var i = 24; i >= 0; i--)
            {
                var current = 0;

                for (var j = 14; j >= 0; j--)
                {
                    current = current * 256;
                    current += data[j + keyOffset];

                    data[j + keyOffset] = (byte)(current / 24);
                    current %= 24;

                    last = current;
                }

                key = chars[current] + key;
            }

            var firstPart = key.Substring(1, last);
            var secondPart = key.Substring(last + 1);

            key = firstPart + "N" + secondPart;

            for (var i = 5; i < key.Length; i += 6)
            {
                key = key.Insert(i, "-");
            }

            return key;
        }

        private static RegistryKey? OpenLocalMachineKey(string path)
        {
            using RegistryKey baseKey = RegistryKey.OpenBaseKey(
                RegistryHive.LocalMachine,
                RegistryView.Registry64);

            return baseKey.OpenSubKey(path);
        }

        private string GetSerialKey()
        {
            try
            {
                using RegistryKey? key = OpenLocalMachineKey(REGPATH);

                if (key == null)
                {
                    errors.Add("Product Key: could not access the registry.");
                    return string.Empty;
                }

                if (key.GetValue("DigitalProductId") is not byte[] digitalId || digitalId.Length < 67)
                {
                    errors.Add("Product Key: DigitalProductId not found.");
                    return string.Empty;
                }

                return DecodeProductKey(digitalId);
            }
            catch (UnauthorizedAccessException)
            {
                errors.Add("Product Key: you do not have permission to read the registry.");
            }
            catch (Exception ex)
            {
                errors.Add($"Product Key: {ex.Message}");
            }

            return string.Empty;
        }

        private string GetBackupSerialKey()
        {
            try
            {
                using RegistryKey? key = OpenLocalMachineKey(BACKUP_REGPATH);

                if (key == null)
                {
                    errors.Add("Backup Key: could not access the registry.");
                    return string.Empty;
                }

                if (key.GetValue("BackupProductKeyDefault") is not string backupKey || string.IsNullOrWhiteSpace(backupKey))
                {
                    errors.Add("Backup Key: BackupProductKeyDefault not found.");
                    return string.Empty;
                }

                return backupKey.Trim();
            }
            catch (UnauthorizedAccessException)
            {
                errors.Add("Backup Key: you do not have permission to read the registry.");
            }
            catch (Exception ex)
            {
                errors.Add($"Backup Key: {ex.Message}");
            }

            return string.Empty;
        }

        private string GetFirmwareSerialKey()
        {
            try
            {
                using var searcher = new ManagementObjectSearcher(
                    "SELECT OA3xOriginalProductKey FROM SoftwareLicensingService");

                foreach (ManagementObject obj in searcher.Get())
                {
                    using (obj)
                    {
                        if (obj["OA3xOriginalProductKey"] is string firmwareKey && !string.IsNullOrWhiteSpace(firmwareKey))
                        {
                            return firmwareKey.Trim();
                        }
                    }
                }

                errors.Add("Firmware Key: no OEM key found in the firmware (BIOS/UEFI).");
            }
            catch (UnauthorizedAccessException)
            {
                errors.Add("Firmware Key: you do not have permission to query WMI.");
            }
            catch (Exception ex)
            {
                errors.Add($"Firmware Key: {ex.Message}");
            }

            return string.Empty;
        }

        private static string GetWindowsEdition()
        {
            var edition = "Unknown";
            var version = string.Empty;

            try
            {
                using var searcher = new ManagementObjectSearcher("SELECT Caption FROM Win32_OperatingSystem");

                foreach (ManagementObject obj in searcher.Get())
                {
                    using (obj)
                    {
                        if (obj["Caption"] is string caption && !string.IsNullOrWhiteSpace(caption))
                        {
                            edition = caption.Trim();
                            break;
                        }
                    }
                }

                using RegistryKey? key = OpenLocalMachineKey(REGPATH);

                if (key?.GetValue("DisplayVersion") is string displayVersion)
                {
                    version = displayVersion;
                }
            }
            catch
            {
                // The edition is only extra info for the .txt file; ignore failures.
            }

            return version.Length > 0 ? $"{edition} ({version})" : edition;
        }

        private static string KeyOrNotFound(string key) => key.Length > 0 ? key : "Not found";

        private string BuildKeysReport()
        {
            var sb = new System.Text.StringBuilder();

            sb.AppendLine("Serial Finder - Windows product keys");
            sb.AppendLine();
            sb.AppendLine($"Date:         {DateTime.Now:yyyy-MM-dd HH:mm}");
            sb.AppendLine($"Computer:     {Environment.MachineName}");
            sb.AppendLine($"Windows:      {GetWindowsEdition()}");
            sb.AppendLine();
            sb.AppendLine($"Product Key:  {KeyOrNotFound(txtbSerial.Text)}");
            sb.AppendLine($"Backup Key:   {KeyOrNotFound(txtbBackupSerial.Text)}");
            sb.AppendLine($"Firmware Key: {KeyOrNotFound(txtbFirmwareSerial.Text)}");

            return sb.ToString();
        }

        public frmMain()
        {
            InitializeComponent();

            txtbSerial.Text = GetSerialKey();
            txtbBackupSerial.Text = GetBackupSerialKey();
            txtbFirmwareSerial.Text = GetFirmwareSerialKey();

            btnCopy.Enabled = txtbSerial.Text.Length > 0;
            btnCopyBackup.Enabled = txtbBackupSerial.Text.Length > 0;
            btnCopyFirmware.Enabled = txtbFirmwareSerial.Text.Length > 0;

            btnExport.Enabled = btnCopy.Enabled || btnCopyBackup.Enabled || btnCopyFirmware.Enabled;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            if (errors.Count > 0)
            {
                MessageBox.Show(this, string.Join(Environment.NewLine, errors), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            if (txtbSerial.Text.Length > 0)
            {
                Clipboard.SetText(txtbSerial.Text);
            }
        }

        private void btnCopyBackup_Click(object sender, EventArgs e)
        {
            if (txtbBackupSerial.Text.Length > 0)
            {
                Clipboard.SetText(txtbBackupSerial.Text);
            }
        }

        private void btnCopyFirmware_Click(object sender, EventArgs e)
        {
            if (txtbFirmwareSerial.Text.Length > 0)
            {
                Clipboard.SetText(txtbFirmwareSerial.Text);
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            using var dialog = new SaveFileDialog
            {
                Title = "Save product keys",
                Filter = "Text files (*.txt)|*.txt",
                FileName = $"SerialFinder_{Environment.MachineName}.txt",
                DefaultExt = "txt",
                AddExtension = true,
                OverwritePrompt = true
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                File.WriteAllText(dialog.FileName, BuildKeysReport(), System.Text.Encoding.UTF8);

                MessageBox.Show(this, $"Keys saved to:{Environment.NewLine}{dialog.FileName}", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Could not save the file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
