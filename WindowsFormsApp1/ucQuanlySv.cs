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
        public ucQuanlySv()
        {
            InitializeComponent();
            this.Load += ucQuanlySv_Load;
        }

        private void btn_timkiem_Click(object sender, EventArgs e)
        {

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

                // load students
                var dt = DatabaseHelper.GetDataTable("SELECT MaSV, HoTen, NgaySinh, GioiTinh, Lop FROM SinhVien");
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
    }
}
