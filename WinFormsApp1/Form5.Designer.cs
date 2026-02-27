namespace WinFormsApp1
{
    partial class Form5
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
            btnSave = new Button();
            btnDelete = new Button();
            cmbPoint = new ComboBox();
            cmbStatus = new ComboBox();
            dtpDelivery = new DateTimePicker();
            dtpOrder = new DateTimePicker();
            SuspendLayout();
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(255, 224, 192);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSave.ForeColor = Color.Black;
            btnSave.Location = new Point(195, 79);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(133, 23);
            btnSave.TabIndex = 0;
            btnSave.Text = "СОХРАНИТЬ";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(255, 224, 192);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDelete.ForeColor = Color.Black;
            btnDelete.Location = new Point(195, 108);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(133, 23);
            btnDelete.TabIndex = 1;
            btnDelete.Text = "УДАЛИТЬ ЗАКАЗ";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // cmbPoint
            // 
            cmbPoint.Cursor = Cursors.Hand;
            cmbPoint.FlatStyle = FlatStyle.Flat;
            cmbPoint.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            cmbPoint.ForeColor = Color.DimGray;
            cmbPoint.FormattingEnabled = true;
            cmbPoint.Location = new Point(265, 244);
            cmbPoint.Name = "cmbPoint";
            cmbPoint.Size = new Size(354, 23);
            cmbPoint.TabIndex = 2;
            // 
            // cmbStatus
            // 
            cmbStatus.FlatStyle = FlatStyle.Flat;
            cmbStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            cmbStatus.ForeColor = Color.DimGray;
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(265, 215);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(215, 23);
            cmbStatus.TabIndex = 3;
            // 
            // dtpDelivery
            // 
            dtpDelivery.CalendarFont = new Font("Segoe UI", 9F, FontStyle.Bold);
            dtpDelivery.CalendarForeColor = Color.Gray;
            dtpDelivery.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dtpDelivery.Location = new Point(12, 215);
            dtpDelivery.Name = "dtpDelivery";
            dtpDelivery.Size = new Size(215, 23);
            dtpDelivery.TabIndex = 4;
            // 
            // dtpOrder
            // 
            dtpOrder.CalendarFont = new Font("Segoe UI", 9F, FontStyle.Bold);
            dtpOrder.CalendarForeColor = Color.Gray;
            dtpOrder.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dtpOrder.Location = new Point(12, 244);
            dtpOrder.Name = "dtpOrder";
            dtpOrder.Size = new Size(215, 23);
            dtpOrder.TabIndex = 5;
            // 
            // Form5
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 255, 192);
            ClientSize = new Size(654, 364);
            Controls.Add(dtpOrder);
            Controls.Add(dtpDelivery);
            Controls.Add(cmbStatus);
            Controls.Add(cmbPoint);
            Controls.Add(btnDelete);
            Controls.Add(btnSave);
            Name = "Form5";
            Text = "Form5";
            Load += Form5_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnSave;
        private Button btnDelete;
        private ComboBox cmbPoint;
        private ComboBox cmbStatus;
        private DateTimePicker dtpDelivery;
        private DateTimePicker dtpOrder;
    }
}