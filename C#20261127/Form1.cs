using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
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

namespace C_20261127
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (File.Exists(@"C:\File\2.txt"))
            {
                FileStream fs = new FileStream(@"C:\File\2.txt", FileMode.Open, FileAccess.Read);
                StreamReader sr = new StreamReader(fs);
                sr.BaseStream.Seek(0, SeekOrigin.Begin);
                richTextBox1.Text = "";
                string strline = sr.ReadLine();
                while (strline != null)
                {
                    richTextBox1.Text += strline + "\n";
                    strline = sr.ReadLine();
                }
                sr.Close();
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            FileStream fs = File.OpenRead(@"C:\File\1.txt");
            BinaryReader br = new BinaryReader(fs);
            int index = 0;
            richTextBox1.Text = null;
            do
            {
                try
                {
                    index = br.ReadByte();        //读入一个字节
                    richTextBox1.Text += index.ToString() + "\n";
                }
                catch
                {
                    break;                        //读取出现异常跳出循环
                }
            } while (true);
            br.Close();
            fs.Close();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            //byte[] bytes = { 72, 66, 67, 68, 69, 70, 71, 72 };
            string str = "Hello";
            FileStream fs = new FileStream(@"C:\File\1.txt", FileMode.OpenOrCreate, FileAccess.Write);
            BinaryWriter bw = new BinaryWriter(fs);
            //foreach (byte bnext in bytes)
            //{
            //    bw.Write(bnext);  //每次写入一个字节
            //}
            bw.Write(str);
            bw.Close();
            fs.Close();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            FileStream fs = new FileStream(@"C:\File\2.txt", FileMode.OpenOrCreate, FileAccess.Write);
            StreamWriter sw = new StreamWriter(fs);
            sw.Flush();
            sw.BaseStream.Seek(0, SeekOrigin.Begin); //从文件开头写入
            sw.Write(richTextBox1.Text);             //把richTextBox1中的内容写入文件
            sw.Flush();
            sw.Close();

        }
    }
}
