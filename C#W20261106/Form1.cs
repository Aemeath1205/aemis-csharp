using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace C_W20261106
{
    public partial class Form1 : Form
    {
        

        public long numtime = 0;
        private void timer1_Tick(object sender, EventArgs e)
        {
            numtime++;
            //AddStr(numtime.ToString());

        }
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        //private void textBox1_TextChanged(object sender, EventArgs e)
        //{

        //}

        //private void textBox2_TextChanged(object sender, EventArgs e)
        //{

        //}

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private Timer timer1;

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            textBox3.Text = timer1.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            timer1.Stop();

        }

        private void timer3_Tick(object sender, EventArgs e)
        {

        }
        //delegate void AddDg(string str);
        //private void AddStr(string str)
        //{
        //    if (textBox_time.InvokeRequired)
        //    {
        //        AddDg dg = new AddDg(AddStr);
        //        textBox_time.Invoke(dg, str);
        //    }
        //    else
        //    {
        //        textBox_time.Text = str;
        //    }
        //}
        private void timer2_Tick(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {
        }

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            //int val = int.Parse(textBox6.);

        }

        private void button8_Click(object sender, EventArgs e)
        {
            Form2 frm = new Form2();
            frm.Show();
        }
    }
}
