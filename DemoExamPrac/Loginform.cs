using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DemoExamPrac.Database;

namespace DemoExamPrac
{
    public partial class Loginform : Form
    {
        DatabaseHelper db = new DatabaseHelper();
        public Loginform()
        {
            InitializeComponent();
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            string login = textBoxLogin.Text;
            string password = textBoxPassword.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите Логин и Пароль");
                return;
            }
            DataTable user = db.Getuser(login, password);

            if (user.Rows.Count > 0)
            {
                DataRow row = user.Rows[0];

                string userName = row["Surname"] + "" + row["Name"];
                string roleName = row["Role"].ToString();

                MessageBox.Show($"Добро пожаловать {userName}! \n Роль: {roleName}");

                this.Hide();
                Form1 mainForm = new Form1();
                mainForm.ShowDialog(); 
                this.Close();
            }
            else
                MessageBox.Show("Невернвй Логин или Пароль");
        }
    }
}
