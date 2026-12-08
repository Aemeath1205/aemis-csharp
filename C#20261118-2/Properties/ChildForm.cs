using System;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace C_20261118_2.Properties
{
    public partial class ChildForm : Form
    {
        public string FileName { get; set; }
        private RichTextBox richTextBox;

        public ChildForm()
        {
            InitializeComponent();
            richTextBox = new RichTextBox();
            richTextBox.Dock = DockStyle.Fill;
            this.Controls.Add(richTextBox);
            this.Text = "未命名 - 文本编辑器";
        }

        public void LoadFile(string filePath)
        {
            richTextBox.Text = File.ReadAllText(filePath, Encoding.UTF8);
        }

        public void SaveFile()
        {
            if (!string.IsNullOrEmpty(FileName))
            {
                File.WriteAllText(FileName, richTextBox.Text);
            }
            else
            {
                SaveAs();
            }
        }
        public void SaveAs()
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                FileName = saveFileDialog.FileName;
                this.Text = Path.GetFileName(FileName);
                File.WriteAllText(FileName, richTextBox.Text);
            }
        }

        private void ChildForm_Load(object sender, EventArgs e)
        {

        }
    }
}
