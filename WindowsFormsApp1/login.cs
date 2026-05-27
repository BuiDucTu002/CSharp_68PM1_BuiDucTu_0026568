using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }
        
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text;
            string password = textBox2.Text;
            // Keep existing local test credentials
            if ((username == "0026568@st.huce.edu.vn" && password == "0026568") || (username == "123" && password == "123"))
            {
                MessageBox.Show("Login successful!");
                HOME_quanlysv hom_quanlysv = new HOME_quanlysv();
                hom_quanlysv.Show();
                this.Hide();
                return;
            }

            // Otherwise try to authenticate by opening a SQL connection using entered credentials.
            try
            {
                // Get base configured connection string (contains Data Source and Initial Catalog)
                var baseCs = DatabaseHelper.GetConfiguredConnectionString();
                var builder = new SqlConnectionStringBuilder(baseCs);

                // set SQL authentication using provided username/password
                builder.IntegratedSecurity = false;
                builder.UserID = username;
                builder.Password = password;

                // try opening connection
                using (var conn = new SqlConnection(builder.ConnectionString))
                {
                    conn.Open();
                    // success: set override so rest of app uses this connection
                    DatabaseHelper.ConnectionStringOverride = builder.ConnectionString;
                }

                MessageBox.Show("Login successful (DB connection)");
                HOME_quanlysv hom = new HOME_quanlysv();
                hom.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login failed:\n" + ex.ToString());
            }
        }
    }
}
