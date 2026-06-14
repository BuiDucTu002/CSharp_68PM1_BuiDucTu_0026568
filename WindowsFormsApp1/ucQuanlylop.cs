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
    public partial class ucQuanlylop : UserControl
    {
        private int _pageSize = 10;
        private int _currentPage = 1;
        private int _totalRows = 0;
        private int _totalPages = 0;
        private Button _btnPrev;
        private Button _btnNext;
        private Label _lblPage;
        private string _currentSearch = string.Empty;
        public ucQuanlylop()
        {
            InitializeComponent();
            this.Load += ucQuanlylop_Load;
            this.btn_timkiem.Click += btn_timkiem_Click;
            // wire add button (panel2) and add button in panel4 if present
            try { this.button4.Click += Them_Click; } catch { }
            try { this.them.Click += Them_Click; } catch { }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Them_Click(object sender, EventArgs e)
        {
            try
            {
                // panel2 textboxes: textBox3 = MaLop, textBox1 = TenLop, textBox2 = GhiChu
                var ma = textBox3.Text.Trim();
                var ten = textBox1.Text.Trim();
                var ghichu = textBox2.Text.Trim();

                if (string.IsNullOrEmpty(ma) || string.IsNullOrEmpty(ten))
                {
                    MessageBox.Show("Mã lớp và Tên lớp không được để trống.");
                    return;
                }

                var sql = "INSERT INTO Lop (MaLop, TenLop, GhiChu) VALUES (@MaLop, @TenLop, @GhiChu)";
                var pars = new System.Collections.Generic.Dictionary<string, object>
                {
                    {"@MaLop", ma},
                    {"@TenLop", ten},
                    {"@GhiChu", string.IsNullOrEmpty(ghichu)? (object)DBNull.Value : ghichu}
                };

                var rows = DatabaseHelper.ExecuteNonQuery(sql, pars);
                if (rows > 0)
                {
                    MessageBox.Show("Thêm lớp học thành công.");
                    LoadClassesPage(_currentPage);
                }
                else
                {
                    MessageBox.Show("Thêm lớp học thất bại.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm lớp học:\n" + ex.ToString());
            }
        }

        private void ucQuanlylop_Load(object sender, EventArgs e)
        {
            try
            {
                listView1.View = View.Details;
                listView1.FullRowSelect = true;
                listView1.Columns.Clear();
                listView1.Columns.Add("ID", 60);
                listView1.Columns.Add("Mã lớp", 100);
                listView1.Columns.Add("Tên lớp", 180);
                listView1.Columns.Add("Ghi chú", 200);
                SetupPagingControls();
                LoadClassesPage(_currentPage);
            }
            catch (Exception ex)
            {
                // Show full exception to help debugging connection / SQL issues
                MessageBox.Show("Lỗi khi tải danh sách lớp:\n" + ex.ToString());
            }
        }

        private void btn_timkiem_Click(object sender, EventArgs e)
        {
            _currentSearch = input_timkiem.Text.Trim();
            _currentPage = 1;
            LoadClassesPage(_currentPage);
        }

        private void SetupPagingControls()
        {
            if (_btnPrev != null) return;
            _btnPrev = new Button { Text = "<<", Width = 40 };
            _btnNext = new Button { Text = ">>", Width = 40 };
            _lblPage = new Label { AutoSize = true };
            _btnPrev.Click += (s, e) => { if (_currentPage > 1) { _currentPage--; LoadClassesPage(_currentPage); } };
            _btnNext.Click += (s, e) => { if (_currentPage < _totalPages) { _currentPage++; LoadClassesPage(_currentPage); } };
            int y = listView1.Bottom + 5;
            _btnPrev.Location = new Point(listView1.Left, y);
            _lblPage.Location = new Point(listView1.Left + 50, y + 6);
            _btnNext.Location = new Point(listView1.Left + 150, y);
            panel1.Controls.Add(_btnPrev);
            panel1.Controls.Add(_lblPage);
            panel1.Controls.Add(_btnNext);
        }

        private void LoadClassesPage(int page)
        {
            try
            {
                string where = "";
                if (!string.IsNullOrEmpty(_currentSearch))
                {
                    var s = _currentSearch.Replace("'", "''");
                    where = $"WHERE MaLop LIKE '%{s}%' OR TenLop LIKE '%{s}%'";
                }

                var countSql = $"SELECT COUNT(*) FROM Lop {where}";
                _totalRows = DatabaseHelper.ExecuteScalarInt(countSql);
                _totalPages = (_totalRows + _pageSize - 1) / _pageSize;
                if (_totalPages == 0) _totalPages = 1;
                if (page < 1) page = 1;
                if (page > _totalPages) page = _totalPages;
                _currentPage = page;

                int offset = (page - 1) * _pageSize;
                var sql = $"SELECT Id, MaLop, TenLop, GhiChu FROM Lop {where} ORDER BY Id OFFSET {offset} ROWS FETCH NEXT {_pageSize} ROWS ONLY";

                var dt = DatabaseHelper.GetDataTable(sql);
                listView1.Items.Clear();
                foreach (System.Data.DataRow r in dt.Rows)
                {
                    var lvi = new ListViewItem(Convert.ToString(r["Id"]));
                    lvi.SubItems.Add(Convert.ToString(r["MaLop"]));
                    lvi.SubItems.Add(Convert.ToString(r["TenLop"]));
                    lvi.SubItems.Add(Convert.ToString(r["GhiChu"]));
                    listView1.Items.Add(lvi);
                }

                _lblPage.Text = $"Trang {_currentPage} / {_totalPages} (Tổng: {_totalRows})";
                _btnPrev.Enabled = _currentPage > 1;
                _btnNext.Enabled = _currentPage < _totalPages;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu lớp phân trang:\n" + ex.ToString());
            }
        }
    }
}
