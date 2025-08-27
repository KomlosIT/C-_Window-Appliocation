using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using WinFormsApp2.Models.Data;
using WinFormsApp2.Services;

namespace WinFormsApp2.Forms
{
    public partial class ProductCUDFrm : Form
    {
        private readonly DatabaseItContext _context;
        public ProductCUDFrm(DatabaseItContext context)
        {
            InitializeComponent();
            _context = context;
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
                cboCategoryId.DataSource = category;
                cboCategoryId.ValueMember = "category_id";
                cboCategoryId.DisplayMember = "category_name";
            }
        }
        private void ProductCUDFrm_Load(object sender, EventArgs e)
        {
            getBrand();
            getCategory();

            getData();
        }
        protected void getData()
        {
           

            if (ProductFrm.EventName == "View" || ProductFrm.EventName == "Update" || ProductFrm.EventName == "Delete")
            {
                

                string[,] sqlPar =
                {
                    {"product_id", ProductFrm.ProductId }
                };
                var dataTable = CRUDService.ExecCRUD(_context, "product_by_id", sqlPar);

                btnCUD.Text = ProductFrm.EventName;
                txtProductId.Text = ProductFrm.ProductId;
                txtProductName.Text = ProductFrm.ProductName;
                cboBrandId.SelectedValue = dataTable.Rows[0]["brand_id"];
                cboCategoryId.SelectedValue = dataTable.Rows[0]["category_id"];
                txtModelYear.Text = ProductFrm.ModelYear;
                txtListPrice.Text = ProductFrm.ListPrice;

                if (ProductFrm.EventName == "View")
                {
                    btnCUD.Visible = false;
                }
                else 
                {
                    btnCUD.Visible = true;
                }
            }
            else
            {
                btnCUD.Text = ProductFrm.EventName;
                btnCUD.Visible = true;
            }

            
        }
        protected void ProductCUD(string cud)
        {
            if (MessageService.doQuestion(ProductFrm.EventName.ToLower()) == DialogResult.Yes)
            {
                string[,] sqlPar =
                {
                    {"product_id", txtProductId.Text },
                    {"product_name", txtProductName.Text },
                    {"brand_id", cboBrandId.SelectedValue.ToString() },
                    {"category_id", cboCategoryId.SelectedValue.ToString() },
                    {"model_year", txtModelYear.Text },
                    {"list_price", txtListPrice.Text },
                    {"cud", cud }
                };
                var dt = CRUDService.ExecCRUD(_context, "product_cud", sqlPar);
                MessageService.doMessage(dt);
            }

        }

        private void btnCUD_Click(object sender, EventArgs e)
        {
            if (btnCUD.Text == "Save")
            {
                ProductCUD("C");
            }
            else if (btnCUD.Text == "Update")
            {
                ProductCUD("U");
            }
            else if (btnCUD.Text == "Delete")
            {
                ProductCUD("D");
            }
        }
    }
}
