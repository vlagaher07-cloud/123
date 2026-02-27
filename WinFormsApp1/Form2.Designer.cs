
namespace WinFormsApp1
{
    partial class Form2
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
            flowLayoutPanel1 = new FlowLayoutPanel();
            txtSearch = new TextBox();
            cmbSort = new ComboBox();
            ФИО = new Label();
            button1 = new Button();
            btnDelete = new Button();
            btnAdd = new Button();
            btnEdit = new Button();
            panel1 = new Panel();
            button2 = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.BackColor = Color.FromArgb(255, 255, 192);
            flowLayoutPanel1.FlowDirection = FlowDirection.BottomUp;
            flowLayoutPanel1.Location = new Point(0, 204);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(970, 373);
            flowLayoutPanel1.TabIndex = 1;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.MistyRose;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Location = new Point(601, 77);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(147, 23);
            txtSearch.TabIndex = 1;
            // 
            // cmbSort
            // 
            cmbSort.BackColor = Color.MistyRose;
            cmbSort.FlatStyle = FlatStyle.Popup;
            cmbSort.FormattingEnabled = true;
            cmbSort.Items.AddRange(new object[] { "По возрастанию цены", "По убыванию цены" });
            cmbSort.Location = new Point(601, 44);
            cmbSort.Name = "cmbSort";
            cmbSort.Size = new Size(147, 23);
            cmbSort.TabIndex = 2;
            // 
            // ФИО
            // 
            ФИО.AutoSize = true;
            ФИО.BackColor = Color.FromArgb(255, 224, 192);
            ФИО.ForeColor = Color.Black;
            ФИО.Location = new Point(456, 186);
            ФИО.Name = "ФИО";
            ФИО.Size = new Size(34, 15);
            ФИО.TabIndex = 4;
            ФИО.Text = "ФИО";
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(255, 224, 192);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button1.ForeColor = Color.Black;
            button1.Location = new Point(108, 45);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 5;
            button1.Text = "НАЗАД";
            button1.UseVisualStyleBackColor = false;
            button1.TextChanged += btnExit_Click;
            button1.Click += btnExit_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(255, 224, 192);
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDelete.ForeColor = Color.Black;
            btnDelete.Location = new Point(215, 45);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(147, 23);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "УДАЛИТЬ";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(255, 224, 192);
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAdd.ForeColor = Color.Black;
            btnAdd.Location = new Point(384, 75);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(147, 26);
            btnAdd.TabIndex = 7;
            btnAdd.Text = "ДОБАВИТЬ";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.FromArgb(255, 224, 192);
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEdit.ForeColor = Color.Black;
            btnEdit.Location = new Point(215, 77);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(147, 23);
            btnEdit.TabIndex = 8;
            btnEdit.Text = "РЕДАКТИРОВАТЬ";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Yellow;
            panel1.Controls.Add(button2);
            panel1.Controls.Add(ФИО);
            panel1.Controls.Add(btnEdit);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(btnDelete);
            panel1.Controls.Add(cmbSort);
            panel1.Controls.Add(btnAdd);
            panel1.Controls.Add(txtSearch);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(970, 577);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(255, 224, 192);
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button2.ForeColor = Color.Black;
            button2.Location = new Point(384, 45);
            button2.Name = "button2";
            button2.Size = new Size(147, 23);
            button2.TabIndex = 9;
            button2.Text = "ЗАКАЗЫ";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MistyRose;
            ClientSize = new Size(970, 577);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(panel1);
            Cursor = Cursors.Hand;
            Name = "Form2";
            Text = "Chaine - Товары";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
           
        }

        #endregion

        private Panel panel1;
        private TextBox txtSearch;
        private ComboBox cmbSort;
        private Label ФИО;
        private FlowLayoutPanel flowLayoutPanel1;
        private Button btnEdit;
        private Button btnAdd;
        private Button btnDelete;
        private Button button1;
        private Button button2;
    }
}