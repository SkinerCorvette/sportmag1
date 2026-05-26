using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SportStore123
{
    public partial class AdminMainForm : Form
    {
        DataTable prodtable;
        BindingSource bindingSource;
        public AdminMainForm()
        {
            InitializeComponent();
            LoadProdData();
            LoadSortOptions();
            LoadFilterOptions();
        }

        private void LoadProdData()
        {
            DB db = new DB();
            prodtable = new DataTable();
            bindingSource = new BindingSource();

            try 
            {
                string query = "SELECT idProducts AS `Идентификатор`, Article AS `Артикул`, ProductName AS `Название`, CategoryName AS `Категория`, ManufacturerName AS `Производитель`," +
                    " SupplierName AS `Поставщик`, Description AS `Описание`, Price AS `Цена`, Discount AS `Скидка`, Stock AS `Количество`, UnitTypeName AS `Единица измерения`, Image AS `Изображение`" +
                    " FROM Products LEFT JOIN Category ON Products.Category_id = Category.idCategory LEFT JOIN Manufacturer ON Products.Manufacturer_id = Manufacturer.idManufacturer LEFT JOIN Supplier ON Products.Supplier_id = Supplier.idSupplier " +
                    "LEFT JOIN UnitType ON Products.UnitType_id = UnitType.idUnitType";

                using (MySqlConnection connection = db.getConnection())
                using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection))
                {
                    adapter.Fill(prodtable);
                    bindingSource.DataSource = prodtable;
                    dataGridView1.DataSource = bindingSource;
                }
            }

            catch (MySqlException ex)
            {
                MessageBox.Show("Ошибка базы данных" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_Click(object sender, EventArgs e)
        {
            NameL.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            CatL.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            ManuL.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
            DescL.Text = dataGridView1.CurrentRow.Cells[6].Value.ToString();
            SaleL.Text = dataGridView1.CurrentRow.Cells[8].Value.ToString();
            Price.Text = dataGridView1.CurrentRow.Cells[7].Value.ToString();
            StockL.Text = dataGridView1.CurrentRow.Cells[9].Value.ToString();

            try
            {
                byte[] image = dataGridView1.CurrentRow.Cells[11].Value as byte[];

                if (image != null)
                {
                    using (MemoryStream ms = new MemoryStream(image))
                    {
                        pictureBox1.Image = Image.FromStream(ms);
                        pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                    }
                }
                else
                {
                    pictureBox1.Image = Image.FromFile(@"D:\logo.png");
                    pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки фото" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void LoadSortOptions()
        {
            comboBoxSort.Items.Add("По умолчанию");
            comboBoxSort.Items.Add("Цена (возрастающая)");
            comboBoxSort.Items.Add("Цена (убывающая)");
            comboBoxSort.Items.Add("Скидка (возрастающая)");
            comboBoxSort.Items.Add("Скидка (убывающая)");
            comboBoxSort.Items.Add("Остаток (возрастающий)");
            comboBoxSort.Items.Add("Остаток (убывающий)");
            comboBoxSort.SelectedIndex = 0;
        }

        private void comboBoxSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            string sort = comboBoxSort.SelectedItem.ToString();

            switch (sort)
            {
                case "По умолчанию":
                    bindingSource.Sort = "";
                    break;

                case "Цена (возрастающая)":
                    bindingSource.Sort = "Цена ASC";
                    break;

                case "Цена (убывающая)":
                    bindingSource.Sort = "Цена DESC";
                    break;

                case "Скидка (возрастающая)":
                    bindingSource.Sort = "Скидка ASC";
                    break;

                case "Скидка (убывающая)":
                    bindingSource.Sort = "Скидка DESC";
                    break;

                case "Остаток (возрастающий)":
                    bindingSource.Sort = "Количество ASC";
                    break;

                case "Остаток (убывающий)":
                    bindingSource.Sort = "Количество DESC";
                    break;
            }
        }

        private void LoadFilterOptions()
        {
            comboBoxFilter.Items.Add("Все производители");
            comboBoxFilter.Items.Add("Adidas");
            comboBoxFilter.Items.Add("Barbell");
            comboBoxFilter.Items.Add("Nike");
            comboBoxFilter.Items.Add("Demix");
            comboBoxFilter.Items.Add("Puma");
            comboBoxFilter.Items.Add("Joss");
            comboBoxFilter.SelectedIndex = 0;
        }

        private void comboBoxFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            string filter = comboBoxFilter.SelectedItem.ToString();

            switch (filter)
            {
                case "Все производители":
                    bindingSource.Filter = ""; break;

                case "Adidas":
                    bindingSource.Filter = "[Производитель] = 'Adidas'";
                    break;

                case "Barbell":
                    bindingSource.Filter = "[Производитель] = 'Barbell'";
                    break;

                case "Nike":
                    bindingSource.Filter = "[Производитель] = 'Nike'";
                    break;

                case "Demix":
                    bindingSource.Filter = "[Производитель] = 'Demix'";
                    break;

                case "Puma":
                    bindingSource.Filter = "[Производитель] = 'Puma'";
                    break;

                case "Joss":
                    bindingSource.Filter = "[Производитель] = 'Joss'";
                    break;
            }
        }

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            var search = textBoxSearch.Text.Trim();

            bindingSource.Filter = string.IsNullOrWhiteSpace(search)
                ? ""
                : $"[Артикул] LIKE '%{search}%' OR" +
                $"[Название] LIKE '%{search}%' OR " +
                $"[Производитель] LIKE '%{search}%' OR " +
                $"[Поставщик] LIKE '%{search}%' OR " +
                $"[Категория] LIKE '%{search}%' OR " +
                $"[Описание] LIKE '%{search}%' OR " +
                $"Convert([Цена], 'System.String') LIKE '%{search}%'";
        }

        private void buttonDlt_Click(object sender, EventArgs e)
        {
            DB db = new DB();

            string DeleteID = dataGridView1.CurrentRow.Cells[0].Value.ToString();

            if (string.IsNullOrWhiteSpace(DeleteID))
            {
                MessageBox.Show("Выберите строку для удаление", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var confirm = MessageBox.Show("Вы действительно хотите удалить этот товар?", "Подтверждение", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

            if (confirm != DialogResult.OK)
            {
                return;
            }

            else
            {
                try
                {
                    
                    string query = "DELETE FROM Products WHERE idProducts = @id";
                    using (MySqlConnection connection = db.getConnection())
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        connection.Open();
                        command.Parameters.AddWithValue("@id", DeleteID);

                        int rows = command.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            MessageBox.Show("Товар успешно удален.","Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            connection.Close();
                            LoadProdData();
                        }

                        else
                        {
                            MessageBox.Show("Не удалось удалить товар.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }

                catch (MySqlException ex) when (ex.Number == 1451) 
                {
                    MessageBox.Show("Невозможно удалить товар который находится в заказе", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                catch (MySqlException ex)
                {
                    MessageBox.Show("Ошибка базы данных" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void AdminMainForm_Load(object sender, EventArgs e)
        {
            labelFIO.Text = LoginForm1.FIO;
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            this.Hide();
            AdminAddForm adf = new AdminAddForm();
            adf.ShowDialog();
            LoadProdData();
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            string EditID = dataGridView1.CurrentRow.Cells[0].Value.ToString();

            if (string.IsNullOrWhiteSpace(EditID))
            {
                MessageBox.Show("Выберите строку для удаление", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            this.Hide();
            AdminEditForm aef = new AdminEditForm(EditID);
            aef.ShowDialog();
            LoadProdData();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            new LoginForm1().Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            new AdminOrders().Show();
            this.Hide();
        }
    }
}
