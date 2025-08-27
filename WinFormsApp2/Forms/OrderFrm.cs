using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using WinFormsApp2.Models.Data;
using WinFormsApp2.Models.Request;
using WinFormsApp2.Services;

namespace WinFormsApp2.Forms
{
    public partial class OrderFrm : Form
    {
        Boolean isPopulate = false;
        List<OrderItemsDisplayResponse> order_items = new List<OrderItemsDisplayResponse>();
        private readonly DatabaseItContext _context;
        public OrderFrm(DatabaseItContext context)
        {
            InitializeComponent();
            _context = context;
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {

            int item = order_items.Count;

            var order = new OrderItemsDisplayResponse
            {
                item_id = Convert.ToInt32(item + 1),
                product_id = Convert.ToInt32(cboProductId.SelectedValue.ToString()),
                product_name = cboProductId.Text,
                quantity = Convert.ToInt32(txtQuantity.Text),
                list_price = Convert.ToDouble(txtListPrice.Text).ToString("#,##0.00"),
                discount = Convert.ToDouble(txtDiscount.Text).ToString("#,##0.00"),
                total = txtTotal.Text,
            };
            order_items.Add(order);
            grd_order_items.DataSource = order_items.ToList();
            grd_order_items.Columns[1].Visible = false;

            txtGrandTotal.Text = order_items.Sum(x => Convert.ToDouble(x.total.Replace(",", ""))).ToString("#,##0.00");
        }

        private void OrderFrm_Load(object sender, EventArgs e)
        {
            populateData();
            getProduct();
            isPopulate = true;
        }
        protected void populateData()
        {
            string[,] sqlPar = {
                { "Id",""}
            };
            var ds = CRUDService.ExecCRUDDataSet(_context, "populateForCombox", sqlPar);

            ComboxService.populateCombox(ds.Tables[0], cboCustomerId, "customer_id", "customer_name");
            ComboxService.populateCombox(ds.Tables[1], cboStaffId, "staff_id", "staff_name");
            ComboxService.populateCombox(ds.Tables[2], cboStoreId, "store_id", "store_name");
            ComboxService.populateCombox(ds.Tables[3], cboCategoryId, "category_id", "category_name");
            ComboxService.populateCombox(ds.Tables[4], cboBrandId, "brand_id", "brand_name");

        }

        protected void getProduct()
        {
            string[,] sqlPar = {
                { "category_id",cboCategoryId.SelectedValue.ToString()},
                { "brand_id",cboBrandId.SelectedValue.ToString()}
            };

            var ds = CRUDService.ExecCRUDDataSet(_context, "product_sel", sqlPar);
            ComboxService.populateCombox(ds.Tables[0], cboProductId, "product_id", "product_name");

        }

        private void cboCategoryId_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isPopulate == true)
            {
                getProduct();
            }
        }

        private void cboBrandId_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isPopulate == true)
            {
                getProduct();
            }
        }
        protected void calTotal()
        {
            double qty = 0, price = 0, discount = 0, total = 0;
            try
            {
                qty = Convert.ToDouble(txtQuantity.Text);
            }
            catch (Exception) { }

            try
            {
                price = Convert.ToDouble(txtListPrice.Text);
            }
            catch (Exception) { }

            try
            {
                discount = Convert.ToDouble(txtDiscount.Text);
            }
            catch (Exception) { }

            total = qty * price * (1 - discount);
            txtTotal.Text = total.ToString("#,##0.00");
        }

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            calTotal();
        }

        private void txtListPrice_TextChanged(object sender, EventArgs e)
        {
            calTotal();
        }

        private void txtDiscount_TextChanged(object sender, EventArgs e)
        {
            calTotal();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            if (MessageService.doQuestion("save") == DialogResult.Yes)
            {
                var itemJson = JsonConvert.SerializeObject(order_items);
                var itemList = JsonConvert.DeserializeObject<List<OrderItemRequest>>(itemJson);
                var itemListJson = JsonConvert.SerializeObject(itemList);

                string[,] sqlPar =
                {
                    {"customer_id",cboCustomerId.SelectedValue.ToString() },
                    {"order_date",txtOrderDate.Text },
                    {"store_id",cboStoreId.SelectedValue.ToString() },
                    {"staff_id",cboStaffId.SelectedValue.ToString() },
                    {"itemObj",itemListJson }
                };

                var dt = CRUDService.ExecCRUD(_context, "order_ins", sqlPar);

                MessageService.doMessage(dt);
            }
        }

        private void txtOrderDate_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
