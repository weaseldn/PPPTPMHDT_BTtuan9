using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Windows.Forms;

namespace NguyenTranHuuDuc_1150080049_BTtuan9
{
    public partial class Form1 : Form
    {
        
        private readonly string _cs = ConfigurationManager.ConnectionStrings["Pg"].ConnectionString;
        private SqlConnection sqlCon = null;
        private SqlDataAdapter adapter = null;
        private DataSet ds = null;
        private int vt = -1;

        public Form1()
        {
            InitializeComponent();
        }

       
        private void MoKetNoi()
        {
            if (sqlCon == null) sqlCon = new SqlConnection(_cs);
            if (sqlCon.State == ConnectionState.Closed) sqlCon.Open();
        }

        private void DongKetNoi()
        {
            if (sqlCon != null && sqlCon.State == ConnectionState.Open) sqlCon.Close();
        }

        
        private void HienThiDuLieu()
        {
            try
            {
                MoKetNoi();
                string query = "SELECT * FROM NhaXuatBan";
                adapter = new SqlDataAdapter(query, sqlCon);
                ds = new DataSet();
                adapter.Fill(ds, "tblNhaXuatBan");
                dgvDanhSach.AutoGenerateColumns = true;
                dgvDanhSach.DataSource = ds.Tables["tblNhaXuatBan"];
            }
            finally
            {
                DongKetNoi();
            }
        }

        private void btnHienThi_Click(object sender, EventArgs e)
        {
            HienThiDuLieu();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            HienThiDuLieu();
            XoaDuLieuForm();
        }

      
        private void btnThemDL_Click(object sender, EventArgs e)
        {
            try
            {
                MoKetNoi();

                
                string sql = "INSERT INTO NhaXuatBan (MaXB, TenXB, DiaChi) VALUES (@MaXB, @TenXB, @DiaChi)";
                SqlCommand cmd = new SqlCommand(sql, sqlCon);

             
                cmd.Parameters.AddWithValue("@MaXB", txtMaXB.Text);
                cmd.Parameters.AddWithValue("@TenXB", txtTenXB.Text);
                cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text);

                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                {
                    MessageBox.Show("✅ Thêm dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    HienThiDuLieu(); 
                }
                else
                {
                    MessageBox.Show("❌ Không thêm được dữ liệu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("⚠️ Lỗi: " + ex.Message, "Thông báo lỗi");
            }
            finally
            {
                DongKetNoi();
            }
        }

       
        private void dgvDanhSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvDanhSach.Rows.Count > e.RowIndex)
            {
                DataGridViewRow row = dgvDanhSach.Rows[e.RowIndex];
                txtMaXB.Text = row.Cells["MaXB"].Value.ToString();
                txtTenXB.Text = row.Cells["TenXB"].Value.ToString();
                txtDiaChi.Text = row.Cells["DiaChi"].Value.ToString();
            }
        }
        private void XoaDuLieuForm()
        {
            txtMaXB.Text = txtTenXB.Text = txtDiaChi.Text = "";
        }
        



        private void btnChinhSua_Click_1(object sender, EventArgs e)
        {
            if (vt < 0 || ds == null || adapter == null)
            {
                MessageBox.Show("Bạn chưa chọn dữ liệu để chỉnh sửa!");
                return;
            }

            using (var builder = new SqlCommandBuilder(adapter))
            {
                var row = ds.Tables["tblNhaXuatBan"].Rows[vt];
                row.BeginEdit();
                row["MaXB"] = txtMaXB.Text.Trim();
                row["TenXB"] = txtTenXB.Text.Trim();
                row["DiaChi"] = txtDiaChi.Text.Trim();
                row.EndEdit();

                MoKetNoi();
                int kq = adapter.Update(ds.Tables["tblNhaXuatBan"]);
                DongKetNoi();

                if (kq > 0)
                {
                    MessageBox.Show("Chỉnh sửa dữ liệu thành công!");
                    HienThiDuLieu();
                    XoaDuLieuForm();
                }
                else MessageBox.Show("Chỉnh sửa dữ liệu không thành công!");
            }
        }

        private void btnXoa_Click_1(object sender, EventArgs e)
        {
            if (vt < 0 || ds == null || adapter == null)
            {
                MessageBox.Show("Bạn chưa chọn dữ liệu để xóa!");
                return;
            }

            if (MessageBox.Show("Bạn có thực sự muốn xóa hay không?",
                                "Cảnh báo",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning) != DialogResult.Yes) return;

            using (var builder = new SqlCommandBuilder(adapter))
            {
                ds.Tables["tblNhaXuatBan"].Rows[vt].Delete();

                MoKetNoi();
                int kq = adapter.Update(ds.Tables["tblNhaXuatBan"]);
                DongKetNoi();

                if (kq > 0)
                {
                    MessageBox.Show("Xóa dữ liệu thành công!");
                    HienThiDuLieu();
                    XoaDuLieuForm();
                }
                else MessageBox.Show("Xóa dữ liệu không thành công!");
            }
        }
    }
}
