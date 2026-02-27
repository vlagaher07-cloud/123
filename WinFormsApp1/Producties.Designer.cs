namespace WinFormsApp1
{
    partial class Producties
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
            pbPhoto = new PictureBox();
            lblTitle = new Label();
            lblDesc = new Label();
            lblPrice = new Label();
            lblOldPrice = new Label();
            lblStock = new Label();
            lblProducer = new Label();
            lblDiscount = new Label();
            lblUnit = new Label();
            lblProvider = new Label();
            ((System.ComponentModel.ISupportInitialize)pbPhoto).BeginInit();
            SuspendLayout();
            // 
            // pbPhoto
            // 
            pbPhoto.BorderStyle = BorderStyle.FixedSingle;
            pbPhoto.Location = new Point(30, 38);
            pbPhoto.Name = "pbPhoto";
            pbPhoto.Size = new Size(226, 260);
            pbPhoto.SizeMode = PictureBoxSizeMode.Zoom;
            pbPhoto.TabIndex = 0;
            pbPhoto.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTitle.ForeColor = Color.FromArgb(128, 128, 255);
            lblTitle.Location = new Point(300, 38);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(101, 25);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Название";
            lblTitle.Click += lblTitle_Click;
            // 
            // lblDesc
            // 
            lblDesc.Font = new Font("Segoe UI", 10F);
            lblDesc.ForeColor = SystemColors.GrayText;
            lblDesc.Location = new Point(302, 154);
            lblDesc.Name = "lblDesc";
            lblDesc.Size = new Size(293, 23);
            lblDesc.TabIndex = 2;
            lblDesc.Text = "Характеристики";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblPrice.ForeColor = Color.FromArgb(128, 128, 255);
            lblPrice.Location = new Point(300, 112);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(142, 32);
            lblPrice.TabIndex = 3;
            lblPrice.Text = "Блок цены";
            // 
            // lblOldPrice
            // 
            lblOldPrice.AutoSize = true;
            lblOldPrice.Font = new Font("Segoe UI", 9.75F, FontStyle.Strikeout, GraphicsUnit.Point, 204);
            lblOldPrice.ForeColor = Color.DarkGray;
            lblOldPrice.Location = new Point(302, 79);
            lblOldPrice.Name = "lblOldPrice";
            lblOldPrice.Size = new Size(82, 17);
            lblOldPrice.TabIndex = 4;
            lblOldPrice.Text = "Старая цена";
            // 
            // lblStock
            // 
            lblStock.AutoSize = true;
            lblStock.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 204);
            lblStock.ForeColor = Color.DimGray;
            lblStock.Location = new Point(302, 270);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(102, 15);
            lblStock.TabIndex = 5;
            lblStock.Text = "Статус наличия";
            // 
            // lblProducer
            // 
            lblProducer.Font = new Font("Segoe UI", 10F);
            lblProducer.ForeColor = SystemColors.GrayText;
            lblProducer.Location = new Point(302, 178);
            lblProducer.Name = "lblProducer";
            lblProducer.Size = new Size(302, 23);
            lblProducer.TabIndex = 6;
            lblProducer.Text = "Производитель";
            // 
            // lblDiscount
            // 
            lblDiscount.Font = new Font("Segoe UI", 10F);
            lblDiscount.ForeColor = Color.Gray;
            lblDiscount.Location = new Point(302, 96);
            lblDiscount.Name = "lblDiscount";
            lblDiscount.Size = new Size(73, 23);
            lblDiscount.TabIndex = 7;
            lblDiscount.Text = "скидка";
            // 
            // lblUnit
            // 
            lblUnit.Font = new Font("Segoe UI", 10F);
            lblUnit.ForeColor = SystemColors.GrayText;
            lblUnit.ImageAlign = ContentAlignment.TopCenter;
            lblUnit.Location = new Point(302, 224);
            lblUnit.Name = "lblUnit";
            lblUnit.Size = new Size(240, 23);
            lblUnit.TabIndex = 8;
            lblUnit.Text = "Ед. измерения";
            // 
            // lblProvider
            // 
            lblProvider.Font = new Font("Segoe UI", 10F);
            lblProvider.ForeColor = SystemColors.GrayText;
            lblProvider.Location = new Point(302, 201);
            lblProvider.Name = "lblProvider";
            lblProvider.Size = new Size(293, 23);
            lblProvider.TabIndex = 9;
            lblProvider.Text = "Поставщик";
            // 
            // Producties
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 255, 128);
            Controls.Add(lblProvider);
            Controls.Add(lblUnit);
            Controls.Add(lblDiscount);
            Controls.Add(lblProducer);
            Controls.Add(lblStock);
            Controls.Add(lblOldPrice);
            Controls.Add(lblPrice);
            Controls.Add(lblDesc);
            Controls.Add(lblTitle);
            Controls.Add(pbPhoto);
            Cursor = Cursors.Hand;
            Name = "Producties";
            Padding = new Padding(0, 0, 0, 10);
            Size = new Size(719, 344);
            ((System.ComponentModel.ISupportInitialize)pbPhoto).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbPhoto;
        private Label lblTitle;
        private Label lblDesc;
        private Label lblPrice;
        private Label lblOldPrice;
        private Label lblStock;
        private Label lblProducer;
        private Label lblDiscount;
        private Label lblUnit;
        private Label lblProvider;
    }
}