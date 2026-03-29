using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.Json;
using suschik_pr_28.DB;

namespace suschik_pr_28
{
    public partial class FormAddActivity : Form
    {
        public FormAddActivity()
        {
            InitializeComponent();
        }

        private List<int> JuriList = new List<int>();

        private void buttonLeave_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void FormAddActivity_Load(object sender, EventArgs e)
        {
            eventBindingSource.DataSource = DBConst.model.Event.ToList();
            userBindingSource.DataSource = DBConst.model.User.Where(x => x.RoleID == 1).ToList();
            userBindingSource2.DataSource = DBConst.model.User.Where(x => x.RoleID == 2).ToList();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(Titletb.Text))
            {
                MessageBox.Show("Заполните поле название!");
                return;
            }

            try
            {
                Convert.ToInt32(Daytb.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("В поле день должно стоять целоочисленное значение!");
                return;
            }

            if (JuriList.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы одного члена жюри!");
                return;
            }

            Activity activity = new Activity();
            activity.Title = Titletb.Text;
            activity.EventPlanID = (int)PlanComboBox.SelectedValue;
            activity.Day = Convert.ToInt32(Daytb.Text);
            activity.StartedAt = TimeDateTimePicker.Value.TimeOfDay;
            activity.ModeratorID = (int)ModeratorComboBox.SelectedValue;
            activity.GroupsJury = JsonSerializer.Serialize(JuriList);

            DBConst.model.Activity.Add(activity);

            try
            {
                DBConst.model.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }

            Close();
        }

        private void buttonAddJuri_Click(object sender, EventArgs e)
        {
            int id = (int)JuriComboBox.SelectedValue;
            if (JuriList.Contains(id))
            {
                JuriList.Add(id);
                MessageBox.Show($"Пользователь с ID - {id} добавлен");
                return;
            }
            MessageBox.Show("Нельзя добавлять одного и того же жюри!");
        }
    }
}
