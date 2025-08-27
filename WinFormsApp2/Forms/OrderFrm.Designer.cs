namespace WinFormsApp2.Forms
{
    partial class OrderFrm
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
            groupBox1 = new GroupBox();
            grd_order_items = new DataGridView();
            txtGrandTotal = new TextBox();
            txtTotal = new TextBox();
            txtDiscount = new TextBox();
            txtListPrice = new TextBox();
            txtQuantity = new TextBox();
            btnAdd = new Button();
            cboBrandId = new ComboBox();
            cboProductId = new ComboBox();
            cboCategoryId = new ComboBox();
            label6 = new Label();
            label5 = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label1 = new Label();
            cboCustomerId = new ComboBox();
            txtOrderDate = new DateTimePicker();
            label2 = new Label();
            cboStoreId = new ComboBox();
            cboStaffId = new ComboBox();
            label3 = new Label();
            label4 = new Label();
            btnSave = new Button();
            label12 = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grd_order_items).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(grd_order_items);
            groupBox1.Controls.Add(txtGrandTotal);
            groupBox1.Controls.Add(txtTotal);
            groupBox1.Controls.Add(txtDiscount);
            groupBox1.Controls.Add(txtListPrice);
            groupBox1.Controls.Add(txtQuantity);
            groupBox1.Controls.Add(btnAdd);
            groupBox1.Controls.Add(cboBrandId);
            groupBox1.Controls.Add(cboProductId);
            groupBox1.Controls.Add(cboCategoryId);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label11);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(96, 215);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1095, 370);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // grd_order_items
            // 
            grd_order_items.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grd_order_items.Location = new Point(42, 184);
            grd_order_items.Name = "grd_order_items";
            grd_order_items.RowHeadersWidth = 51;
            grd_order_items.RowTemplate.Height = 29;
            grd_order_items.Size = new Size(1002, 134);
            grd_order_items.TabIndex = 6;
            // 
            // txtGrandTotal
            // 
            txtGrandTotal.Enabled = false;
            txtGrandTotal.Location = new Point(901, 337);
            txtGrandTotal.Name = "txtGrandTotal";
            txtGrandTotal.Size = new Size(143, 27);
            txtGrandTotal.TabIndex = 5;
            txtGrandTotal.Text = "0";
            // 
            // txtTotal
            // 
            txtTotal.Enabled = false;
            txtTotal.Location = new Point(836, 133);
            txtTotal.Name = "txtTotal";
            txtTotal.Size = new Size(115, 27);
            txtTotal.TabIndex = 5;
            txtTotal.Text = "0";
            // 
            // txtDiscount
            // 
            txtDiscount.Location = new Point(715, 133);
            txtDiscount.Name = "txtDiscount";
            txtDiscount.Size = new Size(115, 27);
            txtDiscount.TabIndex = 5;
            txtDiscount.Text = "0";
            txtDiscount.TextChanged += txtDiscount_TextChanged;
            // 
            // txtListPrice
            // 
            txtListPrice.Location = new Point(594, 133);
            txtListPrice.Name = "txtListPrice";
            txtListPrice.Size = new Size(115, 27);
            txtListPrice.TabIndex = 5;
            txtListPrice.Text = "0";
            txtListPrice.TextChanged += txtListPrice_TextChanged;
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(473, 132);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(115, 27);
            txtQuantity.TabIndex = 5;
            txtQuantity.Text = "0";
            txtQuantity.TextChanged += txtQuantity_TextChanged;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(979, 133);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // cboBrandId
            // 
            cboBrandId.FormattingEnabled = true;
            cboBrandId.Location = new Point(473, 68);
            cboBrandId.Name = "cboBrandId";
            cboBrandId.Size = new Size(391, 28);
            cboBrandId.TabIndex = 2;
            cboBrandId.SelectedIndexChanged += cboBrandId_SelectedIndexChanged;
            // 
            // cboProductId
            // 
            cboProductId.FormattingEnabled = true;
            cboProductId.Location = new Point(70, 132);
            cboProductId.Name = "cboProductId";
            cboProductId.Size = new Size(397, 28);
            cboProductId.TabIndex = 2;
            // 
            // cboCategoryId
            // 
            cboCategoryId.FormattingEnabled = true;
            cboCategoryId.Location = new Point(70, 68);
            cboCategoryId.Name = "cboCategoryId";
            cboCategoryId.Size = new Size(397, 28);
            cboCategoryId.TabIndex = 2;
            cboCategoryId.SelectedIndexChanged += cboCategoryId_SelectedIndexChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(809, 340);
            label6.Name = "label6";
            label6.Size = new Size(86, 20);
            label6.TabIndex = 1;
            label6.Text = "Grand Total";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(70, 109);
            label5.Name = "label5";
            label5.Size = new Size(60, 20);
            label5.TabIndex = 1;
            label5.Text = "Product";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(836, 109);
            label11.Name = "label11";
            label11.Size = new Size(40, 20);
            label11.TabIndex = 1;
            label11.Text = "total";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(715, 110);
            label10.Name = "label10";
            label10.Size = new Size(91, 20);
            label10.TabIndex = 1;
            label10.Text = "discount (%)";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(594, 110);
            label9.Name = "label9";
            label9.Size = new Size(65, 20);
            label9.TabIndex = 1;
            label9.Text = "list price";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(473, 109);
            label8.Name = "label8";
            label8.Size = new Size(63, 20);
            label8.TabIndex = 1;
            label8.Text = "quantity";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(473, 45);
            label7.Name = "label7";
            label7.Size = new Size(48, 20);
            label7.TabIndex = 1;
            label7.Text = "Brand";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(70, 45);
            label1.Name = "label1";
            label1.Size = new Size(69, 20);
            label1.TabIndex = 1;
            label1.Text = "Category";
            // 
            // cboCustomerId
            // 
            cboCustomerId.FormattingEnabled = true;
            cboCustomerId.Location = new Point(215, 54);
            cboCustomerId.Name = "cboCustomerId";
            cboCustomerId.Size = new Size(250, 28);
            cboCustomerId.TabIndex = 2;
            // 
            // txtOrderDate
            // 
            txtOrderDate.CustomFormat = "yyyy/mm/dd";
            txtOrderDate.Format = DateTimePickerFormat.Custom;
            txtOrderDate.Location = new Point(215, 88);
            txtOrderDate.Name = "txtOrderDate";
            txtOrderDate.Size = new Size(250, 27);
            txtOrderDate.TabIndex = 3;
            txtOrderDate.ValueChanged += txtOrderDate_ValueChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(113, 93);
            label2.Name = "label2";
            label2.Size = new Size(83, 20);
            label2.TabIndex = 1;
            label2.Text = "Order Date";
            // 
            // cboStoreId
            // 
            cboStoreId.FormattingEnabled = true;
            cboStoreId.Location = new Point(215, 121);
            cboStoreId.Name = "cboStoreId";
            cboStoreId.Size = new Size(250, 28);
            cboStoreId.TabIndex = 2;
            // 
            // cboStaffId
            // 
            cboStaffId.FormattingEnabled = true;
            cboStaffId.Location = new Point(215, 155);
            cboStaffId.Name = "cboStaffId";
            cboStaffId.Size = new Size(250, 28);
            cboStaffId.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(113, 129);
            label3.Name = "label3";
            label3.Size = new Size(44, 20);
            label3.TabIndex = 1;
            label3.Text = "Store";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(113, 163);
            label4.Name = "label4";
            label4.Size = new Size(40, 20);
            label4.TabIndex = 1;
            label4.Text = "Staff";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(920, 153);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 4;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(113, 54);
            label12.Name = "label12";
            label12.Size = new Size(72, 20);
            label12.TabIndex = 1;
            label12.Text = "Customer";
            // 
            // OrderFrm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1278, 627);
            Controls.Add(btnSave);
            Controls.Add(txtOrderDate);
            Controls.Add(cboStaffId);
            Controls.Add(cboStoreId);
            Controls.Add(cboCustomerId);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label12);
            Controls.Add(label2);
            Controls.Add(groupBox1);
            Name = "OrderFrm";
            Text = "OrderFrm";
            Load += OrderFrm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)grd_order_items).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private DataGridView grd_order_items;
        private TextBox txtGrandTotal;
        private TextBox txtTotal;
        private TextBox txtDiscount;
        private TextBox txtListPrice;
        private TextBox txtQuantity;
        private Button btnAdd;
        private ComboBox cboBrandId;
        private ComboBox cboProductId;
        private ComboBox cboCategoryId;
        private Label label6;
        private Label label5;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label1;
        private ComboBox cboCustomerId;
        private DateTimePicker txtOrderDate;
        private Label label2;
        private ComboBox cboStoreId;
        private ComboBox cboStaffId;
        private Label label3;
        private Label label4;
        private Button btnSave;
        private Label label12;
    }
}