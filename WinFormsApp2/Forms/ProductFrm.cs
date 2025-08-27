using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsApp2.Models.Data;
using WinFormsApp2.Services;

namespace WinFormsApp2.Forms
{
    public partial class ProductFrm : Form
    {
        private readonly DatabaseItContext _context;
        public static string ProductId, ProductName, BrandId, CategoryId, ModelYear, ListPrice, EventName;
        public ProductFrm(DatabaseItContext context)
        {
            InitializeComponent();
            _context = context;
        }

        private void ProductFrm_Load(object sender, EventArgs e)
        {
            getBrand();
            getCategory();
            getProduct();
        }

        protected void getBrand()
        {
            string[,] sqlPar =
            {
                {"brand_id", "" }
            };
            var brand = CRUDService.ExecCRUD(_context, "brand_sp_sel", sqlPar);
            if (brand != null)
            {
                cboBrandId.DataSource = brand;
                cboBrandId.ValueMember = "brand_id";
                cboBrandId.DisplayMember = "brand_name";
            }
        }
        protected void getCategory()
        {
            string[,] sqlPar =
            {
                {"category_id", "" }
            };
            var category = CRUDService.ExecCRUD(_context, "category_sel", sqlPar);
            if (category != null)
            {
                cboCategory.DataSource = category;
                cboCategory.ValueMember = "category_id";
                cboCategory.DisplayMember = "category_name";
            }
        }
        protected void getProduct()
        {
            string[,] sqlPar =
            {
                {"product_id", txtProductId.Text },
                {"brand_id", cboBrandId.SelectedValue.ToString()},
                {"category_id", cboCategory.SelectedValue.ToString() }
            };
            var product = CRUDService.ExecCRUD(_context, "product_list", sqlPar);
            if (product != null)
            {
                grd_product.DataSource = product;
            }
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            getProduct();
        }
        protected void PassingData(string eventName)
        {
            if (eventName == "Save")
            {
                ProductId = "";
            }
            else
            {
                ProductId = grd_product.SelectedRows[0].Cells[0].Value.ToString();
                ProductName = grd_product.SelectedRows[0].Cells[1].Value.ToString();
                BrandId = grd_product.SelectedRows[0].Cells[2].Value.ToString();
                CategoryId = grd_product.SelectedRows[0].Cells[3].Value.ToString();
                ModelYear = grd_product.SelectedRows[0].Cells[4].Value.ToString();
                ListPrice = grd_product.SelectedRows[0].Cells[5].Value.ToString();
            }
            EventName = eventName;

            var frm = new ProductCUDFrm(_context);
            frm.ShowDialog();
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            PassingData("Save");
        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PassingData("Update");
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PassingData("Delete");
        }

        private void viewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PassingData("View");
        }
    }
}
