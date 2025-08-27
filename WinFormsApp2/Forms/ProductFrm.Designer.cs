namespace WinFormsApp2.Forms
{
    partial class ProductFrm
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
            components = new System.ComponentModel.Container();
            txtProductId = new TextBox();
            cboBrandId = new ComboBox();
            cboCategory = new ComboBox();
            label1 = new Label();
            btnShow = new Button();
            grd_product = new DataGridView();
            contextMenuStrip1 = new ContextMenuStrip(components);
            viewToolStripMenuItem = new ToolStripMenuItem();
            updateToolStripMenuItem = new ToolStripMenuItem();
            deleteToolStripMenuItem = new ToolStripMenuItem();
            label2 = new Label();
            label3 = new Label();
            btnAddNew = new Button();
            ((System.ComponentModel.ISupportInitialize)grd_product).BeginInit();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // txtProductId
            // 
            txtProductId.Location = new Point(213, 51);
            txtProductId.Name = "txtProductId";
            txtProductId.Size = new Size(306, 27);
            txtProductId.TabIndex = 0;
            // 
            // cboBrandId
            // 
            cboBrandId.FormattingEnabled = true;
            cboBrandId.Location = new Point(213, 84);
            cboBrandId.Name = "cboBrandId";
            cboBrandId.Size = new Size(458, 28);
            cboBrandId.TabIndex = 1;
            // 
            // cboCategory
            // 
            cboCategory.FormattingEnabled = true;
            cboCategory.Location = new Point(213, 118);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(458, 28);
            cboCategory.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(76, 58);
            label1.Name = "label1";
            label1.Size = new Size(77, 20);
            label1.TabIndex = 2;
            label1.Text = "Product Id";
            // 
            // btnShow
            // 
            btnShow.Location = new Point(725, 117);
            btnShow.Name = "btnShow";
            btnShow.Size = new Size(94, 29);
            btnShow.TabIndex = 3;
            btnShow.Text = "Show";
            btnShow.UseVisualStyleBackColor = true;
            btnShow.Click += btnShow_Click;
            // 
            // grd_product
            // 
            grd_product.AllowUserToAddRows = false;
            grd_product.AllowUserToDeleteRows = false;
            grd_product.AllowUserToResizeColumns = false;
            grd_product.AllowUserToResizeRows = false;
            grd_product.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grd_product.ContextMenuStrip = contextMenuStrip1;
            grd_product.Location = new Point(12, 169);
            grd_product.Name = "grd_product";
            grd_product.RowHeadersWidth = 51;
            grd_product.RowTemplate.Height = 29;
            grd_product.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grd_product.Size = new Size(950, 182);
            grd_product.TabIndex = 4;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { viewToolStripMenuItem, updateToolStripMenuItem, deleteToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(128, 76);
            // 
            // viewToolStripMenuItem
            // 
            viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            viewToolStripMenuItem.Size = new Size(127, 24);
            viewToolStripMenuItem.Text = "View";
            viewToolStripMenuItem.Click += viewToolStripMenuItem_Click;
            // 
            // updateToolStripMenuItem
            // 
            updateToolStripMenuItem.Name = "updateToolStripMenuItem";
            updateToolStripMenuItem.Size = new Size(127, 24);
            updateToolStripMenuItem.Text = "Update";
            updateToolStripMenuItem.Click += updateToolStripMenuItem_Click;
            // 
            // deleteToolStripMenuItem
            // 
            deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            deleteToolStripMenuItem.Size = new Size(127, 24);
            deleteToolStripMenuItem.Text = "Delete";
            deleteToolStripMenuItem.Click += deleteToolStripMenuItem_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(76, 92);
            label2.Name = "label2";
            label2.Size = new Size(65, 20);
            label2.TabIndex = 2;
            label2.Text = "Brand Id";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(76, 126);
            label3.Name = "label3";
            label3.Size = new Size(69, 20);
            label3.TabIndex = 2;
            label3.Text = "Category";
            // 
            // btnAddNew
            // 
            btnAddNew.Location = new Point(840, 117);
            btnAddNew.Name = "btnAddNew";
            btnAddNew.Size = new Size(94, 29);
            btnAddNew.TabIndex = 5;
            btnAddNew.Text = "Add New";
            btnAddNew.UseVisualStyleBackColor = true;
            btnAddNew.Click += btnAddNew_Click;
            // 
            // ProductFrm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 363);
            Controls.Add(btnAddNew);
            Controls.Add(grd_product);
            Controls.Add(btnShow);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cboCategory);
            Controls.Add(cboBrandId);
            Controls.Add(txtProductId);
            Name = "ProductFrm";
            Text = "ProductFrm";
            Load += ProductFrm_Load;
            ((System.ComponentModel.ISupportInitialize)grd_product).EndInit();
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtProductId;
        private ComboBox cboBrandId;
        private ComboBox cboCategory;
        private Label label1;
        private Button btnShow;
        private DataGridView grd_product;
        private Label label2;
        private Label label3;
        private Button btnAddNew;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem viewToolStripMenuItem;
        private ToolStripMenuItem updateToolStripMenuItem;
        private ToolStripMenuItem deleteToolStripMenuItem;
    }
}