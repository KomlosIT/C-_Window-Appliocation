using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp2.Services
{
    public class MessageService
    {
        public static DialogResult doQuestion(string eventName)
        {
            var result = MessageBox.Show($"Do you want to {eventName} ?", "Ask your confirmation to operation CUD",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            return result;
        }

        public static void doMessage(DataTable dt)
        {
            if(dt == null)
            {
                MessageBox.Show("Something went wrong!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                string status = dt.Rows[0][0].ToString();
                string message = dt.Rows[0][1].ToString();
                if (status == "Error")
                {
                    MessageBox.Show(message, "Information", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show(message, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}
