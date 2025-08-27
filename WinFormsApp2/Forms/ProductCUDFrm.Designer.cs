namespace WinFormsApp2.Forms
{
    partial class ProductCUDFrm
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
            label1 = new Label();
            txtProductId = new TextBox();
            cboBrandId = new ComboBox();
            btnCUD = new Button();
            label2 = new Label();
            txtProductName = new TextBox();
            label3 = new Label();
            label4 = new Label();
            cboCategoryId = new ComboBox();
            label5 = new Label();
            txtModelYear = new TextBox();
            label6 = new Label();
            txtListPrice = new TextBox();
            label7 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(92, 117);
            label1.Name = "label1";
            label1.Size = new Size(77, 20);
            label1.TabIndex = 0;
            label1.Text = "Product Id";
            // 
            // txtProductId
            // 
            txtProductId.Enabled = false;
            txtProductId.Location = new Point(238, 110);
            txtProductId.Name = "txtProductId";
            txtProductId.Size = new Size(411, 27);
            txtProductId.TabIndex = 1;
            // 
            // cboBrandId
            // 
            cboBrandId.FormattingEnabled = true;
            cboBrandId.Location = new Point(238, 176);
            cboBrandId.Name = "cboBrandId";
            cboBrandId.Size = new Size(411, 28);
            cboBrandId.TabIndex = 2;
            // 
            // btnCUD
            // 
            btnCUD.Location = new Point(555, 334);
            btnCUD.Name = "btnCUD";
            btnCUD.Size = new Size(94, 29);
            btnCUD.TabIndex = 3;
            btnCUD.Text = "CUD";
            btnCUD.UseVisualStyleBackColor = true;
            btnCUD.Click += btnCUD_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(92, 150);
            label2.Name = "label2";
            label2.Size = new Size(104, 20);
            label2.TabIndex = 0;
            label2.Text = "Product Name";
            // 
            // txtProductName
            // 
            txtProductName.Location = new Point(238, 143);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(411, 27);
            txtProductName.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(92, 184);
            label3.Name = "label3";
            label3.Size = new Size(48, 20);
            label3.TabIndex = 0;
            label3.Text = "Brand";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(92, 218);
            label4.Name = "label4";
            label4.Size = new Size(69, 20);
            label4.TabIndex = 0;
            label4.Text = "Category";
            // 
            // cboCategoryId
            // 
            cboCategoryId.FormattingEnabled = true;
            cboCategoryId.Location = new Point(238, 210);
            cboCategoryId.Name = "cboCategoryId";
            cboCategoryId.Size = new Size(411, 28);
            cboCategoryId.TabIndex = 2;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(92, 251);
            label5.Name = "label5";
            label5.Size = new Size(84, 20);
            label5.TabIndex = 0;
            label5.Text = "Model Year";
            // 
            // txtModelYear
            // 
            txtModelYear.Location = new Point(238, 244);
            txtModelYear.Name = "txtModelYear";
            txtModelYear.Size = new Size(411, 27);
            txtModelYear.TabIndex = 1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(92, 284);
            label6.Name = "label6";
            label6.Size = new Size(67, 20);
            label6.TabIndex = 0;
            label6.Text = "List Price";
            // 
            // txtListPrice
            // 
            txtListPrice.Location = new Point(238, 277);
            txtListPrice.Name = "txtListPrice";
            txtListPrice.Size = new Size(411, 27);
            txtListPrice.TabIndex = 1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
            label7.Location = new Point(92, 55);
            label7.Name = "label7";
            label7.Size = new Size(186, 25);
            label7.TabIndex = 0;
            label7.Text = "Product Information";
            // 
            // ProductCUDFrm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(761, 399);
            Controls.Add(btnCUD);
            Controls.Add(cboCategoryId);
            Controls.Add(cboBrandId);
            Controls.Add(label4);
            Controls.Add(txtListPrice);
            Controls.Add(txtModelYear);
            Controls.Add(label6);
            Controls.Add(txtProductName);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtProductId);
            Controls.Add(label7);
            Controls.Add(label1);
            Name = "ProductCUDFrm";
            Text = "ProductCUDFrm";
            Load += ProductCUDFrm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtProductId;
        private ComboBox cboBrandId;
        private Button btnCUD;
        private Label label2;
        private TextBox txtProductName;
        private Label label3;
        private Label label4;
        private ComboBox cboCategoryId;
        private Label label5;
        private TextBox txtModelYear;
        private Label label6;
        private TextBox txtListPrice;
        private Label label7;
    }
}