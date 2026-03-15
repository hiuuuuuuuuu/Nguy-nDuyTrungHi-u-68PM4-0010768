using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLySinhVien
{
    public partial class LopHoc : Form
    {
        SqlConnection conn = new SqlConnection("Server=MSI;Database=QuanLySinhVien;Trusted_Connection=True;");
        void LoadLopHoc()
        {
            if (conn.State == ConnectionState.Closed)
                conn.Open();

            string sql = "SELECT * FROM LopHoc";
            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;

            conn.Close();
        }
        private void LopHoc_Load(object sender, EventArgs e)
        {
            LoadLopHoc();
        }
        public LopHoc()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult ThongBao = MessageBox.Show(
                "Xác nhận thoát !",
                "Xác nhận",
            MessageBoxButtons.YesNo
            );
            if (ThongBao == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
