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
        public ucQuanlylop()
        {
            InitializeComponent();
            this.Load += ucQuanlylop_Load;
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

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

                var dt = DatabaseHelper.GetDataTable("SELECT Id, MaLop, TenLop, GhiChu FROM Lop");
                listView1.Items.Clear();
                foreach (System.Data.DataRow r in dt.Rows)
                {
                    var lvi = new ListViewItem(Convert.ToString(r["Id"]));
                    lvi.SubItems.Add(Convert.ToString(r["MaLop"]));
                    lvi.SubItems.Add(Convert.ToString(r["TenLop"]));
                    lvi.SubItems.Add(Convert.ToString(r["GhiChu"]));
                    listView1.Items.Add(lvi);
                }
            }
            catch (Exception ex)
            {
                // Show full exception to help debugging connection / SQL issues
                MessageBox.Show("Lỗi khi tải danh sách lớp:\n" + ex.ToString());
            }
        }
    }
}
