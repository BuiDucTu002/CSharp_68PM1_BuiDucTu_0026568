using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class ucQuanlySv : UserControl
    {
        private int _pageSize = 10;
        private int _currentPage = 1;
        private int _totalRows = 0;
        private int _totalPages = 0;
        private Button _btnPrev;
        private Button _btnNext;
        private Label _lblPage;
        private string _currentSearch = string.Empty;
        public ucQuanlySv()
        {
            InitializeComponent();
            this.Load += ucQuanlySv_Load;
            this.listView1.SelectedIndexChanged += ListView1_SelectedIndexChanged;
            this.them.Click += Them_Click;
            this.xoa.Click += Xoa_Click;
            this.sua.Click += Sua_Click;
            this.lam_moi.Click += Lam_moi_Click;
        }

        private void Them_Click(object sender, EventArgs e)
        {
            try
            {
                var ma = ma_sv.Text.Trim();
                var ten = ho_ten.Text.Trim();
                var ns = ngay_sinh.Value.Date;
                var gt = gioi_tinh.Text.Trim();
                var malop = lop.SelectedValue != null ? lop.SelectedValue.ToString() : lop.Text.Trim();

                if (string.IsNullOrEmpty(ma) || string.IsNullOrEmpty(ten))
                {
                    MessageBox.Show("Mã sinh viên và Họ tên không được để trống.");
                    return;
                }

                var sql = "INSERT INTO SinhVien (MaSV, HoTen, NgaySinh, GioiTinh, Lop, LopId) " +
                          "VALUES (@MaSV, @HoTen, @NgaySinh, @GioiTinh, @Lop, (SELECT Id FROM Lop WHERE MaLop=@Lop))";

                var pars = new System.Collections.Generic.Dictionary<string, object>
                {
                    {"@MaSV", ma},
                    {"@HoTen", ten},
                    {"@NgaySinh", ns},
                    {"@GioiTinh", string.IsNullOrEmpty(gt)? (object)DBNull.Value : gt},
                    {"@Lop", string.IsNullOrEmpty(malop)? (object)DBNull.Value : malop}
                };

                var rows = DatabaseHelper.ExecuteNonQuery(sql, pars);
                if (rows > 0)
                {
                    MessageBox.Show("Thêm sinh viên thành công.");
                    // reload current page
                    LoadStudentsPage(_currentPage);
                }
                else
                {
                    MessageBox.Show("Thêm sinh viên thất bại.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm sinh viên:\n" + ex.ToString());
            }
        }

        private void btn_timkiem_Click(object sender, EventArgs e)
        {
            _currentSearch = input_timkiem.Text.Trim();
            _currentPage = 1;
            LoadStudentsPage(_currentPage);
        }

        private void ucQuanlySv_Load(object sender, EventArgs e)
        {
            try
            {
                // configure list view
                listView1.View = View.Details;
                listView1.FullRowSelect = true;
                listView1.Columns.Clear();
                listView1.Columns.Add("MSSV", 100);
                listView1.Columns.Add("Họ tên", 180);
                listView1.Columns.Add("Ngày sinh", 100);
                listView1.Columns.Add("Giới tính", 80);
                listView1.Columns.Add("Lớp", 80);

                // setup paging controls
                SetupPagingControls();

                // load first page
                LoadStudentsPage(_currentPage);

                // load classes into combo box
                var dtLop = DatabaseHelper.GetDataTable("SELECT MaLop, TenLop FROM Lop");
                lop.DisplayMember = "TenLop";
                lop.ValueMember = "MaLop";
                lop.DataSource = dtLop;
            }
            catch (Exception ex)
            {
                // Show full exception to help debugging connection / SQL issues
                MessageBox.Show("Lỗi khi tải dữ liệu:\n" + ex.ToString());
            }
        }

        private void SetupPagingControls()
        {
            if (_btnPrev != null) return; // already setup

            _btnPrev = new Button { Text = "<<", Width = 40 };
            _btnNext = new Button { Text = ">>", Width = 40 };
            _lblPage = new Label { AutoSize = true };

            _btnPrev.Click += (s, e) => { if (_currentPage > 1) { _currentPage--; LoadStudentsPage(_currentPage); } };
            _btnNext.Click += (s, e) => { if (_currentPage < _totalPages) { _currentPage++; LoadStudentsPage(_currentPage); } };

            // position controls below listView
            int y = listView1.Bottom + 5;
            _btnPrev.Location = new Point(listView1.Left, y);
            _lblPage.Location = new Point(listView1.Left + 50, y + 6);
            _btnNext.Location = new Point(listView1.Left + 150, y);

            // add to the parent panel (panel3)
            panel3.Controls.Add(_btnPrev);
            panel3.Controls.Add(_lblPage);
            panel3.Controls.Add(_btnNext);
        }

        private void LoadStudentsPage(int page)
        {
            try
            {
                // build where clause from search
                string where = "";
                if (!string.IsNullOrEmpty(_currentSearch))
                {
                    var s = _currentSearch.Replace("'", "''");
                    where = $"WHERE MaSV LIKE '%{s}%' OR HoTen LIKE '%{s}%' OR Lop LIKE '%{s}%'";
                }

                // total count
                var countSql = $"SELECT COUNT(*) FROM SinhVien {where}";
                _totalRows = DatabaseHelper.ExecuteScalarInt(countSql);
                _totalPages = (_totalRows + _pageSize - 1) / _pageSize;
                if (_totalPages == 0) _totalPages = 1;
                if (page < 1) page = 1;
                if (page > _totalPages) page = _totalPages;
                _currentPage = page;

                int offset = (page - 1) * _pageSize;
                var sql = $"SELECT MaSV, HoTen, NgaySinh, GioiTinh, Lop FROM SinhVien {where} ORDER BY MaSV OFFSET {offset} ROWS FETCH NEXT {_pageSize} ROWS ONLY";

                var dt = DatabaseHelper.GetDataTable(sql);
                listView1.Items.Clear();
                foreach (System.Data.DataRow r in dt.Rows)
                {
                    var lvi = new ListViewItem(Convert.ToString(r["MaSV"]));
                    lvi.SubItems.Add(Convert.ToString(r["HoTen"]));
                    var ngay = r["NgaySinh"] == DBNull.Value ? "" : Convert.ToDateTime(r["NgaySinh"]).ToString("yyyy-MM-dd");
                    lvi.SubItems.Add(ngay);
                    lvi.SubItems.Add(Convert.ToString(r["GioiTinh"]));
                    lvi.SubItems.Add(Convert.ToString(r["Lop"]));
                    listView1.Items.Add(lvi);
                }

                _lblPage.Text = $"Trang {_currentPage} / {_totalPages} (Tổng: {_totalRows})";
                _btnPrev.Enabled = _currentPage > 1;
                _btnNext.Enabled = _currentPage < _totalPages;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu phân trang:\n" + ex.ToString());
            }
        }

        private void ListView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (listView1.SelectedItems.Count == 0) return;
                var item = listView1.SelectedItems[0];
                // SubItems: 0=MaSV,1=HoTen,2=NgaySinh,3=GioiTinh,4=Lop
                ma_sv.Text = item.SubItems.Count > 0 ? item.SubItems[0].Text : string.Empty;
                ho_ten.Text = item.SubItems.Count > 1 ? item.SubItems[1].Text : string.Empty;
                if (item.SubItems.Count > 2 && DateTime.TryParse(item.SubItems[2].Text, out var dt))
                    ngay_sinh.Value = dt;
                gioi_tinh.Text = item.SubItems.Count > 3 ? item.SubItems[3].Text : string.Empty;
                var lopValue = item.SubItems.Count > 4 ? item.SubItems[4].Text : string.Empty;
                try
                {
                    if (lop.Items.Count > 0)
                    {
                        lop.SelectedValue = lopValue;
                        // if not selected, set text
                        if (lop.SelectedIndex == -1) lop.Text = lopValue;
                    }
                    else
                    {
                        lop.Text = lopValue;
                    }
                }
                catch { lop.Text = lopValue; }

                // When a row is selected, disable adding and prevent changing ID
                try { this.them.Enabled = false; } catch { }
                try { this.ma_sv.ReadOnly = true; } catch { }
                try { this.sua.Enabled = true; } catch { }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi chọn sinh viên:\n" + ex.ToString());
            }
        }

        private void Sua_Click(object sender, EventArgs e)
        {
            try
            {
                var ma = ma_sv.Text.Trim();
                var ten = ho_ten.Text.Trim();
                var ns = ngay_sinh.Value.Date;
                var gt = gioi_tinh.Text.Trim();
                var malop = lop.SelectedValue != null ? lop.SelectedValue.ToString() : lop.Text.Trim();

                if (string.IsNullOrEmpty(ma))
                {
                    MessageBox.Show("Chọn một sinh viên để sửa.");
                    return;
                }

                var sql = "UPDATE SinhVien SET HoTen=@HoTen, NgaySinh=@NgaySinh, GioiTinh=@GioiTinh, Lop=@Lop, LopId=(SELECT Id FROM Lop WHERE MaLop=@Lop) WHERE MaSV=@MaSV";
                var pars = new System.Collections.Generic.Dictionary<string, object>
                {
                    {"@MaSV", ma},
                    {"@HoTen", ten},
                    {"@NgaySinh", ns},
                    {"@GioiTinh", string.IsNullOrEmpty(gt)? (object)DBNull.Value : gt},
                    {"@Lop", string.IsNullOrEmpty(malop)? (object)DBNull.Value : malop}
                };

                var rows = DatabaseHelper.ExecuteNonQuery(sql, pars);
                if (rows > 0)
                {
                    MessageBox.Show("Cập nhật sinh viên thành công.");
                    LoadStudentsPage(_currentPage);
                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật sinh viên:\n" + ex.ToString());
            }
        }

        private void Lam_moi_Click(object sender, EventArgs e)
        {
            try
            {
                ma_sv.Text = string.Empty;
                ho_ten.Text = string.Empty;
                gioi_tinh.Text = string.Empty;
                if (lop.Items.Count > 0) lop.SelectedIndex = -1;
                ma_sv.ReadOnly = false;
                them.Enabled = true;
                sua.Enabled = false;
            }
            catch { }
        }

        private void Xoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (listView1.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn một sinh viên để xóa.");
                    return;
                }

                var ma = listView1.SelectedItems[0].SubItems[0].Text;
                var dr = MessageBox.Show($"Bạn có chắc muốn xóa sinh viên {ma}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (dr != DialogResult.Yes) return;

                var sql = "DELETE FROM SinhVien WHERE MaSV=@MaSV";
                var pars = new System.Collections.Generic.Dictionary<string, object> { { "@MaSV", ma } };
                var rows = DatabaseHelper.ExecuteNonQuery(sql, pars);
                if (rows > 0)
                {
                    MessageBox.Show("Xóa sinh viên thành công.");
                    // refresh
                    LoadStudentsPage(_currentPage);
                    // reset form
                    Lam_moi_Click(null, EventArgs.Empty);
                }
                else
                {
                    MessageBox.Show("Xóa thất bại.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa sinh viên:\n" + ex.ToString());
            }
        }
    }
}
