using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace C_20261118
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void 打印ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (printDialog1.ShowDialog() != DialogResult.Cancel)
            {
                printDocument1.Print();  //调用系统打印方法
            }
        }

        private void 弹出对话框ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult dr;
            //dr = MessageBox.Show("测试一下消息对话框！", "测试", MessageBoxButtons.YesNoCancel,
            //    MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
            dr = MessageBox.Show("测试一下消息对话框！", "测试", MessageBoxButtons.YesNo,
    MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
            if (dr == DialogResult.Yes)
                MessageBox.Show("你选择的为“是”按钮", "系统提示1");
            if (dr == DialogResult.No)
                MessageBox.Show("你选择的为“否”按钮", "系统提示2");
            if (dr == DialogResult.Cancel)
                MessageBox.Show("你选择的为“取消”按钮", "系统提示3");
            else if ((dr != DialogResult.Yes) && (dr != DialogResult.No) && (dr != DialogResult.Cancel))
                MessageBox.Show("你没有进行任何操作", "系统提示4");
        }

        public class File
        {
            string fileName;
            public File(string fileName)
            {
                this.fileName = fileName;
            }
            public string ReadFile()
            {
                StreamReader sr = new StreamReader(fileName, Encoding.UTF8);
                string result = sr.ReadToEnd();
                sr.Close();
                return result;
            }
            public void WriteFile(string str)
            {
                StreamWriter sw = new StreamWriter(fileName, false, Encoding.UTF8);
                sw.Write(str);
                sw.Close();
            }
        }
        private void 打开文件ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string fName;
            //OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.InitialDirectory = "d:\\";
            //定义此对话框文件过滤类型
            openFileDialog1.Filter = "txt file(*.txt)|*.txt|All files(*.*)|*.*";
            //此对话框缺省过滤类型为第二个
            openFileDialog1.FilterIndex = 2;
            openFileDialog1.RestoreDirectory = true;
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                fName = openFileDialog1.FileName;
                File fileOpen = new File(fName);
                richTextBox1.Text = fileOpen.ReadFile();
                richTextBox1.AppendText("");
            }
        }

        private void 保存文件ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string fName;
            //SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.InitialDirectory = "d:\\";
            //定义此对话框文件过滤类型
            saveFileDialog1.Filter = "文本文件|*.txt|C# 文件|*.cs|所有文件|*.*";
            //此对话框缺省过滤类型为第二个
            saveFileDialog1.FilterIndex = 2;
            saveFileDialog1.RestoreDirectory = true;
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                fName = saveFileDialog1.FileName;
                File fSaveAs = new File(fName);
                fSaveAs.WriteFile(richTextBox1.Text);
            }
        }

        private void 颜色设置ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            colorDialog1.AllowFullOpen = true;
            colorDialog1.FullOpen = true;
            colorDialog1.ShowHelp = true;
            colorDialog1.Color = Color.Black;
            colorDialog1.ShowDialog();
            richTextBox1.SelectionColor = colorDialog1.Color;
        }

        private void 页面设置ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            pageSetupDialog1.Document = printDocument1;
            pageSetupDialog1.ShowDialog();
        }

        private void 打印浏览ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.Document = this.printDocument1; //指定打印文档对象
            printPreviewDialog1.FormBorderStyle = FormBorderStyle.Fixed3D;
            printPreviewDialog1.ShowDialog();
        }

        private void 字体设置ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fontDialog1.Color = richTextBox1.ForeColor;
            fontDialog1.AllowScriptChange = true;
            fontDialog1.ShowColor = true;
            if (fontDialog1.ShowDialog() != DialogResult.Cancel)
            {
                richTextBox1.SelectionFont = fontDialog1.Font;
                richTextBox1.SelectionColor = fontDialog1.Color;
            }
        }

        private void saveFileDialog1_FileOk(object sender, CancelEventArgs e)
        {

        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {

        }

        private void printPreviewDialog1_Load(object sender, EventArgs e)
        {

        }

        private void fontDialog1_Apply(object sender, EventArgs e)
        {

        }
    }
}
