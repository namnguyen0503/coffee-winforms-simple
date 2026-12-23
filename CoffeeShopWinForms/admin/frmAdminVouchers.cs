using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace CoffeeShopWinForms
{
    public partial class frmAdminVouchers : Form
    {
        public frmAdminVouchers()
        {
            InitializeComponent();
            dgvVoucher.AutoGenerateColumns = false;
        }

        private void frmAdminVouchers_Load(object sender, EventArgs e)
        {
            LoadVouchers();
        }

        private void LoadVouchers()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    string sql = @"SELECT id AS [ID],
                                          code AS [Mã giảm giá],
                                          discount_percent AS [Giảm (%)],
                                          description AS [Mô tả],
                                          created_at AS [Ngày tạo]
                                   FROM vouchers
                                   ORDER BY id DESC";
                    using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvVoucher.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách mã giảm giá: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LamMoiOThongTin()
        {
            txtId.Clear();
            txtMaCode.Clear();
            numPhanTram.Value = 10;
            txtMoTa.Clear();
        }

        private void dgvVoucher_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvVoucher.Rows[e.RowIndex];
            if (row.Cells["colId"].Value != null)
            {
                txtId.Text = row.Cells["colId"].Value.ToString();
            }
            else
            {
                txtId.Clear();
            }

            if (row.Cells["colMaGiamGia"].Value != null)
            {
                txtMaCode.Text = row.Cells["colMaGiamGia"].Value.ToString();
            }
            else
            {
                txtMaCode.Clear();
            }

            decimal phanTram = 10;
            if (row.Cells["colGiam"].Value != null && row.Cells["colGiam"].Value != DBNull.Value)
            {
                decimal.TryParse(row.Cells["colGiam"].Value.ToString(), out phanTram);
            }
            if (phanTram < numPhanTram.Minimum)
            {
                phanTram = numPhanTram.Minimum;
            }
            if (phanTram > numPhanTram.Maximum)
            {
                phanTram = numPhanTram.Maximum;
            }
            numPhanTram.Value = phanTram;

            if (row.Cells["colMoTa"].Value != null && row.Cells["colMoTa"].Value != DBNull.Value)
            {
                txtMoTa.Text = row.Cells["colMoTa"].Value.ToString();
            }
            else
            {
                txtMoTa.Clear();
            }
        }

        private string chuanhoa(string s)
        {
            s = s.Trim();
            s = Regex.Replace(s, @"\s+", " ");
            s = s.ToLower();
            return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(s);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string code = txtMaCode.Text.Trim().ToUpper();
            txtMoTa.Text = chuanhoa(txtMoTa.Text);
            if (code == "")
            {
                MessageBox.Show("Vui lòng nhập mã giảm giá!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaCode.Focus();
                return;
            }

            int phanTram = Convert.ToInt32(numPhanTram.Value);
            string moTa = txtMoTa.Text;

            try
            {
                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    conn.Open();

                    string checkSql = "SELECT COUNT(*) FROM vouchers WHERE code = @Code";
                    using (SqlCommand cmdCheck = new SqlCommand(checkSql, conn))
                    {
                        cmdCheck.Parameters.AddWithValue("@Code", code);
                        int tonTai = Convert.ToInt32(cmdCheck.ExecuteScalar());
                        if (tonTai > 0)
                        {
                            MessageBox.Show("Mã giảm giá '" + code + "' đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string sql = @"INSERT INTO vouchers (code, discount_percent, description, created_at)
                                   VALUES (@Code, @DiscountPercent, @Description, GETDATE())";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Code", code);
                        cmd.Parameters.AddWithValue("@DiscountPercent", phanTram);
                        if (moTa == "")
                        {
                            cmd.Parameters.AddWithValue("@Description", DBNull.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@Description", moTa);
                        }
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Thêm mã giảm giá thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadVouchers();
                LamMoiOThongTin();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm mã giảm giá: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            int id = 0;
            if (!int.TryParse(txtId.Text.Trim(), out id) || id <= 0)
            {
                MessageBox.Show("Vui lòng chọn mã giảm giá cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string code = txtMaCode.Text.Trim().ToUpper();
            if (code == "")
            {
                MessageBox.Show("Vui lòng nhập mã giảm giá!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaCode.Focus();
                return;
            }

            int phanTram = Convert.ToInt32(numPhanTram.Value);
            string moTa = txtMoTa.Text.Trim();

            try
            {
                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    conn.Open();

                    string checkSql = "SELECT COUNT(*) FROM vouchers WHERE code = @Code AND id <> @Id";
                    using (SqlCommand cmdCheck = new SqlCommand(checkSql, conn))
                    {
                        cmdCheck.Parameters.AddWithValue("@Code", code);
                        cmdCheck.Parameters.AddWithValue("@Id", id);
                        int tonTai = Convert.ToInt32(cmdCheck.ExecuteScalar());
                        if (tonTai > 0)
                        {
                            MessageBox.Show("Mã giảm giá '" + code + "' đã được dùng ở dòng khác!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string sql = @"UPDATE vouchers
                                   SET code = @Code,
                                       discount_percent = @DiscountPercent,
                                       description = @Description
                                   WHERE id = @Id";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Code", code);
                        cmd.Parameters.AddWithValue("@DiscountPercent", phanTram);
                        if (moTa == "")
                        {
                            cmd.Parameters.AddWithValue("@Description", DBNull.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@Description", moTa);
                        }
                        cmd.Parameters.AddWithValue("@Id", id);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Cập nhật mã giảm giá thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadVouchers();
                LamMoiOThongTin();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật mã giảm giá: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            int id = 0;
            if (!int.TryParse(txtId.Text.Trim(), out id) || id <= 0)
            {
                MessageBox.Show("Vui lòng chọn mã giảm giá cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa mã giảm giá #" + id + "?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    string sql = "DELETE FROM vouchers WHERE id = @Id";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Xóa mã giảm giá thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadVouchers();
                LamMoiOThongTin();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa mã giảm giá: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiOThongTin();
            LoadVouchers();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
