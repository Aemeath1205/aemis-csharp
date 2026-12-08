using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace C_20261120
{
    public delegate void MyDelegate(string str);
    public partial class Form1 : Form
    {
        public static string imgPath = @"C:\1.jpg ";   //本地图片存放路径
        public static event MyDelegate MyEvent;       //事件声明
        List<string> person = new List<string>();     //List集合，存储输入数据
        private bool combosInited = false;            //防止重复初始化下拉框
        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;                  //设计器里没接 Load 事件，这里补上，否则 InitalComboBox() 永远不执行
        }
        private void InitalComboBox()
        {
            if (combosInited) return;
            combosInited = true;
            //设计器里已经加了 红/绿/蓝 三项，占位项要插到最前面，不能 Add 到末尾
            if (!comboBox1.Items.Contains("请选择颜色"))
                comboBox1.Items.Insert(0, "请选择颜色");
            comboBox1.SelectedIndex = 0;
            if (comboBox2.Items.Count > 0)
                comboBox2.SelectedIndex = 0;
        }
        public void ShowTextInfo(string str)
        {
            richTextBox1.Text = str;
        }
        //标签控件文本显示方法
        public void ShowSex(string str)
        {
            label4.Text = str;
        }

        //把当前下拉框选的"颜色 + 字体"应用到 richTextBox1 的全部文本
        private void ApplyStyle()
        {
            string colorName = comboBox1.SelectedItem == null ? "" : comboBox1.SelectedItem.ToString();
            string fontName = comboBox2.SelectedItem == null ? "" : comboBox2.SelectedItem.ToString();

            Color color = Color.Black;
            if (colorName == "红色") color = Color.Red;
            else if (colorName == "绿色") color = Color.Green;
            else if (colorName == "蓝色") color = Color.Blue;

            int saveStart = richTextBox1.SelectionStart;
            int saveLength = richTextBox1.SelectionLength;

            //关键1：不先 SelectAll，SelectionColor / SelectionFont 作用在"空选区"上，等于没改
            richTextBox1.SelectAll();
            richTextBox1.SelectionColor = color;
            if (fontName == "宋体" || fontName == "楷体" || fontName == "黑体")
                richTextBox1.SelectionFont = new Font(fontName, richTextBox1.Font.Size, FontStyle.Regular);

            richTextBox1.SelectionStart = saveStart;
            richTextBox1.SelectionLength = saveLength;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //控件初始化
            InitalComboBox();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = null;
            string sex = null;
            string birth = null;
            string course = null;
            //姓名
            name = textBox1.Text;
            //性别
            if (radioButton1.Checked)
                sex = radioButton1.Text;
            if (radioButton2.Checked)
                sex = radioButton2.Text;
            //出生年月
            birth = dateTimePicker1.Value.Year.ToString() + "年" +
                    dateTimePicker1.Value.Month.ToString() + "月";
            //课程
            if (checkBox1.Checked)
                course += checkBox1.Text + " ";
            if (checkBox2.Checked)
                course += checkBox2.Text + " ";
            if (checkBox3.Checked)
                course += checkBox3.Text;
            //富文本显示
            richTextBox1.Text = "姓名：" + name + "\n" +
                                "性别：" + sex + "\n" +
                                "出生年月：" + birth + "\n" +
                                "课程：" + course + "\n";
            //关键2：给 Text 赋值会把所有格式重置成默认，所以写完必须重新套一遍
            ApplyStyle();
            //列表控件显示
            listBox1.Items.Add(name);
            //输入信息加入List
            person.Add(name + "," + sex + "," + birth);
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            //MessageBox.Show(dateTimePicker1.Value.ToString("yyyy/MM/dd"));
        }



        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null) return;
            string str = listBox1.SelectedItem.ToString();
            for (int i = 0; i < person.Count; i++)
            {
                if (person[i].Contains(str))
                    label4.Text = person[i];   //任务书图2-5：显示在列表下方那个标签，不是“性别”标签
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            //换了颜色，立刻重刷一遍全文
            ApplyStyle();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            //换了字体，立刻重刷一遍全文
            //注意：这里改成按名字匹配。原来用 SelectedIndex，与设计器里的项顺序差一位，选"楷体"实际套的是"宋体"
            ApplyStyle();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
