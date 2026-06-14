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
    public partial class HOME_quanlysv : Form
    {
        private const bool V = true;
        private int _pageSize = 10;
        private int _currentPage = 1;
        private int _totalRows = 0;
        private int _totalPages = 0;
        private string _currentSearch = string.Empty;

        private void addUserControl(UserControl userControl)
        {
            userControl.Dock = DockStyle.Fill;

            panel1.Controls.Clear();

            panel1.Controls.Add(userControl);

            userControl.BringToFront();
        }
        public HOME_quanlysv()
        {
            InitializeComponent();
            this.Load += HOME_quanlysv_Load;
            this.btn_timkiem.Click += Btn_timkiem_Click;
            this.btn_dautrang.Click += Btn_dautrang_Click;
            this.btn_tang1.Click += Btn_tang1_Click;
            this.btn_giam1.Click += Btn_giam1_Click;
            this.btn_cuoitrang.Click += Btn_cuoitrang_Click;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {
            ucQuanlySv uc = new ucQuanlySv();
            addUserControl(uc);
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {

        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label_quanlylop_Click(object sender, EventArgs e)
        {
           
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label_dangxuat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                login frmLogin = new login();
                frmLogin.Show();

                this.Close();
            }
        }

        private void input_timkiem_TextChanged(object sender, EventArgs e)
        {

        }
        private void label3_Click_1(object sender, EventArgs e)
        {

        }

        private void HOME_quanlysv_Load(object sender, EventArgs e)
        {
            try
            {
                // configure list view columns
                listView1.View = View.Details;
                listView1.FullRowSelect = true;
                listView1.Columns.Clear();
                listView1.Columns.Add("MSSV", 100);
                listView1.Columns.Add("Họ tên", 200);
                listView1.Columns.Add("Ngày sinh", 100);
                listView1.Columns.Add("Giới tính", 80);
                listView1.Columns.Add("Lớp", 80);

                // load classes for left panel combo
                var dtLop = DatabaseHelper.GetDataTable("SELECT MaLop, TenLop FROM Lop");
                lop.DisplayMember = "TenLop";
                lop.ValueMember = "MaLop";
                lop.DataSource = dtLop;

                // initial load
                _currentPage = 1;
                LoadStudentsPage(_currentPage);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi khởi tạo HOME_quanlysv:\n" + ex.ToString());
            }
        }

        private void Btn_timkiem_Click(object sender, EventArgs e)
        {
            _currentSearch = input_timkiem.Text.Trim();
            _currentPage = 1;
            LoadStudentsPage(_currentPage);
        }

        private void Btn_dautrang_Click(object sender, EventArgs e)
        {
            _currentPage = 1;
            LoadStudentsPage(_currentPage);
        }

        private void Btn_tang1_Click(object sender, EventArgs e)
        {
            if (_currentPage > 1)
            {
                _currentPage--;
                LoadStudentsPage(_currentPage);
            }
        }

        private void Btn_giam1_Click(object sender, EventArgs e)
        {
            if (_currentPage < _totalPages)
            {
                _currentPage++;
                LoadStudentsPage(_currentPage);
            }
        }

        private void Btn_cuoitrang_Click(object sender, EventArgs e)
        {
            _currentPage = _totalPages > 0 ? _totalPages : 1;
            LoadStudentsPage(_currentPage);
        }

        private void LoadStudentsPage(int page)
        {
            try
            {
                string where = "";
                if (!string.IsNullOrEmpty(_currentSearch))
                {
                    var s = _currentSearch.Replace("'", "''");
                    where = $"WHERE MaSV LIKE '%{s}%' OR HoTen LIKE '%{s}%' OR Lop LIKE '%{s}%'";
                }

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

                label11.Text = $"Trang {_currentPage}/{_totalPages} | Tổng: {_totalRows} bản ghi";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách sinh viên:\n" + ex.ToString());
            }
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void quảnLýSinhViênToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void quảnLýSinhViênToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ucQuanlySv uc = new ucQuanlySv();
            addUserControl(uc);
        }

        private void quảnLýLớpHọcToolStripMenuItem_Click(object sender, EventArgs e)
        {
  
            ucQuanlylop uc = new ucQuanlylop();
            addUserControl(uc);
        }

        private void listView1_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }
    }
}
