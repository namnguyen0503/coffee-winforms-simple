namespace CoffeeShopWinForms
{
    partial class frmAdminMenu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.grpThucDon = new System.Windows.Forms.GroupBox();
            this.dgvMonAn = new System.Windows.Forms.DataGridView();
            this.colMonMa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMonTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMonDanhMuc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMonGiaBan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMonCategoryId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMonDangBan = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.txtTimMon = new System.Windows.Forms.TextBox();
            this.lblTimMon = new System.Windows.Forms.Label();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.chkDangBan = new System.Windows.Forms.CheckBox();
            this.cboDanhMuc = new System.Windows.Forms.ComboBox();
            this.lblDanhMuc = new System.Windows.Forms.Label();
            this.txtGiaBan = new System.Windows.Forms.TextBox();
            this.lblGiaBan = new System.Windows.Forms.Label();
            this.txtTenMon = new System.Windows.Forms.TextBox();
            this.lblTenMon = new System.Windows.Forms.Label();
            this.txtMaMon = new System.Windows.Forms.TextBox();
            this.lblMaMon = new System.Windows.Forms.Label();
            this.grpCongThuc = new System.Windows.Forms.GroupBox();
            this.btnDong = new System.Windows.Forms.Button();
            this.dgvCongThuc = new System.Windows.Forms.DataGridView();
            this.colCtMa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCtNguyenLieu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCtDinhLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCtDonVi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnXoaCongThuc = new System.Windows.Forms.Button();
            this.btnThemCongThuc = new System.Windows.Forms.Button();
            this.txtDinhLuong = new System.Windows.Forms.TextBox();
            this.lblDinhLuong = new System.Windows.Forms.Label();
            this.cboNguyenLieu = new System.Windows.Forms.ComboBox();
            this.lblNguyenLieu = new System.Windows.Forms.Label();
            this.lblMonDangChon = new System.Windows.Forms.Label();
            this.grpThucDon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMonAn)).BeginInit();
            this.grpCongThuc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCongThuc)).BeginInit();
            this.SuspendLayout();
            // 
            // grpThucDon
            // 
            this.grpThucDon.Controls.Add(this.dgvMonAn);
            this.grpThucDon.Controls.Add(this.btnTimKiem);
            this.grpThucDon.Controls.Add(this.txtTimMon);
            this.grpThucDon.Controls.Add(this.lblTimMon);
            this.grpThucDon.Controls.Add(this.btnLamMoi);
            this.grpThucDon.Controls.Add(this.btnXoa);
            this.grpThucDon.Controls.Add(this.btnSua);
            this.grpThucDon.Controls.Add(this.btnThem);
            this.grpThucDon.Controls.Add(this.chkDangBan);
            this.grpThucDon.Controls.Add(this.cboDanhMuc);
            this.grpThucDon.Controls.Add(this.lblDanhMuc);
            this.grpThucDon.Controls.Add(this.txtGiaBan);
            this.grpThucDon.Controls.Add(this.lblGiaBan);
            this.grpThucDon.Controls.Add(this.txtTenMon);
            this.grpThucDon.Controls.Add(this.lblTenMon);
            this.grpThucDon.Controls.Add(this.txtMaMon);
            this.grpThucDon.Controls.Add(this.lblMaMon);
            this.grpThucDon.Location = new System.Drawing.Point(12, 12);
            this.grpThucDon.Name = "grpThucDon";
            this.grpThucDon.Size = new System.Drawing.Size(560, 566);
            this.grpThucDon.TabIndex = 0;
            this.grpThucDon.TabStop = false;
            this.grpThucDon.Text = "Quản lý thực đơn";
            // 
            // lblMaMon
            // 
            this.lblMaMon.AutoSize = true;
            this.lblMaMon.Location = new System.Drawing.Point(14, 28);
            this.lblMaMon.Name = "lblMaMon";
            this.lblMaMon.Size = new System.Drawing.Size(49, 13);
            this.lblMaMon.TabIndex = 0;
            this.lblMaMon.Text = "Mã món:";
            // 
            // txtMaMon
            // 
            this.txtMaMon.Enabled = false;
            this.txtMaMon.Location = new System.Drawing.Point(72, 25);
            this.txtMaMon.Name = "txtMaMon";
            this.txtMaMon.ReadOnly = true;
            this.txtMaMon.Size = new System.Drawing.Size(80, 20);
            this.txtMaMon.TabIndex = 1;
            // 
            // lblTenMon
            // 
            this.lblTenMon.AutoSize = true;
            this.lblTenMon.Location = new System.Drawing.Point(166, 28);
            this.lblTenMon.Name = "lblTenMon";
            this.lblTenMon.Size = new System.Drawing.Size(52, 13);
            this.lblTenMon.TabIndex = 2;
            this.lblTenMon.Text = "Tên món:";
            // 
            // txtTenMon
            // 
            this.txtTenMon.Location = new System.Drawing.Point(228, 25);
            this.txtTenMon.Name = "txtTenMon";
            this.txtTenMon.Size = new System.Drawing.Size(318, 20);
            this.txtTenMon.TabIndex = 3;
            // 
            // lblGiaBan
            // 
            this.lblGiaBan.AutoSize = true;
            this.lblGiaBan.Location = new System.Drawing.Point(14, 60);
            this.lblGiaBan.Name = "lblGiaBan";
            this.lblGiaBan.Size = new System.Drawing.Size(47, 13);
            this.lblGiaBan.TabIndex = 4;
            this.lblGiaBan.Text = "Giá bán:";
            // 
            // txtGiaBan
            // 
            this.txtGiaBan.Location = new System.Drawing.Point(72, 57);
            this.txtGiaBan.Name = "txtGiaBan";
            this.txtGiaBan.Size = new System.Drawing.Size(110, 20);
            this.txtGiaBan.TabIndex = 5;
            // 
            // lblDanhMuc
            // 
            this.lblDanhMuc.AutoSize = true;
            this.lblDanhMuc.Location = new System.Drawing.Point(198, 60);
            this.lblDanhMuc.Name = "lblDanhMuc";
            this.lblDanhMuc.Size = new System.Drawing.Size(58, 13);
            this.lblDanhMuc.TabIndex = 6;
            this.lblDanhMuc.Text = "Danh mục:";
            // 
            // cboDanhMuc
            // 
            this.cboDanhMuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDanhMuc.FormattingEnabled = true;
            this.cboDanhMuc.Location = new System.Drawing.Point(266, 57);
            this.cboDanhMuc.Name = "cboDanhMuc";
            this.cboDanhMuc.Size = new System.Drawing.Size(165, 21);
            this.cboDanhMuc.TabIndex = 7;
            // 
            // chkDangBan
            // 
            this.chkDangBan.AutoSize = true;
            this.chkDangBan.Checked = true;
            this.chkDangBan.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkDangBan.Location = new System.Drawing.Point(448, 59);
            this.chkDangBan.Name = "chkDangBan";
            this.chkDangBan.Size = new System.Drawing.Size(74, 17);
            this.chkDangBan.TabIndex = 8;
            this.chkDangBan.Text = "Đang bán";
            this.chkDangBan.UseVisualStyleBackColor = true;
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(14, 92);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(124, 30);
            this.btnThem.TabIndex = 9;
            this.btnThem.Text = "Thêm món";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnSua
            // 
            this.btnSua.Location = new System.Drawing.Point(150, 92);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(124, 30);
            this.btnSua.TabIndex = 10;
            this.btnSua.Text = "Sửa món";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(286, 92);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(124, 30);
            this.btnXoa.TabIndex = 11;
            this.btnXoa.Text = "Xóa / Ngừng bán";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Location = new System.Drawing.Point(422, 92);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(124, 30);
            this.btnLamMoi.TabIndex = 12;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = true;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // lblTimMon
            // 
            this.lblTimMon.AutoSize = true;
            this.lblTimMon.Location = new System.Drawing.Point(14, 139);
            this.lblTimMon.Name = "lblTimMon";
            this.lblTimMon.Size = new System.Drawing.Size(51, 13);
            this.lblTimMon.TabIndex = 13;
            this.lblTimMon.Text = "Tìm món:";
            // 
            // txtTimMon
            // 
            this.txtTimMon.Location = new System.Drawing.Point(76, 136);
            this.txtTimMon.Name = "txtTimMon";
            this.txtTimMon.Size = new System.Drawing.Size(364, 20);
            this.txtTimMon.TabIndex = 14;
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Location = new System.Drawing.Point(452, 134);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(94, 24);
            this.btnTimKiem.TabIndex = 15;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = true;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // dgvMonAn
            // 
            this.dgvMonAn.AllowUserToAddRows = false;
            this.dgvMonAn.AllowUserToDeleteRows = false;
            this.dgvMonAn.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMonAn.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMonAn.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMonMa,
            this.colMonTen,
            this.colMonDanhMuc,
            this.colMonGiaBan,
            this.colMonCategoryId,
            this.colMonDangBan});
            this.dgvMonAn.Location = new System.Drawing.Point(14, 170);
            this.dgvMonAn.MultiSelect = false;
            this.dgvMonAn.Name = "dgvMonAn";
            this.dgvMonAn.ReadOnly = true;
            this.dgvMonAn.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMonAn.Size = new System.Drawing.Size(532, 382);
            this.dgvMonAn.TabIndex = 16;
            this.dgvMonAn.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMonAn_CellClick);
            // 
            // colMonMa
            // 
            this.colMonMa.DataPropertyName = "Mã";
            this.colMonMa.FillWeight = 48F;
            this.colMonMa.HeaderText = "Mã";
            this.colMonMa.Name = "colMonMa";
            this.colMonMa.ReadOnly = true;
            // 
            // colMonTen
            // 
            this.colMonTen.DataPropertyName = "Tên món";
            this.colMonTen.FillWeight = 160F;
            this.colMonTen.HeaderText = "Tên món";
            this.colMonTen.Name = "colMonTen";
            this.colMonTen.ReadOnly = true;
            // 
            // colMonDanhMuc
            // 
            this.colMonDanhMuc.DataPropertyName = "Danh mục";
            this.colMonDanhMuc.FillWeight = 110F;
            this.colMonDanhMuc.HeaderText = "Danh mục";
            this.colMonDanhMuc.Name = "colMonDanhMuc";
            this.colMonDanhMuc.ReadOnly = true;
            // 
            // colMonGiaBan
            // 
            this.colMonGiaBan.DataPropertyName = "Giá bán";
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle1.Format = "#,##0";
            this.colMonGiaBan.DefaultCellStyle = dataGridViewCellStyle1;
            this.colMonGiaBan.FillWeight = 85F;
            this.colMonGiaBan.HeaderText = "Giá bán";
            this.colMonGiaBan.Name = "colMonGiaBan";
            this.colMonGiaBan.ReadOnly = true;
            // 
            // colMonCategoryId
            // 
            this.colMonCategoryId.DataPropertyName = "category_id";
            this.colMonCategoryId.HeaderText = "CategoryId";
            this.colMonCategoryId.Name = "colMonCategoryId";
            this.colMonCategoryId.ReadOnly = true;
            this.colMonCategoryId.Visible = false;
            // 
            // colMonDangBan
            // 
            this.colMonDangBan.DataPropertyName = "Đang bán";
            this.colMonDangBan.FillWeight = 70F;
            this.colMonDangBan.HeaderText = "Đang bán";
            this.colMonDangBan.Name = "colMonDangBan";
            this.colMonDangBan.ReadOnly = true;
            // 
            // grpCongThuc
            // 
            this.grpCongThuc.Controls.Add(this.btnDong);
            this.grpCongThuc.Controls.Add(this.dgvCongThuc);
            this.grpCongThuc.Controls.Add(this.btnXoaCongThuc);
            this.grpCongThuc.Controls.Add(this.btnThemCongThuc);
            this.grpCongThuc.Controls.Add(this.txtDinhLuong);
            this.grpCongThuc.Controls.Add(this.lblDinhLuong);
            this.grpCongThuc.Controls.Add(this.cboNguyenLieu);
            this.grpCongThuc.Controls.Add(this.lblNguyenLieu);
            this.grpCongThuc.Controls.Add(this.lblMonDangChon);
            this.grpCongThuc.Location = new System.Drawing.Point(584, 12);
            this.grpCongThuc.Name = "grpCongThuc";
            this.grpCongThuc.Size = new System.Drawing.Size(384, 566);
            this.grpCongThuc.TabIndex = 1;
            this.grpCongThuc.TabStop = false;
            this.grpCongThuc.Text = "Công thức nguyên liệu của món đang chọn";
            // 
            // lblMonDangChon
            // 
            this.lblMonDangChon.Location = new System.Drawing.Point(14, 26);
            this.lblMonDangChon.Name = "lblMonDangChon";
            this.lblMonDangChon.Size = new System.Drawing.Size(356, 16);
            this.lblMonDangChon.TabIndex = 0;
            this.lblMonDangChon.Text = "Món đang chọn: (chưa chọn)";
            // 
            // lblNguyenLieu
            // 
            this.lblNguyenLieu.AutoSize = true;
            this.lblNguyenLieu.Location = new System.Drawing.Point(14, 59);
            this.lblNguyenLieu.Name = "lblNguyenLieu";
            this.lblNguyenLieu.Size = new System.Drawing.Size(70, 13);
            this.lblNguyenLieu.TabIndex = 1;
            this.lblNguyenLieu.Text = "Nguyên liệu:";
            // 
            // cboNguyenLieu
            // 
            this.cboNguyenLieu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNguyenLieu.FormattingEnabled = true;
            this.cboNguyenLieu.Location = new System.Drawing.Point(96, 56);
            this.cboNguyenLieu.Name = "cboNguyenLieu";
            this.cboNguyenLieu.Size = new System.Drawing.Size(274, 21);
            this.cboNguyenLieu.TabIndex = 2;
            // 
            // lblDinhLuong
            // 
            this.lblDinhLuong.AutoSize = true;
            this.lblDinhLuong.Location = new System.Drawing.Point(14, 92);
            this.lblDinhLuong.Name = "lblDinhLuong";
            this.lblDinhLuong.Size = new System.Drawing.Size(65, 13);
            this.lblDinhLuong.TabIndex = 3;
            this.lblDinhLuong.Text = "Định lượng:";
            // 
            // txtDinhLuong
            // 
            this.txtDinhLuong.Location = new System.Drawing.Point(96, 89);
            this.txtDinhLuong.Name = "txtDinhLuong";
            this.txtDinhLuong.Size = new System.Drawing.Size(274, 20);
            this.txtDinhLuong.TabIndex = 4;
            // 
            // btnThemCongThuc
            // 
            this.btnThemCongThuc.Location = new System.Drawing.Point(14, 123);
            this.btnThemCongThuc.Name = "btnThemCongThuc";
            this.btnThemCongThuc.Size = new System.Drawing.Size(172, 30);
            this.btnThemCongThuc.TabIndex = 5;
            this.btnThemCongThuc.Text = "Thêm/Cập nhật";
            this.btnThemCongThuc.UseVisualStyleBackColor = true;
            this.btnThemCongThuc.Click += new System.EventHandler(this.btnThemCongThuc_Click);
            // 
            // btnXoaCongThuc
            // 
            this.btnXoaCongThuc.Location = new System.Drawing.Point(198, 123);
            this.btnXoaCongThuc.Name = "btnXoaCongThuc";
            this.btnXoaCongThuc.Size = new System.Drawing.Size(172, 30);
            this.btnXoaCongThuc.TabIndex = 6;
            this.btnXoaCongThuc.Text = "Xóa dòng chọn";
            this.btnXoaCongThuc.UseVisualStyleBackColor = true;
            this.btnXoaCongThuc.Click += new System.EventHandler(this.btnXoaCongThuc_Click);
            // 
            // dgvCongThuc
            // 
            this.dgvCongThuc.AllowUserToAddRows = false;
            this.dgvCongThuc.AllowUserToDeleteRows = false;
            this.dgvCongThuc.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCongThuc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCongThuc.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCtMa,
            this.colCtNguyenLieu,
            this.colCtDinhLuong,
            this.colCtDonVi});
            this.dgvCongThuc.Location = new System.Drawing.Point(14, 166);
            this.dgvCongThuc.MultiSelect = false;
            this.dgvCongThuc.Name = "dgvCongThuc";
            this.dgvCongThuc.ReadOnly = true;
            this.dgvCongThuc.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCongThuc.Size = new System.Drawing.Size(356, 342);
            this.dgvCongThuc.TabIndex = 7;
            // 
            // colCtMa
            // 
            this.colCtMa.DataPropertyName = "Mã";
            this.colCtMa.FillWeight = 45F;
            this.colCtMa.HeaderText = "Mã";
            this.colCtMa.Name = "colCtMa";
            this.colCtMa.ReadOnly = true;
            // 
            // colCtNguyenLieu
            // 
            this.colCtNguyenLieu.DataPropertyName = "Nguyên liệu";
            this.colCtNguyenLieu.FillWeight = 155F;
            this.colCtNguyenLieu.HeaderText = "Nguyên liệu";
            this.colCtNguyenLieu.Name = "colCtNguyenLieu";
            this.colCtNguyenLieu.ReadOnly = true;
            // 
            // colCtDinhLuong
            // 
            this.colCtDinhLuong.DataPropertyName = "Định lượng";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle2.Format = "0.##";
            this.colCtDinhLuong.DefaultCellStyle = dataGridViewCellStyle2;
            this.colCtDinhLuong.FillWeight = 80F;
            this.colCtDinhLuong.HeaderText = "Định lượng";
            this.colCtDinhLuong.Name = "colCtDinhLuong";
            this.colCtDinhLuong.ReadOnly = true;
            // 
            // colCtDonVi
            // 
            this.colCtDonVi.DataPropertyName = "Đơn vị";
            this.colCtDonVi.FillWeight = 65F;
            this.colCtDonVi.HeaderText = "Đơn vị";
            this.colCtDonVi.Name = "colCtDonVi";
            this.colCtDonVi.ReadOnly = true;
            // 
            // btnDong
            // 
            this.btnDong.Location = new System.Drawing.Point(250, 520);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(120, 32);
            this.btnDong.TabIndex = 8;
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // frmAdminMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(980, 590);
            this.Controls.Add(this.grpCongThuc);
            this.Controls.Add(this.grpThucDon);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmAdminMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "QUẢN LÝ THỰC ĐƠN & CÔNG THỨC";
            this.Load += new System.EventHandler(this.frmAdminMenu_Load);
            this.grpThucDon.ResumeLayout(false);
            this.grpThucDon.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMonAn)).EndInit();
            this.grpCongThuc.ResumeLayout(false);
            this.grpCongThuc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCongThuc)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpThucDon;
        private System.Windows.Forms.Label lblMaMon;
        private System.Windows.Forms.TextBox txtMaMon;
        private System.Windows.Forms.Label lblTenMon;
        private System.Windows.Forms.TextBox txtTenMon;
        private System.Windows.Forms.Label lblGiaBan;
        private System.Windows.Forms.TextBox txtGiaBan;
        private System.Windows.Forms.Label lblDanhMuc;
        private System.Windows.Forms.ComboBox cboDanhMuc;
        private System.Windows.Forms.CheckBox chkDangBan;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Label lblTimMon;
        private System.Windows.Forms.TextBox txtTimMon;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.DataGridView dgvMonAn;
        private System.Windows.Forms.GroupBox grpCongThuc;
        private System.Windows.Forms.Label lblMonDangChon;
        private System.Windows.Forms.Label lblNguyenLieu;
        private System.Windows.Forms.ComboBox cboNguyenLieu;
        private System.Windows.Forms.Label lblDinhLuong;
        private System.Windows.Forms.TextBox txtDinhLuong;
        private System.Windows.Forms.Button btnThemCongThuc;
        private System.Windows.Forms.Button btnXoaCongThuc;
        private System.Windows.Forms.DataGridView dgvCongThuc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMonMa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMonTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMonDanhMuc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMonGiaBan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMonCategoryId;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colMonDangBan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCtMa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCtNguyenLieu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCtDinhLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCtDonVi;
        private System.Windows.Forms.Button btnDong;
    }
}
