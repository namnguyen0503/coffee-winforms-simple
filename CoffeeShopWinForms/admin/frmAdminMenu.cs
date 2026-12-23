using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace CoffeeShopWinForms
{
    public partial class frmAdminMenu : Form
    {
        private int maMonDangChon = 0;

        public frmAdminMenu()
        {
            InitializeComponent();
            dgvMonAn.AutoGenerateColumns = false;
            dgvCongThuc.AutoGenerateColumns = false;
        }

        private void frmAdminMenu_Load(object sender, EventArgs e)
        {
            LoadDanhMuc();
            LoadNguyenLieu();
            LoadMonAn();
        }

        private void LoadDanhMuc()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    string sql = "SELECT id, name FROM categories ORDER BY id";
                    using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        cboDanhMuc.DataSource = dt;
                        cboDanhMuc.DisplayMember = "name";
                        cboDanhMuc.ValueMember = "id";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh mục: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string chuanhoa(string s)
        {
            s = s.Trim();
            s = Regex.Replace(s, @"\s+", " ");
            s = s.ToLower();
            return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(s);
        }

        private void LoadNguyenLieu()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    string sql = "SELECT id, name + N' (' + unit + N')' AS display_name FROM ingredients ORDER BY id";
                    using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        cboNguyenLieu.DataSource = dt;
                        cboNguyenLieu.DisplayMember = "display_name";
                        cboNguyenLieu.ValueMember = "id";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải nguyên liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadMonAn()
        {
            try
            {
                string tuKhoa = chuanhoa(txtTimMon.Text);
                string sql = @"SELECT P.id AS [Mã],
                                      P.name AS [Tên món],
                                      C.name AS [Danh mục],
                                      P.price AS [Giá bán],
                                      P.category_id,
                                      P.is_active AS [Đang bán]
                               FROM products P
                               INNER JOIN categories C ON P.category_id = C.id";

                if (tuKhoa != "")
                {
                    sql = sql + " WHERE P.name LIKE @TenMon";
                }
                sql = sql + " ORDER BY P.id";

                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        if (tuKhoa != "")
                        {
                            cmd.Parameters.AddWithValue("@TenMon", "%" + tuKhoa + "%");
                        }

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dgvMonAn.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách món: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCongThuc(int maMon)
        {
            if (maMon <= 0)
            {
                dgvCongThuc.DataSource = null;
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    string sql = @"SELECT R.id AS [Mã],
                                          I.name AS [Nguyên liệu],
                                          R.quantity_required AS [Định lượng],
                                          I.unit AS [Đơn vị]
                                   FROM recipes R
                                   INNER JOIN ingredients I ON R.ingredient_id = I.id
                                   WHERE R.product_id = @ProductId
                                   ORDER BY R.id";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@ProductId", maMon);
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dgvCongThuc.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải công thức: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LamMoiOThongTin()
        {
            maMonDangChon = 0;
            txtMaMon.Clear();
            txtTenMon.Clear();
            txtGiaBan.Clear();
            if (cboDanhMuc.Items.Count > 0)
            {
                cboDanhMuc.SelectedIndex = 0;
            }
            chkDangBan.Checked = true;
            lblMonDangChon.Text = "Món đang chọn: (chưa chọn)";
            txtDinhLuong.Clear();
            dgvCongThuc.DataSource = null;
        }

        private void dgvMonAn_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvMonAn.Rows[e.RowIndex];
            int maMon = 0;
            if (row.Cells["colMonMa"].Value != null)
            {
                int.TryParse(row.Cells["colMonMa"].Value.ToString(), out maMon);
            }

            maMonDangChon = maMon;
            txtMaMon.Text = maMon.ToString();

            string tenMon = "";
            if (row.Cells["colMonTen"].Value != null)
            {
                tenMon = row.Cells["colMonTen"].Value.ToString();
            }
            txtTenMon.Text = tenMon;

            if (row.Cells["colMonGiaBan"].Value != null)
            {
                txtGiaBan.Text = row.Cells["colMonGiaBan"].Value.ToString();
            }
            else
            {
                txtGiaBan.Clear();
            }

            if (row.Cells["colMonCategoryId"].Value != null)
            {
                int categoryId = 0;
                if (int.TryParse(row.Cells["colMonCategoryId"].Value.ToString(), out categoryId))
                {
                    cboDanhMuc.SelectedValue = categoryId;
                }
            }

            if (row.Cells["colMonDangBan"].Value != null && row.Cells["colMonDangBan"].Value != DBNull.Value)
            {
                chkDangBan.Checked = Convert.ToBoolean(row.Cells["colMonDangBan"].Value);
            }
            else
            {
                chkDangBan.Checked = false;
            }

            lblMonDangChon.Text = "Món đang chọn: " + tenMon + " (#" + maMon + ")";
            LoadCongThuc(maMon);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string tenMon = chuanhoa(txtTenMon.Text);
            if (tenMon == "")
            {
                MessageBox.Show("Vui lòng nhập tên món!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenMon.Focus();
                return;
            }

            decimal giaBan = 0;
            if (!decimal.TryParse(txtGiaBan.Text.Trim(), out giaBan) || giaBan < 0)
            {
                MessageBox.Show("Giá bán không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGiaBan.Focus();
                return;
            }

            int categoryId = 0;
            if (cboDanhMuc.SelectedValue != null)
            {
                int.TryParse(cboDanhMuc.SelectedValue.ToString(), out categoryId);
            }
            if (categoryId <= 0)
            {
                MessageBox.Show("Vui lòng chọn danh mục!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    string sql = @"INSERT INTO products (name, price, category_id, image_url, is_active, status)
                                   VALUES (@Name, @Price, @CategoryId, N'', @IsActive, 1)";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", tenMon);
                        cmd.Parameters.AddWithValue("@Price", giaBan);
                        cmd.Parameters.AddWithValue("@CategoryId", categoryId);
                        cmd.Parameters.AddWithValue("@IsActive", chkDangBan.Checked);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Thêm món thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadMonAn();
                LamMoiOThongTin();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm món: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            int maMon = 0;
            if (!int.TryParse(txtMaMon.Text.Trim(), out maMon) || maMon <= 0)
            {
                MessageBox.Show("Vui lòng chọn món cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tenMon = chuanhoa(txtTenMon.Text);
            if (tenMon == "")
            {
                MessageBox.Show("Vui lòng nhập tên món!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenMon.Focus();
                return;
            }

            decimal giaBan = 0;
            if (!decimal.TryParse(txtGiaBan.Text.Trim(), out giaBan) || giaBan < 0)
            {
                MessageBox.Show("Giá bán không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGiaBan.Focus();
                return;
            }

            int categoryId = 0;
            if (cboDanhMuc.SelectedValue != null)
            {
                int.TryParse(cboDanhMuc.SelectedValue.ToString(), out categoryId);
            }
            if (categoryId <= 0)
            {
                MessageBox.Show("Vui lòng chọn danh mục!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    string sql = @"UPDATE products
                                   SET name = @Name,
                                       price = @Price,
                                       category_id = @CategoryId,
                                       is_active = @IsActive
                                   WHERE id = @Id";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", tenMon);
                        cmd.Parameters.AddWithValue("@Price", giaBan);
                        cmd.Parameters.AddWithValue("@CategoryId", categoryId);
                        cmd.Parameters.AddWithValue("@IsActive", chkDangBan.Checked);
                        cmd.Parameters.AddWithValue("@Id", maMon);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                lblMonDangChon.Text = "Món đang chọn: " + tenMon + " (#" + maMon + ")";
                MessageBox.Show("Cập nhật món thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadMonAn();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật món: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            int maMon = 0;
            if (!int.TryParse(txtMaMon.Text.Trim(), out maMon) || maMon <= 0)
            {
                MessageBox.Show("Vui lòng chọn món cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa món #" + maMon + "?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    conn.Open();

                    int soLanBan = 0;
                    string checkSql = "SELECT COUNT(*) FROM order_items WHERE product_id = @Id";
                    using (SqlCommand cmdCheck = new SqlCommand(checkSql, conn))
                    {
                        cmdCheck.Parameters.AddWithValue("@Id", maMon);
                        soLanBan = Convert.ToInt32(cmdCheck.ExecuteScalar());
                    }

                    if (soLanBan > 0)
                    {
                        string stopSql = "UPDATE products SET is_active = 0 WHERE id = @Id";
                        using (SqlCommand cmdStop = new SqlCommand(stopSql, conn))
                        {
                            cmdStop.Parameters.AddWithValue("@Id", maMon);
                            cmdStop.ExecuteNonQuery();
                        }

                        MessageBox.Show("Món đã có trong hóa đơn nên không thể xóa cứng.\nHệ thống đã chuyển trạng thái sang ngừng bán (is_active = 0).", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        string delRecipeSql = "DELETE FROM recipes WHERE product_id = @Id";
                        using (SqlCommand cmdRecipe = new SqlCommand(delRecipeSql, conn))
                        {
                            cmdRecipe.Parameters.AddWithValue("@Id", maMon);
                            cmdRecipe.ExecuteNonQuery();
                        }

                        string delProductSql = "DELETE FROM products WHERE id = @Id";
                        using (SqlCommand cmdDel = new SqlCommand(delProductSql, conn))
                        {
                            cmdDel.Parameters.AddWithValue("@Id", maMon);
                            cmdDel.ExecuteNonQuery();
                        }

                        MessageBox.Show("Xóa món thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                LoadMonAn();
                LamMoiOThongTin();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa món: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimMon.Clear();
            LamMoiOThongTin();
            LoadMonAn();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            LoadMonAn();
        }

        private void btnThemCongThuc_Click(object sender, EventArgs e)
        {
            if (maMonDangChon <= 0)
            {
                MessageBox.Show("Vui lòng chọn món bên trái trước khi cấu hình công thức!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int ingredientId = 0;
            if (cboNguyenLieu.SelectedValue != null)
            {
                int.TryParse(cboNguyenLieu.SelectedValue.ToString(), out ingredientId);
            }
            if (ingredientId <= 0)
            {
                MessageBox.Show("Vui lòng chọn nguyên liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal dinhLuong = 0;
            if (!decimal.TryParse(txtDinhLuong.Text.Trim(), out dinhLuong) || dinhLuong <= 0)
            {
                MessageBox.Show("Định lượng phải là số lớn hơn 0!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDinhLuong.Focus();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    conn.Open();

                    string checkSql = "SELECT id FROM recipes WHERE product_id = @ProductId AND ingredient_id = @IngredientId";
                    object existingId = null;
                    using (SqlCommand cmdCheck = new SqlCommand(checkSql, conn))
                    {
                        cmdCheck.Parameters.AddWithValue("@ProductId", maMonDangChon);
                        cmdCheck.Parameters.AddWithValue("@IngredientId", ingredientId);
                        existingId = cmdCheck.ExecuteScalar();
                    }

                    if (existingId != null && existingId != DBNull.Value)
                    {
                        string updateSql = "UPDATE recipes SET quantity_required = @Qty WHERE id = @Id";
                        using (SqlCommand cmdUpdate = new SqlCommand(updateSql, conn))
                        {
                            cmdUpdate.Parameters.AddWithValue("@Qty", dinhLuong);
                            cmdUpdate.Parameters.AddWithValue("@Id", Convert.ToInt32(existingId));
                            cmdUpdate.ExecuteNonQuery();
                        }
                        MessageBox.Show("Đã cập nhật định lượng nguyên liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        string insertSql = @"INSERT INTO recipes (product_id, ingredient_id, quantity_required)
                                             VALUES (@ProductId, @IngredientId, @Qty)";
                        using (SqlCommand cmdInsert = new SqlCommand(insertSql, conn))
                        {
                            cmdInsert.Parameters.AddWithValue("@ProductId", maMonDangChon);
                            cmdInsert.Parameters.AddWithValue("@IngredientId", ingredientId);
                            cmdInsert.Parameters.AddWithValue("@Qty", dinhLuong);
                            cmdInsert.ExecuteNonQuery();
                        }
                        MessageBox.Show("Đã thêm nguyên liệu vào công thức!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                txtDinhLuong.Clear();
                LoadCongThuc(maMonDangChon);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu công thức: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoaCongThuc_Click(object sender, EventArgs e)
        {
            if (dgvCongThuc.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn dòng công thức cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int recipeId = 0;
            if (dgvCongThuc.CurrentRow.Cells["colCtMa"].Value != null)
            {
                int.TryParse(dgvCongThuc.CurrentRow.Cells["colCtMa"].Value.ToString(), out recipeId);
            }
            if (recipeId <= 0)
            {
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa dòng công thức đang chọn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    string sql = "DELETE FROM recipes WHERE id = @Id";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", recipeId);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                LoadCongThuc(maMonDangChon);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa công thức: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
