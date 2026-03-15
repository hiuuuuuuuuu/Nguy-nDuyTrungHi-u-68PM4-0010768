using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLySinhVien
{
    public partial class DangNhap : Form
    {
        public DangNhap()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            textBox2.UseSystemPasswordChar = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(textBox1.Text == "hieundt" && textBox2.Text == "0010768" )
            {
                if (radioButton1.Checked)
                {
                    SinhVien sv = new SinhVien();
                    sv.Show();
                    this.Hide();
                }
                else if (radioButton2.Checked)
                {
                    LopHoc lh = new LopHoc();
                    lh.Show();
                    this.Hide();
                }
            }
            else
            {
                MessageBox.Show(" Nhập đúng User/Pass ở góc dưới bên phải !");
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void DangNhap_Load(object sender, EventArgs e)
        {

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
