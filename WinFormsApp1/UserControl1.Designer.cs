namespace WinFormsApp1
{
    partial class UserControl1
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
            lblID = new Label();
            lblStatus = new Label();
            lblAdress = new Label();
            lblDate = new Label();
            lblDelivery = new Label();
            SuspendLayout();
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.FlatStyle = FlatStyle.Flat;
            lblID.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblID.ForeColor = Color.Black;
            lblID.Location = new Point(57, 39);
            lblID.Name = "lblID";
            lblID.Size = new Size(104, 17);
            lblID.TabIndex = 0;
            lblID.Text = "Артикул заказа";
            lblID.Click += label1_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.FlatStyle = FlatStyle.Flat;
            lblStatus.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblStatus.ForeColor = Color.DimGray;
            lblStatus.Location = new Point(220, 39);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(92, 17);
            lblStatus.TabIndex = 1;
            lblStatus.Text = "Статус заказа";
            // 
            // lblAdress
            // 
            lblAdress.AutoSize = true;
            lblAdress.FlatStyle = FlatStyle.Flat;
            lblAdress.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblAdress.ForeColor = Color.DimGray;
            lblAdress.Location = new Point(61, 75);
            lblAdress.Name = "lblAdress";
            lblAdress.Size = new Size(147, 17);
            lblAdress.TabIndex = 2;
            lblAdress.Text = "Адрес пункта выдачи";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.FlatStyle = FlatStyle.Flat;
            lblDate.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblDate.ForeColor = Color.DimGray;
            lblDate.Location = new Point(220, 104);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(82, 17);
            lblDate.TabIndex = 3;
            lblDate.Text = "Дата заказа";
            // 
            // lblDelivery
            // 
            lblDelivery.AutoSize = true;
            lblDelivery.FlatStyle = FlatStyle.Flat;
            lblDelivery.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblDelivery.ForeColor = Color.DimGray;
            lblDelivery.Location = new Point(61, 104);
            lblDelivery.Name = "lblDelivery";
            lblDelivery.Size = new Size(100, 17);
            lblDelivery.TabIndex = 4;
            lblDelivery.Text = "Дата доставки";
            // 
            // UserControl1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblDelivery);
            Controls.Add(lblDate);
            Controls.Add(lblAdress);
            Controls.Add(lblStatus);
            Controls.Add(lblID);
            Name = "UserControl1";
            Size = new Size(582, 174);
            Load += UserControl1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            
        }

        #endregion

        private Label lblID;
        private Label lblStatus;
        private Label lblAdress;
        private Label lblDate;
        private Label lblDelivery;
    }
}