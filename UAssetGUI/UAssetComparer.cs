using System;
using System.IO;
using System.Windows.Forms;
using Newtonsoft.Json;
using UAssetAPI;
using UAssetAPI.UnrealTypes;
using UAssetAPI.Unversioned;

namespace UAssetComparer
{
    public partial class MainForm : Form
    {
        private TextBox txtFile1;
        private TextBox txtFile2;
        private Button btnBrowse1;
        private Button btnBrowse2;
        private Button btnCompare;
        private TextBox txtResult;
        private ComboBox comboVersion;
        private Label lblFile1;
        private Label lblFile2;
        private Label lblVersion;

        private string file1Path = "";
        private string file2Path = "";
        private EngineVersion selectedVersion = EngineVersion.VER_UE4_27;

        public MainForm()
        {
            InitializeComponent();
            InitializeUI();
        }

        private void InitializeComponent()
        {
            this.Text = "UAsset Comparer";
            this.Size = new System.Drawing.Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void InitializeUI()
        {
            // Label for File 1
            lblFile1 = new Label
            {
                Text = "File 1:",
                Location = new System.Drawing.Point(20, 20),
                Size = new System.Drawing.Size(60, 20)
            };
            this.Controls.Add(lblFile1);

            // TextBox for File 1
            txtFile1 = new TextBox
            {
                Location = new System.Drawing.Point(80, 20),
                Size = new System.Drawing.Size(500, 20),
                ReadOnly = true
            };
            this.Controls.Add(txtFile1);

            // Browse Button for File 1
            btnBrowse1 = new Button
            {
                Text = "Browse",
                Location = new System.Drawing.Point(590, 18),
                Size = new System.Drawing.Size(80, 25)
            };
            btnBrowse1.Click += BtnBrowse1_Click;
            this.Controls.Add(btnBrowse1);

            // Label for File 2
            lblFile2 = new Label
            {
                Text = "File 2:",
                Location = new System.Drawing.Point(20, 60),
                Size = new System.Drawing.Size(60, 20)
            };
            this.Controls.Add(lblFile2);

            // TextBox for File 2
            txtFile2 = new TextBox
            {
                Location = new System.Drawing.Point(80, 60),
                Size = new System.Drawing.Size(500, 20),
                ReadOnly = true
            };
            this.Controls.Add(txtFile2);

            // Browse Button for File 2
            btnBrowse2 = new Button
            {
                Text = "Browse",
                Location = new System.Drawing.Point(590, 58),
                Size = new System.Drawing.Size(80, 25)
            };
            btnBrowse2.Click += BtnBrowse2_Click;
            this.Controls.Add(btnBrowse2);

            // Label for Version
            lblVersion = new Label
            {
                Text = "UE Version:",
                Location = new System.Drawing.Point(20, 100),
                Size = new System.Drawing.Size(80, 20)
            };
            this.Controls.Add(lblVersion);

            // ComboBox for Version Selection
            comboVersion = new ComboBox
            {
                Location = new System.Drawing.Point(100, 100),
                Size = new System.Drawing.Size(150, 20),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            comboVersion.Items.AddRange(new object[]
            {
                "UE 4.27",
                "UE 5.0",
                "UE 5.1",
                "UE 5.2",
                "UE 5.3"
            });
            comboVersion.SelectedIndex = 0;
            comboVersion.SelectedIndexChanged += ComboVersion_SelectedIndexChanged;
            this.Controls.Add(comboVersion);

            // Compare Button
            btnCompare = new Button
            {
                Text = "Compare",
                Location = new System.Drawing.Point(350, 98),
                Size = new System.Drawing.Size(100, 30)
            };
            btnCompare.Click += BtnCompare_Click;
            this.Controls.Add(btnCompare);

            // Result TextBox
            txtResult = new TextBox
            {
                Location = new System.Drawing.Point(20, 140),
                Size = new System.Drawing.Size(750, 400),
                Multiline = true,
                ScrollBars = ScrollBars.Both,
                ReadOnly = true,
                Font = new System.Drawing.Font("Consolas", 9)
            };
            this.Controls.Add(txtResult);
        }

        private void BtnBrowse1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "UAsset Files (*.uasset)|*.uasset|All Files (*.*)|*.*";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    file1Path = dialog.FileName;
                    txtFile1.Text = file1Path;
                }
            }
        }

        private void BtnBrowse2_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "UAsset Files (*.uasset)|*.uasset|All Files (*.*)|*.*";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    file2Path = dialog.FileName;
                    txtFile2.Text = file2Path;
                }
            }
        }

        private void ComboVersion_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboVersion.SelectedIndex)
            {
                case 0: selectedVersion = EngineVersion.VER_UE4_27; break;
                case 1: selectedVersion = EngineVersion.VER_UE5_0; break;
                case 2: selectedVersion = EngineVersion.VER_UE5_1; break;
                case 3: selectedVersion = EngineVersion.VER_UE5_2; break;
                case 4: selectedVersion = EngineVersion.VER_UE5_3; break;
            }
        }

        private void BtnCompare_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(file1Path) || string.IsNullOrEmpty(file2Path))
            {
                MessageBox.Show("Please select both files!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                txtResult.Text = "Comparing files...\r\n";
                Application.DoEvents();

                // Load first file
                UAsset asset1 = new UAsset(file1Path, selectedVersion);
                string json1 = asset1.SerializeJson();

                // Load second file
                UAsset asset2 = new UAsset(file2Path, selectedVersion);
                string json2 = asset2.SerializeJson();

                // Compare JSONs
                var differences = CompareJsonObjects(json1, json2);

                // Display results
                txtResult.Text = JsonConvert.SerializeObject(differences, Formatting.Indented);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}\r\n\r\n{ex.StackTrace}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private object CompareJsonObjects(string json1, string json2)
        {
            var obj1 = JsonConvert.DeserializeObject<dynamic>(json1);
            var obj2 = JsonConvert.DeserializeObject<dynamic>(json2);

            var differences = new
            {
                Message = "Comparison Complete",
                File1 = file1Path,
                File2 = file2Path,
                File1_JSON = obj1,
                File2_JSON = obj2,
                Note = "Check the JSON structures above to see the differences"
            };

            return differences;
        }
    }

    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}