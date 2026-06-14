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
        private PagingManager _pager;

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
            // wire existing paging buttons into pager in Load
            this.xoa.Click += Xoa_Click;
            this.lam_moi.Click += Lam_moi_Click;
            this.sua.Click += Sua_Click;
            this.lam_moi.Click += Lam_moi_Click;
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

                // setup pager using existing paging buttons and label11
                _pager = new PagingManager(
                    listView1,
                    input_timkiem,
                    null,
                    (search, offset, pageSize) =>
                    {
                        string where = string.IsNullOrEmpty(search) ? "" : $"WHERE MaSV LIKE '%{search.Replace("'","''")}%' OR HoTen LIKE '%{search.Replace("'","''")}%' OR Lop LIKE '%{search.Replace("'","''")}%'";
                        var sql = $"SELECT MaSV, HoTen, NgaySinh, GioiTinh, Lop FROM SinhVien {where} ORDER BY MaSV OFFSET {offset} ROWS FETCH NEXT {pageSize} ROWS ONLY";
                        return DatabaseHelper.GetDataTable(sql);
                    },
                    (search) =>
                    {
                        string where = string.IsNullOrEmpty(search) ? "" : $"WHERE MaSV LIKE '%{search.Replace("'","''")}%' OR HoTen LIKE '%{search.Replace("'","''")}%' OR Lop LIKE '%{search.Replace("'","''")}%'";
                        var sql = $"SELECT COUNT(*) FROM SinhVien {where}";
                        return DatabaseHelper.ExecuteScalarInt(sql);
                    },
                    10,
                    btn_dautrang, btn_tang1, btn_giam1, btn_cuoitrang, label11
                );
                _pager.Initialize();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi khởi tạo HOME_quanlysv:\n" + ex.ToString());
            }
        }

        private void Btn_timkiem_Click(object sender, EventArgs e)
        {
            if (_pager != null) _pager.Refresh();
        }

        // paging handled by PagingManager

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
                        if (lop.SelectedIndex == -1) lop.Text = lopValue;
                    }
                    else
                    {
                        lop.Text = lopValue;
                    }
                }
                catch { lop.Text = lopValue; }
                // disable add and lock ID, enable edit
                try { this.them.Enabled = false; } catch { }
                try { this.ma_sv.ReadOnly = true; } catch { }
                try { this.sua.Enabled = true; } catch { }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi chọn sinh viên ở HOME:\n" + ex.ToString());
            }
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
                    _pager?.Refresh();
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
                MessageBox.Show("Lỗi khi xóa sinh viên ở HOME:\n" + ex.ToString());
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
                    _pager?.Refresh();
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
    }
}
