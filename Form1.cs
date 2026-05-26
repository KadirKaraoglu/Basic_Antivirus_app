using System;
using System.IO;
using System.Security.Cryptography;
using System.Windows.Forms;
using Microsoft.Win32;

namespace Basic_Antivirus_app
{
    public partial class Form1 : Form
    {
        // The folder path selected by the user for scanning
        private string selectedDirectory = string.Empty;

        // Sample Hash value for malware simulation (Blacklist)
        // YOU WILL CHANGE THIS (Explained how to do it below)
        private readonly string dummyMalwareHash = "9F86D081884C7D659A2FEAA0C55AD015A3BF4F1B2B0B822CD15D6C15B0F00A08";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // You can leave it empty, added just to prevent errors.
        }

        // Folder selection button click event
        private void btnSelectFolder_Click(object sender, EventArgs e)
        {
            SelectFolder();
        }

        // Scan start button click event
        private void btnScan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedDirectory))
            {
                MessageBox.Show("Please select a folder first!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lstResults.Items.Clear(); // Clear previous results

            // Stage 1: Registry Scan
            lstResults.Items.Add(">>> Checking Registry startup items...");
            CheckRegistryStartup();

            // Stage 2: File Scan
            lstResults.Items.Add($">>> File scan starting: {selectedDirectory}");
            ScanDirectory(selectedDirectory);

            lstResults.Items.Add(">>> Scans completed.");
        }

        // Function to open the folder selection dialog
        private void SelectFolder()
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                fbd.Description = "Select the folder to scan";

                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    selectedDirectory = fbd.SelectedPath;
                    txtSelectedPath.Text = selectedDirectory; // Show the selected path on the screen
                }
            }
        }

        // Function to scan all files in the specified folder
        private void ScanDirectory(string path)
        {
            try
            {
                // Get paths of all files including subfolders (SearchOption.AllDirectories)
                string[] files = Directory.GetFiles(path, "*.*", SearchOption.AllDirectories);

                foreach (string file in files)
                {
                    string fileHash = CalculateSHA256(file);

                    // Is the calculated Hash the same as the Hash in our database (blacklist)?
                    if (fileHash == dummyMalwareHash)
                    {
                        lstResults.Items.Add($"[DANGER] Malicious file found: {file}");
                    }
                    else
                    {
                        lstResults.Items.Add($"[SAFE] {Path.GetFileName(file)}");
                    }
                }
            }
            catch (UnauthorizedAccessException)
            {
                // Catch the error to prevent crashing if there is no access permission to system folders
                lstResults.Items.Add($"[ERROR] Access denied: {path}");
            }
            catch (Exception ex)
            {
                lstResults.Items.Add($"[ERROR] Unexpected error: {ex.Message}");
            }
        }

        // Function to calculate the digital fingerprint (SHA256 Hash) of a file
        private string CalculateSHA256(string filePath)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                try
                {
                    // Open the file for reading (FileStream)
                    using (FileStream fileStream = File.OpenRead(filePath))
                    {
                        byte[] hashBytes = sha256.ComputeHash(fileStream);
                        // Convert the byte array to a readable text (Remove dashes and make uppercase)
                        return BitConverter.ToString(hashBytes).Replace("-", "").ToUpperInvariant();
                    }
                }
                catch
                {
                    // Throws an error if the file is currently being used by another program
                    return "HASH_COULD_NOT_BE_CALCULATED";
                }
            }
        }

        // Function to read Windows Startup records (Regedit)
        private void CheckRegistryStartup()
        {
            try
            {
                // Open the path HKEY_CURRENT_USER\SOFTWARE\Microsoft\Windows\CurrentVersion\Run
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", false))
                {
                    if (key != null)
                    {
                        string[] valueNames = key.GetValueNames(); // Get the program names there
                        foreach (string name in valueNames)
                        {
                            string programPath = key.GetValue(name).ToString();
                            lstResults.Items.Add($"[INFO] Startup Program: {name} -> {programPath}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lstResults.Items.Add($"[ERROR] Registry could not be read: {ex.Message}");
            }
        }

        private void btnScan_Click_1(object sender, EventArgs e)
        {

        }
    }
}