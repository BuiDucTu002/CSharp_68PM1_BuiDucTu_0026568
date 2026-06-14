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
    public partial class FormDssv : Form
    {
        public FormDssv()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        public void SetData(System.Data.DataTable dt, string title = "DANH SÁCH SINH VIÊN")
        {
            try
            {
                if (!string.IsNullOrEmpty(title))
                    label1.Text = title;

                listView1.View = View.Details;
                listView1.FullRowSelect = true;
                listView1.Columns.Clear();

                foreach (System.Data.DataColumn c in dt.Columns)
                {
                    listView1.Columns.Add(c.ColumnName, 140);
                }

                listView1.Items.Clear();
                foreach (System.Data.DataRow r in dt.Rows)
                {
                    var lvi = new ListViewItem(Convert.ToString(r[0]));
                    for (int i = 1; i < dt.Columns.Count; i++)
                        lvi.SubItems.Add(Convert.ToString(r[i]));
                    listView1.Items.Add(lvi);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi hiển thị danh sách sinh viên:\n" + ex.ToString());
            }
        }
    }
}
