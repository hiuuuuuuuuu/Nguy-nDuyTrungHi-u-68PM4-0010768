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
        void LoadComboNganh()
        {
            if (conn.State == ConnectionState.Closed)
                conn.Open();

            string sql = "SELECT MaNganh, TenNganh FROM NganhHoc";
            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            ComboNganh.DataSource = dt;
            ComboNganh.DisplayMember = "TenNganh";
            ComboNganh.ValueMember = "MaNganh";

            conn.Close();
        }
        void ClearForm()
        {
            textBox2.Clear();
            textBox1.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            ComboNganh.SelectedIndex = -1;
        }
        private void LopHoc_Load(object sender, EventArgs e)
        {
            LoadLopHoc();
            LoadComboNganh();
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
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

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox2.Text == "" || textBox1.Text == "" || ComboNganh.Text == "")
            {
                MessageBox.Show("Nhập đầy đủ thông tin");
                return;
            }
            if (conn.State == ConnectionState.Closed)
                conn.Open();
            string sql = "INSERT INTO LopHoc VALUES(@MaLop , @TenLop , @NganhHoc , @SoLuongSinhVien , @Khoa , @GiaoVienChuNhiem)";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaLop", textBox2.Text);
            cmd.Parameters.AddWithValue("@TenLop", textBox1.Text);
            cmd.Parameters.AddWithValue("@NganhHoc", ComboNganh.Text);
            cmd.Parameters.AddWithValue("@SoLuongSinhVien", textBox3.Text);
            cmd.Parameters.AddWithValue("@Khoa", textBox4.Text);
            cmd.Parameters.AddWithValue("@GiaoVienChuNhiem", textBox5.Text);
            cmd.ExecuteNonQuery();
            conn.Close();
            LoadLopHoc();
            ClearForm();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (conn.State == ConnectionState.Closed)
                conn.Open();
            string sql = "SELECT * FROM LopHoc WHERE 1=1";
            if (textBox2.Text != "")
                sql += " AND MaLop LIKE N'%" + textBox2.Text + "%'";
            if (textBox1.Text != "")
                sql += " AND TenLop LIKE N'%" + textBox1.Text + "%'";
            if (ComboNganh.Text != "")
                sql += " AND NganhHoc LIKE N'%" + ComboNganh.Text + "%'";
            if (textBox3.Text != "")
                sql += " AND CONVERT(NVARCHAR, SoLuongSinhVien) LIKE N'%" + textBox3.Text + "%'";
            if (textBox4.Text != "")
                sql += " AND Khoa LIKE N'%" + textBox4.Text + "%'";
            if (textBox5.Text != "")
                sql += " AND GiaoVienChuNhiem LIKE N'%" + textBox5.Text + "%'";
            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            conn.Close();
            ClearForm();
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            textBox2.Text = dataGridView1.Rows[e.RowIndex].Cells["MaLop"].Value.ToString();
            textBox1.Text = dataGridView1.Rows[e.RowIndex].Cells["TenLop"].Value.ToString();
            ComboNganh.Text = dataGridView1.Rows[e.RowIndex].Cells["NganhHoc"].Value.ToString();
            textBox3.Text = dataGridView1.Rows[e.RowIndex].Cells["SoLuongSinhVien"].Value.ToString();
            textBox4.Text = dataGridView1.Rows[e.RowIndex].Cells["Khoa"].Value.ToString();
            textBox5.Text = dataGridView1.Rows[e.RowIndex].Cells["GiaoVienChuNhiem"].Value.ToString();
        }
        private void button4_Click(object sender, EventArgs e)
        {
            if (conn.State == ConnectionState.Closed)
                conn.Open();

            SqlCommand cmd;

            if (textBox1.Text == "" && textBox3.Text == "" && textBox4.Text == "" && textBox5.Text == "" && ComboNganh.Text == "")
            {
                string sql = "DELETE FROM LopHoc WHERE MaLop=@MaLop";
                cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaLop", textBox2.Text);
            }
            else
            {
                string sql = @"UPDATE LopHoc
                       SET TenLop=@TenLop,
                           NganhHoc=@NganhHoc,
                           SoLuongSinhVien=@SoLuongSinhVien,
                           Khoa=@Khoa,
                           GiaoVienChuNhiem=@GiaoVienChuNhiem
                       WHERE MaLop=@MaLop";

                cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaLop", textBox2.Text);
                cmd.Parameters.AddWithValue("@TenLop", textBox1.Text);
                cmd.Parameters.AddWithValue("@NganhHoc", ComboNganh.Text);
                cmd.Parameters.AddWithValue("@SoLuongSinhVien", textBox3.Text);
                cmd.Parameters.AddWithValue("@Khoa", textBox4.Text);
                cmd.Parameters.AddWithValue("@GiaoVienChuNhiem", textBox5.Text);
            }

            cmd.ExecuteNonQuery();
            conn.Close();

            LoadLopHoc();
            ClearForm();
        }

        private void đăngXuấtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DangNhap dn = new DangNhap();
            dn.Show();
            this.Hide();
        }

        private void quảnLýSinhViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SinhVien sv = new SinhVien();
            sv.Show();
            this.Hide();
        }

        private void làmMớiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadLopHoc();
            ClearForm();
        }

        private void thốngKêToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void danhSáchSinhViênTừngLớpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (conn.State == ConnectionState.Closed)
                conn.Open();

            string sql = @"
        SELECT 
            sv.MaSV,
            sv.HoTen,
            lh.TenLop AS Lop,
            sv.SoDienThoai,
            sv.NganhHoc,
            sv.GioiTinh
        FROM SinhVien sv
        JOIN LopHoc lh ON sv.Lop = lh.MaLop
        ORDER BY sv.Lop";

            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            DataTable dtMoi = dt.Clone();

            string lopCu = "";

            foreach (DataRow row in dt.Rows)
            {
                string lop = row["Lop"].ToString();

                if (lop != lopCu)
                {
                    DataRow header = dtMoi.NewRow();
                    header["Lop"] = lop;
                    dtMoi.Rows.Add(header);
                    lopCu = lop;
                }

                dtMoi.ImportRow(row);
            }

            dataGridView1.DataSource = dtMoi;

            conn.Close();
        }

        private void danhSáchLớpHọcToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadLopHoc();
        }

        private void ComboNganh_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
    }
}
