namespace WinFormsApp2.Forms
{
    partial class BrandCUDFrm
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
            txtBrandId = new TextBox();
            btnCUD = new Button();
            label2 = new Label();
            txtBrandName = new TextBox();
            label3 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(81, 94);
            label1.Name = "label1";
            label1.Size = new Size(65, 20);
            label1.TabIndex = 0;
            label1.Text = "Brand Id";
            // 
            // txtBrandId
            // 
            txtBrandId.Enabled = false;
            txtBrandId.Location = new Point(263, 91);
            txtBrandId.Name = "txtBrandId";
            txtBrandId.Size = new Size(299, 27);
            txtBrandId.TabIndex = 1;
            // 
            // btnCUD
            // 
            btnCUD.Location = new Point(468, 190);
            btnCUD.Name = "btnCUD";
            btnCUD.Size = new Size(94, 29);
            btnCUD.TabIndex = 2;
            btnCUD.Text = "CUD";
            btnCUD.UseVisualStyleBackColor = true;
            btnCUD.Click += btnCUD_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(81, 127);
            label2.Name = "label2";
            label2.Size = new Size(92, 20);
            label2.TabIndex = 0;
            label2.Text = "Brand Name";
            // 
            // txtBrandName
            // 
            txtBrandName.Location = new Point(263, 124);
            txtBrandName.Name = "txtBrandName";
            txtBrandName.Size = new Size(299, 27);
            txtBrandName.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
            label3.Location = new Point(81, 42);
            label3.Name = "label3";
            label3.Size = new Size(170, 25);
            label3.TabIndex = 0;
            label3.Text = "Brand Information";
            // 
            // BrandCUDFrm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(650, 260);
            Controls.Add(btnCUD);
            Controls.Add(txtBrandName);
            Controls.Add(label2);
            Controls.Add(txtBrandId);
            Controls.Add(label3);
            Controls.Add(label1);
            Name = "BrandCUDFrm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BrandCUDFrm";
            Load += BrandCUDFrm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtBrandId;
        private Button btnCUD;
        private Label label2;
        private TextBox txtBrandName;
        private Label label3;
    }
}