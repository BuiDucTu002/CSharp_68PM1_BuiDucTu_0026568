namespace WindowsFormsApp1
{
    partial class Form3
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btn_giam1 = new System.Windows.Forms.Button();
            this.btn_cuoitrang = new System.Windows.Forms.Button();
            this.btn_dautrang = new System.Windows.Forms.Button();
            this.btn_tang1 = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.listView1 = new System.Windows.Forms.ListView();
            this.label3 = new System.Windows.Forms.Label();
            this.input_timkiem = new System.Windows.Forms.TextBox();
            this.btn_timkiem = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label_dangxuat = new System.Windows.Forms.Label();
            this.label_quanlylop = new System.Windows.Forms.Label();
            this.label_quanlysv = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lam_moi = new System.Windows.Forms.Button();
            this.xoa = new System.Windows.Forms.Button();
            this.sua = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.them = new System.Windows.Forms.Button();
            this.ho_ten = new System.Windows.Forms.TextBox();
            this.ma_sv = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_giam1
            // 
            this.btn_giam1.Location = new System.Drawing.Point(567, 402);
            this.btn_giam1.Name = "btn_giam1";
            this.btn_giam1.Size = new System.Drawing.Size(50, 37);
            this.btn_giam1.TabIndex = 23;
            this.btn_giam1.Text = ">";
            this.btn_giam1.UseVisualStyleBackColor = true;
            // 
            // btn_cuoitrang
            // 
            this.btn_cuoitrang.Location = new System.Drawing.Point(623, 402);
            this.btn_cuoitrang.Name = "btn_cuoitrang";
            this.btn_cuoitrang.Size = new System.Drawing.Size(50, 37);
            this.btn_cuoitrang.TabIndex = 22;
            this.btn_cuoitrang.Text = ">>";
            this.btn_cuoitrang.UseVisualStyleBackColor = true;
            // 
            // btn_dautrang
            // 
            this.btn_dautrang.Location = new System.Drawing.Point(331, 402);
            this.btn_dautrang.Name = "btn_dautrang";
            this.btn_dautrang.Size = new System.Drawing.Size(50, 37);
            this.btn_dautrang.TabIndex = 21;
            this.btn_dautrang.Text = "<<";
            this.btn_dautrang.UseVisualStyleBackColor = true;
            // 
            // btn_tang1
            // 
            this.btn_tang1.Location = new System.Drawing.Point(387, 402);
            this.btn_tang1.Name = "btn_tang1";
            this.btn_tang1.Size = new System.Drawing.Size(50, 37);
            this.btn_tang1.TabIndex = 20;
            this.btn_tang1.Text = "<";
            this.btn_tang1.UseVisualStyleBackColor = true;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(453, 414);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(98, 13);
            this.label11.TabIndex = 19;
            this.label11.Text = "Trang 1/1 | bản ghi";
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.listView1);
            this.panel3.Controls.Add(this.label3);
            this.panel3.Controls.Add(this.input_timkiem);
            this.panel3.Controls.Add(this.btn_timkiem);
            this.panel3.Location = new System.Drawing.Point(245, 41);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(542, 355);
            this.panel3.TabIndex = 18;
            // 
            // listView1
            // 
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(6, 39);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(533, 308);
            this.listView1.TabIndex = 0;
            this.listView1.UseCompatibleStateImageBehavior = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(18, 7);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(174, 13);
            this.label3.TabIndex = 10;
            this.label3.Text = "Tìm kiếm sinh viên (tên, MSSV ,lớp)";
            // 
            // input_timkiem
            // 
            this.input_timkiem.Location = new System.Drawing.Point(195, 6);
            this.input_timkiem.Name = "input_timkiem";
            this.input_timkiem.Size = new System.Drawing.Size(177, 20);
            this.input_timkiem.TabIndex = 9;
            // 
            // btn_timkiem
            // 
            this.btn_timkiem.Location = new System.Drawing.Point(378, 6);
            this.btn_timkiem.Name = "btn_timkiem";
            this.btn_timkiem.Size = new System.Drawing.Size(75, 23);
            this.btn_timkiem.TabIndex = 8;
            this.btn_timkiem.Text = "tìm kiếm";
            this.btn_timkiem.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.label_dangxuat);
            this.panel2.Controls.Add(this.label_quanlylop);
            this.panel2.Controls.Add(this.label_quanlysv);
            this.panel2.Location = new System.Drawing.Point(12, 11);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(776, 17);
            this.panel2.TabIndex = 17;
            // 
            // label_dangxuat
            // 
            this.label_dangxuat.AutoSize = true;
            this.label_dangxuat.ForeColor = System.Drawing.Color.Red;
            this.label_dangxuat.ImageAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.label_dangxuat.Location = new System.Drawing.Point(211, 0);
            this.label_dangxuat.Name = "label_dangxuat";
            this.label_dangxuat.Size = new System.Drawing.Size(56, 13);
            this.label_dangxuat.TabIndex = 13;
            this.label_dangxuat.Text = "Đăng xuất";
            // 
            // label_quanlylop
            // 
            this.label_quanlylop.AutoSize = true;
            this.label_quanlylop.ImageAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.label_quanlylop.Location = new System.Drawing.Point(109, 0);
            this.label_quanlylop.Name = "label_quanlylop";
            this.label_quanlylop.Size = new System.Drawing.Size(81, 13);
            this.label_quanlylop.TabIndex = 12;
            this.label_quanlylop.Text = "Quản lý lớp học";
            // 
            // label_quanlysv
            // 
            this.label_quanlysv.AutoSize = true;
            this.label_quanlysv.ImageAlign = System.Drawing.ContentAlignment.BottomRight;
            this.label_quanlysv.Location = new System.Drawing.Point(0, 0);
            this.label_quanlysv.Name = "label_quanlysv";
            this.label_quanlysv.Size = new System.Drawing.Size(88, 13);
            this.label_quanlysv.TabIndex = 11;
            this.label_quanlysv.Text = "Quản lý sinh viên";
            this.label_quanlysv.Click += new System.EventHandler(this.label_quanlysv_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.textBox2);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.textBox1);
            this.panel1.Controls.Add(this.lam_moi);
            this.panel1.Controls.Add(this.xoa);
            this.panel1.Controls.Add(this.sua);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.them);
            this.panel1.Controls.Add(this.ho_ten);
            this.panel1.Controls.Add(this.ma_sv);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(12, 41);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(227, 355);
            this.panel1.TabIndex = 16;
            // 
            // lam_moi
            // 
            this.lam_moi.Location = new System.Drawing.Point(112, 314);
            this.lam_moi.Name = "lam_moi";
            this.lam_moi.Size = new System.Drawing.Size(81, 33);
            this.lam_moi.TabIndex = 17;
            this.lam_moi.Text = "Làm mới";
            this.lam_moi.UseVisualStyleBackColor = true;
            // 
            // xoa
            // 
            this.xoa.BackColor = System.Drawing.Color.Red;
            this.xoa.Location = new System.Drawing.Point(7, 314);
            this.xoa.Name = "xoa";
            this.xoa.Size = new System.Drawing.Size(81, 33);
            this.xoa.TabIndex = 16;
            this.xoa.Text = "Xóa";
            this.xoa.UseVisualStyleBackColor = false;
            // 
            // sua
            // 
            this.sua.BackColor = System.Drawing.Color.Cyan;
            this.sua.Location = new System.Drawing.Point(112, 275);
            this.sua.Name = "sua";
            this.sua.Size = new System.Drawing.Size(81, 33);
            this.sua.TabIndex = 15;
            this.sua.Text = "Sửa";
            this.sua.UseVisualStyleBackColor = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(5, 137);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(43, 13);
            this.label6.TabIndex = 13;
            this.label6.Text = "Tên lớp";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(4, 85);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(39, 13);
            this.label4.TabIndex = 11;
            this.label4.Text = "Mã lớp";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // them
            // 
            this.them.BackColor = System.Drawing.Color.SpringGreen;
            this.them.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.them.Location = new System.Drawing.Point(7, 275);
            this.them.Name = "them";
            this.them.Size = new System.Drawing.Size(81, 33);
            this.them.TabIndex = 7;
            this.them.Text = "Thêm";
            this.them.UseVisualStyleBackColor = false;
            // 
            // ho_ten
            // 
            this.ho_ten.Location = new System.Drawing.Point(7, 101);
            this.ho_ten.Name = "ho_ten";
            this.ho_ten.Size = new System.Drawing.Size(211, 20);
            this.ho_ten.TabIndex = 3;
            // 
            // ma_sv
            // 
            this.ma_sv.Location = new System.Drawing.Point(7, 56);
            this.ma_sv.Name = "ma_sv";
            this.ma_sv.Size = new System.Drawing.Size(211, 20);
            this.ma_sv.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ImageAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.label2.Location = new System.Drawing.Point(4, 39);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(18, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "ID";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Thông tin lớp";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(7, 153);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(211, 20);
            this.textBox1.TabIndex = 18;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(7, 204);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(211, 20);
            this.textBox2.TabIndex = 20;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(5, 188);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(44, 13);
            this.label5.TabIndex = 19;
            this.label5.Text = "Ghi chú";
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btn_giam1);
            this.Controls.Add(this.btn_cuoitrang);
            this.Controls.Add(this.btn_dautrang);
            this.Controls.Add(this.btn_tang1);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "Form3";
            this.Text = "Form3";
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_giam1;
        private System.Windows.Forms.Button btn_cuoitrang;
        private System.Windows.Forms.Button btn_dautrang;
        private System.Windows.Forms.Button btn_tang1;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox input_timkiem;
        private System.Windows.Forms.Button btn_timkiem;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label_dangxuat;
        private System.Windows.Forms.Label label_quanlylop;
        private System.Windows.Forms.Label label_quanlysv;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button lam_moi;
        private System.Windows.Forms.Button xoa;
        private System.Windows.Forms.Button sua;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button them;
        private System.Windows.Forms.TextBox ho_ten;
        private System.Windows.Forms.TextBox ma_sv;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label label5;
    }
}