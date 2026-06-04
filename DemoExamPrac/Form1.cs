using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using DemoExamPrac.Database;
using System.Xml.Serialization;

namespace DemoExamPrac
{
    public partial class Form1 : Form
    {
        DatabaseHelper db = new DatabaseHelper();

        int selectedId = 0;
        public Form1()
        {
            InitializeComponent();

            LoadCategories();
            LoadProducts();
            ClearFields();
        }
        void LoadCategories()
        {
            comboBoxCategory.DataSource = db.GetCategories();
            comboBoxCategory.DisplayMember = "Name";
            comboBoxCategory.ValueMember = "Id";
        }
        void LoadProducts()
        {
            dataGridView1.DataSource = db.GetProducts();
        }
        void ClearFields()
        {
            textBoxArticle.Clear();
            textBoxPrice.Clear();
            textBoxName.Clear();

            selectedId = 0;
        }
        private void buttonAdd_Click(object sender, EventArgs e)
        {
            decimal price;

            if (!decimal.TryParse(textBoxPrice.Text, out price))
            {
                MessageBox.Show("Введите цену");
                return;
            }
            db.AddProduct(textBoxArticle.Text, textBoxName.Text, price, Convert.ToInt32(comboBoxCategory.SelectedValue));

            LoadProducts();
            ClearFields();
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            decimal price;

            if (!decimal.TryParse(textBoxPrice.Text, out price))
            {
                MessageBox.Show("Выберете цену");
                return;
            }
            db.EditProduct(selectedId, textBoxArticle.Text, textBoxName.Text, price, Convert.ToInt32(comboBoxCategory.SelectedValue));

            LoadProducts();
            ClearFields();
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Выберете товар");
            }
            db.DeleteProduct(selectedId);

            LoadProducts();
            ClearFields();
        }

        private void dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            selectedId = Convert.ToInt32(row.Cells["ID"].Value);
            textBoxArticle.Text = row.Cells["Article"].Value.ToString();
            textBoxName.Text = row.Cells["Name"].Value.ToString();
            textBoxPrice.Text = row.Cells["Price"].Value.ToString();
            textBoxProducer.Text = row.Cells["Producer"].Value.ToString();
            textBoxProvider.Text = row.Cells["Provider"].Value.ToString();
            textBoxUnit.Text = row.Cells["UnitName"].Value.ToString();

            string photo = row.Cells["Photo"].Value.ToString();
            string photoPath = Path.Combine(Application.StartupPath, "Resource1", photo);

            if (File.Exists(photoPath))
            {
                pictureBoxIcon.Image = Image.FromFile(photoPath);
            }
            else
                pictureBoxIcon.Image = Image.FromFile(@"Resource1\Icon.JPG");
        }
    }
}
