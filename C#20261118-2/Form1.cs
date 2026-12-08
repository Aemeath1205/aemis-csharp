using C_20261118_2.Properties;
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


using C_20261118_2.Properties;

namespace C_20261118_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        
        

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ChildForm chilfrm = new ChildForm();
            chilfrm.MdiParent = this;
            chilfrm.Show();
        }

        private void toolStripMenuItem9_Click(object sender, EventArgs e)
        {
            ChildForm activeChild = ActiveMdiChild as ChildForm;
            DialogResult dr;
            if (activeChild != null)
            {
                dr = MessageBox.Show("是否保存修改信息？", "保存", MessageBoxButtons.YesNoCancel);
                {
                    if (dr == DialogResult.Yes)
                    {
                        activeChild.SaveFile();
                        MessageBox.Show("已保存成功！");
                        //this.Close();
                        activeChild.Close();
                    }
                }
            }
        }

        private void menuStrip2_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileVertical);
        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.Cascade);
        }

        private void toolStripMenuItem6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void toolStripMenuItem7_Click(object sender, EventArgs e)
        {
            foreach (Form childForm in MdiChildren)
            {
                childForm.Close();
            }
        }

        private void toolStripMenuItem8_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog2 = new OpenFileDialog();
            openFileDialog2.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            openFileDialog2.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            if (openFileDialog2.ShowDialog() == DialogResult.OK)
            {
                ChildForm newMDIChild = new ChildForm();
                newMDIChild.MdiParent = this;
                newMDIChild.FileName = openFileDialog2.FileName;
                newMDIChild.Text = Path.GetFileName(openFileDialog2.FileName);
                newMDIChild.LoadFile(openFileDialog2.FileName);
                newMDIChild.Show();
            }
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            Sub_Frm1 sf1 = new Sub_Frm1();
            sf1.MdiParent = this;
            sf1.Show();
        }
    }
}
