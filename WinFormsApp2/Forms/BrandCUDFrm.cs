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
    public partial class BrandCUDFrm : Form
    {
        private readonly DatabaseItContext _context;
        public BrandCUDFrm(DatabaseItContext context)
        {
            InitializeComponent();
            _context = context;
        }

        private void BrandCUDFrm_Load(object sender, EventArgs e)
        {
            getData();
        }
        protected void getData()
        {
            txtBrandId.Text = BrandFrm.brand_id;
            txtBrandName.Text = BrandFrm.brand_name;

            if (BrandFrm.eventName == "View")
            {
                btnCUD.Visible = false;
            }
            else
            {
                btnCUD.Visible = true;
                btnCUD.Text = BrandFrm.eventName;
            }
        }

        private void btnCUD_Click(object sender, EventArgs e)
        {
            if (btnCUD.Text == "Save")
            {
                doCUD("save");

            }
            else if (btnCUD.Text == "Update")
            {
                doCUD("update");
            }
            else if (btnCUD.Text == "Delete")
            {
                doCUD("delete");
            }
        }

        protected void doCUD(string eventName)
        {
            if (MessageService.doQuestion(eventName) == DialogResult.Yes)
            {
                string[,] sqlPar =
                {
                    {"brand_id", txtBrandId.Text },
                    {"brand_name", txtBrandName.Text },
                    {"event_name", eventName }
                };

                var dt = CRUDService.ExecCRUD(_context, "brand_sp_ins", sqlPar);
                MessageService.doMessage(dt);
            }
        }
    }
}
