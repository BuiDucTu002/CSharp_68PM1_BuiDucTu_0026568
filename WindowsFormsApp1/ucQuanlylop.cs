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
        private PagingManager _pager;
        public ucQuanlylop()
        {
            InitializeComponent();
            this.Load += ucQuanlylop_Load;
            this.btn_timkiem.Click += btn_timkiem_Click;
            // wire add button (panel2) and add button in panel4 if present
            try { this.button4.Click += Them_Click; } catch { }
            try { this.them.Click += Them_Click; } catch { }
            this.listView1.SelectedIndexChanged += ListView1_SelectedIndexChanged;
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
                    _pager?.Refresh();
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

                // Setup paging manager for Lop
                _pager = new PagingManager(
                    listView1,
                    input_timkiem,
                    panel1,
                    // dataQuery: (search, offset, pageSize)
                    (search, offset, pageSize) =>
                    {
                        string where = string.IsNullOrEmpty(search) ? "" : $"WHERE MaLop LIKE '%{search.Replace("'","''")}%' OR TenLop LIKE '%{search.Replace("'","''")}%'";
                        var sql = $"SELECT Id, MaLop, TenLop, GhiChu FROM Lop {where} ORDER BY Id OFFSET {offset} ROWS FETCH NEXT {pageSize} ROWS ONLY";
                        return DatabaseHelper.GetDataTable(sql);
                    },
                    // countQuery
                    (search) =>
                    {
                        string where = string.IsNullOrEmpty(search) ? "" : $"WHERE MaLop LIKE '%{search.Replace("'","''")}%' OR TenLop LIKE '%{search.Replace("'","''")}%'";
                        var sql = $"SELECT COUNT(*) FROM Lop {where}";
                        return DatabaseHelper.ExecuteScalarInt(sql);
                    },
                    10
                );
                _pager.Initialize();
            }
            catch (Exception ex)
            {
                // Show full exception to help debugging connection / SQL issues
                MessageBox.Show("Lỗi khi tải danh sách lớp:\n" + ex.ToString());
            }
        }

        private void btn_timkiem_Click(object sender, EventArgs e)
        {
            if (_pager != null)
                _pager.Refresh();
        }

        // paging is handled by PagingManager now

        private void ListView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (listView1.SelectedItems.Count == 0) return;
                var item = listView1.SelectedItems[0];
                // SubItems: 0=Id,1=MaLop,2=TenLop,3=GhiChu
                textBox4.Text = item.SubItems.Count > 0 ? item.SubItems[0].Text : string.Empty; // ID field (if used)
                textBox3.Text = item.SubItems.Count > 1 ? item.SubItems[1].Text : string.Empty; // MaLop
                textBox1.Text = item.SubItems.Count > 2 ? item.SubItems[2].Text : string.Empty; // TenLop
                textBox2.Text = item.SubItems.Count > 3 ? item.SubItems[3].Text : string.Empty; // GhiChu
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi chọn lớp học:\n" + ex.ToString());
            }
        }
    }
}
