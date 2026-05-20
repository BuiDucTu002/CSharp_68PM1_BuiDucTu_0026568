namespace WindowsFormsApp1
{
    partial class ucQuanlySv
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.listView1 = new System.Windows.Forms.ListView();
            this.label3 = new System.Windows.Forms.Label();
            this.input_timkiem = new System.Windows.Forms.TextBox();
            this.btn_timkiem = new System.Windows.Forms.Button();
            this.panel4 = new System.Windows.Forms.Panel();
            this.lam_moi = new System.Windows.Forms.Button();
            this.xoa = new System.Windows.Forms.Button();
            this.sua = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.them = new System.Windows.Forms.Button();
            this.lop = new System.Windows.Forms.ComboBox();
            this.gioi_tinh = new System.Windows.Forms.ComboBox();
            this.ngay_sinh = new System.Windows.Forms.DateTimePicker();
            this.ho_ten = new System.Windows.Forms.TextBox();
            this.ma_sv = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.panel4);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(793, 360);
            this.panel1.TabIndex = 17;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.listView1);
            this.panel3.Controls.Add(this.label3);
            this.panel3.Controls.Add(this.input_timkiem);
            this.panel3.Controls.Add(this.btn_timkiem);
            this.panel3.Location = new System.Drawing.Point(242, 3);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(542, 355);
            this.panel3.TabIndex = 4;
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
            this.label3.Location = new System.Drawing.Point(13, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(174, 13);
            this.label3.TabIndex = 10;
            this.label3.Text = "Tìm kiếm sinh viên (tên, MSSV ,lớp)";
            // 
            // input_timkiem
            // 
            this.input_timkiem.Location = new System.Drawing.Point(232, 6);
            this.input_timkiem.Name = "input_timkiem";
            this.input_timkiem.Size = new System.Drawing.Size(158, 20);
            this.input_timkiem.TabIndex = 9;
            // 
            // btn_timkiem
            // 
            this.btn_timkiem.Location = new System.Drawing.Point(396, 6);
            this.btn_timkiem.Name = "btn_timkiem";
            this.btn_timkiem.Size = new System.Drawing.Size(75, 23);
            this.btn_timkiem.TabIndex = 8;
            this.btn_timkiem.Text = "tìm kiếm";
            this.btn_timkiem.UseVisualStyleBackColor = true;
            this.btn_timkiem.Click += new System.EventHandler(this.btn_timkiem_Click);
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.lam_moi);
            this.panel4.Controls.Add(this.xoa);
            this.panel4.Controls.Add(this.sua);
            this.panel4.Controls.Add(this.label7);
            this.panel4.Controls.Add(this.label6);
            this.panel4.Controls.Add(this.label5);
            this.panel4.Controls.Add(this.label4);
            this.panel4.Controls.Add(this.them);
            this.panel4.Controls.Add(this.lop);
            this.panel4.Controls.Add(this.gioi_tinh);
            this.panel4.Controls.Add(this.ngay_sinh);
            this.panel4.Controls.Add(this.ho_ten);
            this.panel4.Controls.Add(this.ma_sv);
            this.panel4.Controls.Add(this.label2);
            this.panel4.Controls.Add(this.label1);
            this.panel4.Location = new System.Drawing.Point(9, 3);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(227, 355);
            this.panel4.TabIndex = 3;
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
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(4, 232);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(25, 13);
            this.label7.TabIndex = 14;
            this.label7.Text = "Lớp";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(4, 182);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(47, 13);
            this.label6.TabIndex = 13;
            this.label6.Text = "Giới tính";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(4, 128);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(54, 13);
            this.label5.TabIndex = 12;
            this.label5.Text = "Ngày sinh";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(4, 85);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(39, 13);
            this.label4.TabIndex = 11;
            this.label4.Text = "Họ tên";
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
            // lop
            // 
            this.lop.FormattingEnabled = true;
            this.lop.Location = new System.Drawing.Point(7, 248);
            this.lop.Name = "lop";
            this.lop.Size = new System.Drawing.Size(211, 21);
            this.lop.TabIndex = 6;
            // 
            // gioi_tinh
            // 
            this.gioi_tinh.FormattingEnabled = true;
            this.gioi_tinh.Location = new System.Drawing.Point(7, 198);
            this.gioi_tinh.Name = "gioi_tinh";
            this.gioi_tinh.Size = new System.Drawing.Size(211, 21);
            this.gioi_tinh.TabIndex = 5;
            // 
            // ngay_sinh
            // 
            this.ngay_sinh.Location = new System.Drawing.Point(7, 144);
            this.ngay_sinh.Name = "ngay_sinh";
            this.ngay_sinh.Size = new System.Drawing.Size(211, 20);
            this.ngay_sinh.TabIndex = 4;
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
            this.label2.Size = new System.Drawing.Size(67, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Mã sinh viên";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.22642F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(181, 22);
            this.label1.TabIndex = 0;
            this.label1.Text = "Thông tin sinh viên";
            // 
            // ucQuanlySv
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Name = "ucQuanlySv";
            this.Size = new System.Drawing.Size(791, 358);
            this.panel1.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox input_timkiem;
        private System.Windows.Forms.Button btn_timkiem;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button lam_moi;
        private System.Windows.Forms.Button xoa;
        private System.Windows.Forms.Button sua;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button them;
        private System.Windows.Forms.ComboBox lop;
        private System.Windows.Forms.ComboBox gioi_tinh;
        private System.Windows.Forms.DateTimePicker ngay_sinh;
        private System.Windows.Forms.TextBox ho_ten;
        private System.Windows.Forms.TextBox ma_sv;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
    }
}
