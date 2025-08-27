using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WinFormsApp2.Models.Data;
using WinFormsApp2.Services;

namespace WinFormsApp2.Forms
{
    public partial class BrandFrm : Form
    {
        private readonly DatabaseItContext _context;
        public static string eventName = "", brand_id = "", brand_name = "";
        public BrandFrm(DatabaseItContext context)
        {
            InitializeComponent();
            _context = context;
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            getBrand();
        }

        protected void getBrand()
        {
            
            string[,] sqlPar =
            {
                {"brand_id", txtBrandId.Text }
            };

            grd_brand.DataSource = CRUDService.ExecCRUD(_context, "brand_sp_sel", sqlPar);
        }

        private void BrandFrm_Load(object sender, EventArgs e)
        {
            getBrand();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            CUDPassing("Save");
        }
        protected void CUDPassing(string eName)
        {
            eventName = eName;
            if (eName == "Update" || eName == "Delete" || eName == "View")
            {
                brand_id = grd_brand.SelectedRows[0].Cells[0].Value.ToString();
                brand_name = grd_brand.SelectedRows[0].Cells[1].Value.ToString();
            }

            var frm = new BrandCUDFrm(_context);
            frm.ShowDialog();
        }
        private void viewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CUDPassing("View");
        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CUDPassing("Update");
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CUDPassing("Delete");
        }
    }
}
