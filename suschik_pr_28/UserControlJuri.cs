using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using suschik_pr_28.DB;

namespace suschik_pr_28
{
    public partial class UserControlJuri : UserControl
    {
        public UserControlJuri()
        {
            InitializeComponent();
        }

        private void UserControlJuri_Load(object sender, EventArgs e)
        {

        }

        public void Fill(User user, int num)
        {
            label1.Text = "Жюри - " + num.ToString();
            userBindingSource.DataSource = user;
        }
    }
}
