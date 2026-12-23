using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace CoffeeShopWinForms
{
    public partial class frmAdminUsers : Form
    {
        public frmAdminUsers()
        {
            InitializeComponent();
            dgvNhanVien.AutoGenerateColumns = false;
        }

        private string chuanhoa(string s)
        {
            s = s.Trim();
            s = Regex.Replace(s, @"\s+", " ");
            s = s.ToLower();
            return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(s);
        }

        private void frmAdminUsers_Load(object sender, EventArgs e)
        {
            if (cboVaiTro.Items.Count > 1)
            {
                cboVaiTro.SelectedIndex = 1;
            }
            else if (cboVaiTro.Items.Count > 0)
            {
                cboVaiTro.SelectedIndex = 0;
            }
            chkHoatDong.Checked = true;
            LoadNhanVien("");
        }

        private void LoadNhanVien(string tuKhoa)
        {
            try
            {
                string sql = @"SELECT id AS [ID],
                                      fullname AS [Họ tên],
                                      username AS [Tên đăng nhập],
                                      password AS [Mật khẩu],
                                      role AS [Vai trò],
                                      status AS [Hoạt động],
                                      created_at AS [Ngày tạo]
                               FROM users";

                if (tuKhoa != "")
                {
                    sql = sql + " WHERE fullname LIKE @TuKhoa OR username LIKE @TuKhoa";
                }
                sql = sql + " ORDER BY id";

                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        if (tuKhoa != "")
                        {
                            cmd.Parameters.AddWithValue("@TuKhoa", "%" + tuKhoa + "%");
                        }

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dgvNhanVien.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách nhân viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LamMoiForm()
        {
            txtId.Clear();
            txtHoTen.Clear();
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            if (cboVaiTro.Items.Count > 1)
            {
                cboVaiTro.SelectedIndex = 1;
            }
            else if (cboVaiTro.Items.Count > 0)
            {
                cboVaiTro.SelectedIndex = 0;
            }
            chkHoatDong.Checked = true;
            txtTimKiem.Clear();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string hoTen = chuanhoa(txtHoTen.Text);
            string tenDangNhap = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text.Trim();

            if (hoTen == "" || tenDangNhap == "" || matKhau == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ họ tên, tên đăng nhập và mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboVaiTro.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn vai trò!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string vaiTro = cboVaiTro.SelectedItem.ToString();
            bool hoatDong = chkHoatDong.Checked;

            try
            {
                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    conn.Open();

                    string checkSql = "SELECT COUNT(*) FROM users WHERE username = @Username";
                    using (SqlCommand cmdCheck = new SqlCommand(checkSql, conn))
                    {
                        cmdCheck.Parameters.AddWithValue("@Username", tenDangNhap);
                        int tonTai = Convert.ToInt32(cmdCheck.ExecuteScalar());
                        if (tonTai > 0)
                        {
                            MessageBox.Show("Tên đăng nhập đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtTenDangNhap.Focus();
                            return;
                        }
                    }

                    string insertSql = @"INSERT INTO users (fullname, username, password, role, status, status_work, created_at)
                                         VALUES (@FullName, @Username, @Password, @Role, @Status, 1, GETDATE())";
                    using (SqlCommand cmdInsert = new SqlCommand(insertSql, conn))
                    {
                        cmdInsert.Parameters.AddWithValue("@FullName", hoTen);
                        cmdInsert.Parameters.AddWithValue("@Username", tenDangNhap);
                        cmdInsert.Parameters.AddWithValue("@Password", matKhau);
                        cmdInsert.Parameters.AddWithValue("@Role", vaiTro);
                        cmdInsert.Parameters.AddWithValue("@Status", hoatDong);
                        cmdInsert.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Thêm tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoiForm();
                LoadNhanVien("");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            int id = 0;
            if (!int.TryParse(txtId.Text.Trim(), out id) || id <= 0)
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string hoTen = txtHoTen.Text.Trim();
            string tenDangNhap = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text.Trim();

            if (hoTen == "" || tenDangNhap == "" || matKhau == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ họ tên, tên đăng nhập và mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboVaiTro.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn vai trò!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string vaiTro = cboVaiTro.SelectedItem.ToString();
            bool hoatDong = chkHoatDong.Checked;

            if (id == PhienDangNhap.UserId && !hoatDong)
            {
                MessageBox.Show("Không thể tự khóa tài khoản đang đăng nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    conn.Open();

                    string checkSql = "SELECT COUNT(*) FROM users WHERE username = @Username AND id <> @Id";
                    using (SqlCommand cmdCheck = new SqlCommand(checkSql, conn))
                    {
                        cmdCheck.Parameters.AddWithValue("@Username", tenDangNhap);
                        cmdCheck.Parameters.AddWithValue("@Id", id);
                        int tonTai = Convert.ToInt32(cmdCheck.ExecuteScalar());
                        if (tonTai > 0)
                        {
                            MessageBox.Show("Tên đăng nhập đã được sử dụng bởi tài khoản khác!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtTenDangNhap.Focus();
                            return;
                        }
                    }

                    string updateSql = @"UPDATE users
                                         SET fullname = @FullName,
                                             username = @Username,
                                             password = @Password,
                                             role = @Role,
                                             status = @Status
                                         WHERE id = @Id";
                    using (SqlCommand cmdUpdate = new SqlCommand(updateSql, conn))
                    {
                        cmdUpdate.Parameters.AddWithValue("@FullName", hoTen);
                        cmdUpdate.Parameters.AddWithValue("@Username", tenDangNhap);
                        cmdUpdate.Parameters.AddWithValue("@Password", matKhau);
                        cmdUpdate.Parameters.AddWithValue("@Role", vaiTro);
                        cmdUpdate.Parameters.AddWithValue("@Status", hoatDong);
                        cmdUpdate.Parameters.AddWithValue("@Id", id);
                        cmdUpdate.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Cập nhật tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoiForm();
                LoadNhanVien("");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            int id = 0;
            if (!int.TryParse(txtId.Text.Trim(), out id) || id <= 0)
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (id == PhienDangNhap.UserId)
            {
                MessageBox.Show("Không thể tự xóa tài khoản đang đăng nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa tài khoản #" + id + "?\n(Nếu đã có đơn hàng hoặc ca làm việc, tài khoản sẽ được khóa.)", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    conn.Open();

                    string checkRefSql = @"SELECT
                                               (SELECT COUNT(*) FROM orders WHERE user_id = @Id) +
                                               (SELECT COUNT(*) FROM work_sessions WHERE user_id = @Id) +
                                               (SELECT COUNT(*) FROM work_schedules WHERE user_id = @Id) +
                                               (SELECT COUNT(*) FROM inventory_log WHERE user_id = @Id)";

                    int soLienKet = 0;
                    using (SqlCommand cmdCheck = new SqlCommand(checkRefSql, conn))
                    {
                        cmdCheck.Parameters.AddWithValue("@Id", id);
                        soLienKet = Convert.ToInt32(cmdCheck.ExecuteScalar());
                    }

                    if (soLienKet > 0)
                    {
                        string lockSql = "UPDATE users SET status = 0 WHERE id = @Id";
                        using (SqlCommand cmdLock = new SqlCommand(lockSql, conn))
                        {
                            cmdLock.Parameters.AddWithValue("@Id", id);
                            cmdLock.ExecuteNonQuery();
                        }
                        MessageBox.Show("Tài khoản đã có dữ liệu phát sinh nên đã được chuyển sang trạng thái khóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        string deleteSql = "DELETE FROM users WHERE id = @Id";
                        using (SqlCommand cmdDelete = new SqlCommand(deleteSql, conn))
                        {
                            cmdDelete.Parameters.AddWithValue("@Id", id);
                            cmdDelete.ExecuteNonQuery();
                        }
                        MessageBox.Show("Xóa tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                LamMoiForm();
                LoadNhanVien("");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa/khóa tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
            LoadNhanVien("");
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            LoadNhanVien(chuanhoa(txtTimKiem.Text));
        }

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvNhanVien.Rows.Count == 0)
            {
                return;
            }

            DataGridViewRow row = dgvNhanVien.Rows[e.RowIndex];
            if (row.Cells["colId"].Value != null && row.Cells["colId"].Value != DBNull.Value)
            {
                txtId.Text = row.Cells["colId"].Value.ToString();
            }
            if (row.Cells["colHoTen"].Value != null && row.Cells["colHoTen"].Value != DBNull.Value)
            {
                txtHoTen.Text = row.Cells["colHoTen"].Value.ToString();
            }
            if (row.Cells["colTenDangNhap"].Value != null && row.Cells["colTenDangNhap"].Value != DBNull.Value)
            {
                txtTenDangNhap.Text = row.Cells["colTenDangNhap"].Value.ToString();
            }
            if (row.Cells["colMatKhau"].Value != null && row.Cells["colMatKhau"].Value != DBNull.Value)
            {
                txtMatKhau.Text = row.Cells["colMatKhau"].Value.ToString();
            }
            if (row.Cells["colVaiTro"].Value != null && row.Cells["colVaiTro"].Value != DBNull.Value)
            {
                cboVaiTro.SelectedItem = row.Cells["colVaiTro"].Value.ToString();
            }
            if (row.Cells["colHoatDong"].Value != null && row.Cells["colHoatDong"].Value != DBNull.Value)
            {
                chkHoatDong.Checked = Convert.ToBoolean(row.Cells["colHoatDong"].Value);
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
