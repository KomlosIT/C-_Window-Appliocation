using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp2.Models.Data;

namespace WinFormsApp2.Services
{
    public class ComboxService
    {
        public static void populateCombox(
            DatabaseItContext _context,
            ComboBox cbo,
            string procName,
            string sqlParameterId,
            string vMember,
            string dMember
            ) {
            string[,] sqlPar =
            {
                {sqlParameterId,"" }
            };
            var dt = CRUDService.ExecCRUD(_context, procName, sqlPar);
            if (dt != null)
            {
                cbo.DataSource = dt;
                cbo.DisplayMember = dMember;
                cbo.ValueMember = vMember;
            }
        }

        public static void populateCombox(
            DataTable dt,
            ComboBox cbo,
            string vMember,
            string dMember
            )
        {
            cbo.DataSource = null;
            if (dt != null)
            {
                cbo.DataSource = dt;
                cbo.DisplayMember = dMember;
                cbo.ValueMember = vMember;
            }
        }
    }
}
