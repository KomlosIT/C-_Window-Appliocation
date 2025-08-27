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

namespace WinFormsApp2.Forms
{
    public partial class MainFrm : Form
    {
        private readonly DatabaseItContext _context;
        public MainFrm(DatabaseItContext context)
        {
            InitializeComponent();
            _context = context;
        }

        protected void showForm(Form frm)
        {
            frm.StartPosition = FormStartPosition.CenterScreen;
            frm.Show();
        }

        private void brandToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm = new BrandFrm(_context);
            showForm(frm);
        }

        private void productToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm = new ProductFrm(_context);
            showForm(frm);
        }

        private void orderItemsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm = new OrderFrm(_context);
            showForm(frm);
        }
    }
}
