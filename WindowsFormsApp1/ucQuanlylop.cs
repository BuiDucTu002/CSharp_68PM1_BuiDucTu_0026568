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
            // wire update/delete/refresh buttons if present
            try { this.button3.Click += Sua_Click; } catch { }
            try { this.sua.Click += Sua_Click; } catch { }
            try { this.button2.Click += Xoa_Click; } catch { }
            try { this.xoa.Click += Xoa_Click; } catch { }
            try { this.button1.Click += Lam_moi_Click; } catch { }
            try { this.lam_moi.Click += Lam_moi_Click; } catch { }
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
                // when selected, disable add and enable edit/delete, lock ID
                try { this.them.Enabled = false; } catch { }
                try { this.button4.Enabled = false; } catch { }
                try { this.textBox4.ReadOnly = true; } catch { }
                try { this.sua.Enabled = true; } catch { }
                try { this.button3.Enabled = true; } catch { }
                try { this.xoa.Enabled = true; } catch { }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi chọn lớp học:\n" + ex.ToString());
            }
        }

        private void Sua_Click(object sender, EventArgs e)
        {
            try
            {
                // Id in textBox4
                if (string.IsNullOrEmpty(textBox4.Text))
                {
                    MessageBox.Show("Vui lòng chọn lớp để sửa.");
                    return;
                }

                if (!int.TryParse(textBox4.Text.Trim(), out var id))
                {
                    MessageBox.Show("Id lớp không hợp lệ.");
                    return;
                }

                var ma = textBox3.Text.Trim();
                var ten = textBox1.Text.Trim();
                var ghichu = textBox2.Text.Trim();

                if (string.IsNullOrEmpty(ma) || string.IsNullOrEmpty(ten))
                {
                    MessageBox.Show("Mã lớp và Tên lớp không được để trống.");
                    return;
                }

                var sql = "UPDATE Lop SET MaLop=@MaLop, TenLop=@TenLop, GhiChu=@GhiChu WHERE Id=@Id";
                var pars = new System.Collections.Generic.Dictionary<string, object>
                {
                    {"@MaLop", ma},
                    {"@TenLop", ten},
                    {"@GhiChu", string.IsNullOrEmpty(ghichu)? (object)DBNull.Value : ghichu},
                    {"@Id", id}
                };

                var rows = DatabaseHelper.ExecuteNonQuery(sql, pars);
                if (rows > 0)
                {
                    MessageBox.Show("Cập nhật lớp thành công.");
                    _pager?.Refresh();
                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật lớp học:\n" + ex.ToString());
            }
        }

        private void Xoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (listView1.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn lớp để xóa.");
                    return;
                }

                var idText = listView1.SelectedItems[0].SubItems[0].Text;
                if (!int.TryParse(idText, out var id))
                {
                    MessageBox.Show("Id lớp không hợp lệ.");
                    return;
                }

                var ma = listView1.SelectedItems[0].SubItems[1].Text;
                var dr = MessageBox.Show($"Bạn có chắc muốn xóa lớp {ma}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (dr != DialogResult.Yes) return;

                var sql = "DELETE FROM Lop WHERE Id=@Id";
                var pars = new System.Collections.Generic.Dictionary<string, object> { { "@Id", id } };
                var rows = DatabaseHelper.ExecuteNonQuery(sql, pars);
                if (rows > 0)
                {
                    MessageBox.Show("Xóa lớp thành công.");
                    _pager?.Refresh();
                    Lam_moi_Click(null, EventArgs.Empty);
                }
                else
                {
                    MessageBox.Show("Xóa thất bại.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa lớp học:\n" + ex.ToString());
            }
        }

        private void Lam_moi_Click(object sender, EventArgs e)
        {
            try
            {
                textBox4.Text = string.Empty;
                textBox3.Text = string.Empty;
                textBox1.Text = string.Empty;
                textBox2.Text = string.Empty;
                try { this.them.Enabled = true; } catch { }
                try { this.button4.Enabled = true; } catch { }
                try { this.textBox4.ReadOnly = false; } catch { }
                try { this.sua.Enabled = false; } catch { }
                try { this.button3.Enabled = false; } catch { }
                try { this.xoa.Enabled = false; } catch { }
            }
            catch { }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                string ma = null;
                if (listView1.SelectedItems.Count > 0)
                    ma = listView1.SelectedItems[0].SubItems.Count > 1 ? listView1.SelectedItems[0].SubItems[1].Text : null;
                if (string.IsNullOrEmpty(ma))
                    ma = textBox3.Text.Trim();

                if (string.IsNullOrEmpty(ma))
                {
                    MessageBox.Show("Vui lòng chọn hoặc nhập Mã lớp để xem danh sách sinh viên.");
                    return;
                }

                var sql = "SELECT MaSV, HoTen, NgaySinh, GioiTinh, Lop FROM SinhVien WHERE Lop = @MaLop ORDER BY MaSV";
                var pars = new System.Collections.Generic.Dictionary<string, object> { { "@MaLop", ma } };
                var dt = DatabaseHelper.GetDataTable(sql, pars);

                var frm = new FormDssv();
                frm.SetData(dt, $"DANH SÁCH SINH VIÊN LỚP {ma}");
                frm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi hiển thị danh sách sinh viên cho lớp:\n" + ex.ToString());
            }
        }
    }
}
