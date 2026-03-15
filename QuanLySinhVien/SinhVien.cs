using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace QuanLySinhVien
{
    public partial class SinhVien : Form
    {
        SqlConnection conn = new SqlConnection("Server=MSI;Database=QuanLySinhVien;Trusted_Connection=True;");
        void LoadSinhVien()
        {
            conn.Open();

            string query = "SELECT * FROM SinhVien";

            SqlDataAdapter da = new SqlDataAdapter(query, conn);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dataGridView1.DataSource = dt;

            conn.Close();
        }
        void ClearForm()
        {
            textBox2.Clear();
            textBox1.Clear();
            textBox3.Clear();
            textBox4.Clear();

            comboBox1.SelectedIndex = -1;

            checkBox1.Checked = false;
            checkBox2.Checked = false;
        }
        public SinhVien()
        {
            InitializeComponent();
        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void SinhVien_Load(object sender, EventArgs e)
        {
            LoadSinhVien();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (conn.State == ConnectionState.Closed)
                conn.Open();

            string sql = "INSERT INTO SinhVien VALUES (@MaSV,@HoTen,@Lop,@SoDienThoai,@NganhHoc,@GioiTinh)";

            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@MaSV", textBox2.Text);
            cmd.Parameters.AddWithValue("@HoTen", textBox1.Text);
            cmd.Parameters.AddWithValue("@Lop", textBox3.Text);
            cmd.Parameters.AddWithValue("@SoDienThoai", textBox4.Text);
            cmd.Parameters.AddWithValue("@NganhHoc", comboBox1.Text);

            string gioitinh = "";
            if (checkBox1.Checked)
                gioitinh = "Nam";
            else if (checkBox2.Checked)
                gioitinh = "Nữ";
            cmd.Parameters.AddWithValue("@GioiTinh", gioitinh);
            cmd.ExecuteNonQuery();
            conn.Close();
            LoadSinhVien();
            ClearForm();
        }

        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (conn.State == ConnectionState.Closed)
                conn.Open();

            string sql = "SELECT * FROM SinhVien WHERE 1=1";

            if (textBox2.Text != "")
                sql += " AND MaSV LIKE N'%" + textBox2.Text + "%'";

            if (textBox1.Text != "")
                sql += " AND HoTen LIKE N'%" + textBox1.Text + "%'";

            if (textBox3.Text != "")
                sql += " AND Lop LIKE N'%" + textBox3.Text + "%'";

            if (textBox4.Text != "")
                sql += " AND SoDienThoai LIKE N'%" + textBox4.Text + "%'";

            SqlDataAdapter da = new SqlDataAdapter(sql, conn);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dataGridView1.DataSource = dt;

            conn.Close();
            //LoadSinhVien();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            DialogResult ThongBao = MessageBox.Show(
                "Xác nhận thoát !", 
                "Xác nhận",
            MessageBoxButtons.YesNo
            );
            if(ThongBao == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            textBox2.Text = dataGridView1.Rows[e.RowIndex].Cells["MaSV"].Value.ToString();
            textBox1.Text = dataGridView1.Rows[e.RowIndex].Cells["HoTen"].Value.ToString();
            textBox3.Text = dataGridView1.Rows[e.RowIndex].Cells["Lop"].Value.ToString();
            textBox4.Text = dataGridView1.Rows[e.RowIndex].Cells["SoDienThoai"].Value.ToString();
            comboBox1.Text = dataGridView1.Rows[e.RowIndex].Cells["NganhHoc"].Value.ToString();
            string gt = dataGridView1.Rows[e.RowIndex].Cells["GioiTinh"].Value.ToString();
            if (gt == "Nam")
                checkBox1.Checked = true;
            else
                checkBox2.Checked = true;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
