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
        void LoadComboNganh()
        {
            if (conn.State == ConnectionState.Closed)
                conn.Open();

            string sql = "SELECT MaNganh, TenNganh FROM NganhHoc";
            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            comboBox1.DataSource = dt;
            comboBox1.DisplayMember = "TenNganh";
            comboBox1.ValueMember = "MaNganh";

            conn.Close();
        }
        void LoadComboLopTheoNganh(string tenNganh)
        {
            if (conn.State == ConnectionState.Closed)
                conn.Open();

            string sql = "SELECT MaLop, TenLop FROM LopHoc WHERE NganhHoc = @nganh";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@nganh", tenNganh);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            comboBoxLop.DataSource = dt;
            comboBoxLop.DisplayMember = "TenLop";
            comboBoxLop.ValueMember = "MaLop";

            conn.Close();
        }
        void LoadSinhVien()
        {
            if (conn.State == ConnectionState.Closed)
                conn.Open();

            string sql = @"
        SELECT 
            sv.MaSV,
            sv.HoTen,
            lh.TenLop AS Lop,   -- hiển thị tên lớp
            sv.SoDienThoai,
            sv.NganhHoc,
            sv.GioiTinh
        FROM SinhVien sv
        JOIN LopHoc lh ON sv.Lop = lh.MaLop";

            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;

            conn.Close();
        }
        void ClearForm()
        {
            textBox2.Clear();
            textBox1.Clear();
            comboBoxLop.SelectedIndex = -1;
            textBox4.Clear();
            comboBox1.SelectedIndex = -1;
            checkBox1.Checked = false;
            checkBox2.Checked = false;
        }
        void ThongKeTheoNganh()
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
        ORDER BY sv.NganhHoc";

            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            DataTable dtMoi = dt.Clone();

            string nganhCu = "";

            foreach (DataRow row in dt.Rows)
            {
                string nganh = row["NganhHoc"].ToString();

                if (nganh != nganhCu)
                {
                    DataRow header = dtMoi.NewRow();
                    header["NganhHoc"] = nganh;
                    dtMoi.Rows.Add(header);
                    nganhCu = nganh;
                }
                dtMoi.ImportRow(row);
            }

            dataGridView1.DataSource = dtMoi;
            conn.Close();
        }
        void ThongKeTheoLop()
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
            LoadComboNganh();
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox2.Text == "" ||
                textBox1.Text == "" ||
                comboBox1.Text == "" ||
                comboBoxLop.SelectedIndex == -1 ||
                textBox4.Text == "" ||
                (!checkBox1.Checked && !checkBox2.Checked))
            {
                MessageBox.Show("Nhập đầy đủ thông tin sinh viên");
                return;
            }
            if (conn.State == ConnectionState.Closed)
                conn.Open();
            string sql = "INSERT INTO SinhVien VALUES (@MaSV,@HoTen,@Lop,@SoDienThoai,@NganhHoc,@GioiTinh)";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaSV", textBox2.Text);
            cmd.Parameters.AddWithValue("@HoTen", textBox1.Text);
            cmd.Parameters.AddWithValue("@Lop", comboBoxLop.SelectedValue);
            cmd.Parameters.AddWithValue("@SoDienThoai", textBox4.Text);
            cmd.Parameters.AddWithValue("@NganhHoc", comboBox1.Text);
            string gioitinh = checkBox1.Checked ? "Nam" : "Nữ";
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
    WHERE 1=1";

            if (textBox2.Text != "")
                sql += " AND sv.MaSV LIKE N'%" + textBox2.Text + "%'";

            if (textBox1.Text != "")
                sql += " AND sv.HoTen LIKE N'%" + textBox1.Text + "%'";

            if (comboBoxLop.SelectedIndex != -1)
                sql += " AND sv.Lop = N'" + comboBoxLop.SelectedValue + "'";

            if (comboBox1.Text != "")
                sql += " AND sv.NganhHoc = N'" + comboBox1.Text + "'"; // ✅ THÊM DÒNG NÀY

            if (textBox4.Text != "")
                sql += " AND sv.SoDienThoai LIKE N'%" + textBox4.Text + "%'";

            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;

            conn.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (conn.State == ConnectionState.Closed)
                conn.Open();
            SqlCommand cmd;
            if (textBox1.Text == "" && comboBoxLop.Text == "" && textBox4.Text == "" && comboBox1.Text == "")
            {
                string sql = "DELETE FROM SinhVien WHERE MaSV=@MaSV";
                cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaSV", textBox2.Text);
            }
            else
            {
                string sql = @"UPDATE SinhVien
                       SET HoTen=@HoTen,
                           Lop=@Lop,
                           SoDienThoai=@SoDienThoai,
                           NganhHoc=@NganhHoc,
                           GioiTinh=@GioiTinh
                       WHERE MaSV=@MaSV";
                cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaSV", textBox2.Text);
                cmd.Parameters.AddWithValue("@HoTen", textBox1.Text);
                cmd.Parameters.AddWithValue("@Lop", comboBoxLop.SelectedValue);
                cmd.Parameters.AddWithValue("@SoDienThoai", textBox4.Text);
                cmd.Parameters.AddWithValue("@NganhHoc", comboBox1.Text);
                string gioiTinh = "";
                if (checkBox1.Checked)
                    gioiTinh = "Nam";
                else if (checkBox2.Checked)
                    gioiTinh = "Nữ";
                cmd.Parameters.AddWithValue("@GioiTinh", gioiTinh);
            }
            cmd.ExecuteNonQuery();
            conn.Close();
            LoadSinhVien();
            ClearForm();
        }

        private void button4_Click(object sender, EventArgs e)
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
            comboBoxLop.SelectedValue = dataGridView1.Rows[e.RowIndex].Cells["Lop"].Value.ToString();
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
            if (comboBox1.Text != "")
            {
                LoadComboLopTheoNganh(comboBox1.Text);
                if (comboBoxLop.Items.Count == 0)
                {
                    comboBoxLop.DataSource = null;
                    comboBoxLop.Text = "";
                }
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void thốngKêToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        

        private void dsSinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ThongKeTheoLop();
        }

        private void quảnLýSinhViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void comboBoxLop_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void làmMớiToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            LoadSinhVien();
            ClearForm();
        }

        private void quảnLýLớpHọcToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LopHoc lh = new LopHoc();
            lh.Show();
            this.Hide();
        }

        private void đăngXuấtToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            DangNhap dn = new DangNhap();
            dn.Show();
            this.Hide();
        }

        private void dsSinhViênTheoNgànhToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            ThongKeTheoNganh();
        }

        private void daSinhViênTheoLớpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ThongKeTheoLop();
        }
    }
}
