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
    public partial class AdminAddForm : Form
    {
        public AdminAddForm()
        {
            InitializeComponent();
            LoadCategory();
            LoadManufacturer();
            LoadSupplier();
            LoadUnit();
        }

        private void LoadCategory()
        {
            DB db = new DB();
            DataTable category = new DataTable();

            try
            {
                string query = "SELECT idCategory, CategoryName FROM Category";
                using (MySqlConnection connection = db.getConnection())
                using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection))
                {
                    adapter.Fill(category);

                    comboBoxCat.DataSource = category;
                    comboBoxCat.DisplayMember = "CategoryName";
                    comboBoxCat.ValueMember = "idCategory";
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Ошибка базы данных" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadManufacturer()
        {
            DB db = new DB();
            DataTable manu = new DataTable();

            try
            {
                string query = "SELECT idManufacturer, ManufacturerName FROM Manufacturer";
                using (MySqlConnection connection = db.getConnection())
                using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection))
                {
                    adapter.Fill(manu);

                    comboBoxManu.DataSource = manu;
                    comboBoxManu.DisplayMember = "ManufacturerName";
                    comboBoxManu.ValueMember = "idManufacturer";
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Ошибка базы данных" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSupplier()
        {
            DB db = new DB();
            DataTable supplier = new DataTable();

            try
            {
                string query = "SELECT idSupplier, SupplierName FROM Supplier";
                using (MySqlConnection connection = db.getConnection())
                using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection))
                {
                    adapter.Fill(supplier);

                    comboBoxSupp.DataSource = supplier;
                    comboBoxSupp.DisplayMember = "SupplierName";
                    comboBoxSupp.ValueMember = "idSupplier";
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Ошибка базы данных" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadUnit()
        {
            DB db = new DB();
            DataTable unit = new DataTable();

            try
            {
                string query = "SELECT idUnitType, UnitTypeName FROM UnitType";
                using (MySqlConnection connection = db.getConnection())
                using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection))
                {
                    adapter.Fill(unit);

                    comboBoxUnit.DataSource = unit;
                    comboBoxUnit.DisplayMember = "UnitTypeName";
                    comboBoxUnit.ValueMember = "idUnitType";
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Ошибка базы данных" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonChoose_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Изображения|*.jpg;*.jpeg;*.png|Все файлы|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    pictureBoxImage.Image = Image.FromFile(ofd.FileName);
                    pictureBoxImage.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            pictureBoxImage.Image = null;
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            DB db = new DB();

            try
            {
                string query = "INSERT INTO Products (Article, ProductName, Category_id, Manufacturer_id, Supplier_id, UnitType_id, Description, Price, Discount, Stock, Image) VALUES (@art, @name, @cat, @manu, @supp, @unit, @desc, @price, @sale, @stock, @image)";

                using (MySqlConnection connection = db.getConnection())
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    connection.Open();
                    command.Parameters.AddWithValue("@art", textBoxArticle.Text);
                    command.Parameters.AddWithValue("@name", textBoxName.Text);
                    command.Parameters.AddWithValue("@cat", comboBoxCat.SelectedValue);
                    command.Parameters.AddWithValue("@manu", comboBoxManu.SelectedValue);
                    command.Parameters.AddWithValue("@supp", comboBoxSupp.SelectedValue);
                    command.Parameters.AddWithValue("@unit", comboBoxUnit.SelectedValue);
                    command.Parameters.AddWithValue("@desc", textBoxDesc.Text);
                    command.Parameters.AddWithValue("@price", textBoxPrice.Text.Replace(",","."));
                    command.Parameters.AddWithValue("@sale", textBoxSale.Text);
                    command.Parameters.AddWithValue("@stock", textBoxStock.Text);

                    if (pictureBoxImage.Image != null)
                    {
                        
                        using (MemoryStream ms = new MemoryStream())
                        {
                            pictureBoxImage.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                            command.Parameters.AddWithValue("@image", ms.ToArray());
                        }
                    }

                    else
                    {
                        command.Parameters.AddWithValue("@image", DBNull.Value);
                    }
                    
                    int rows = command.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("Товар успешно добавлен", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        DialogResult = DialogResult.OK;
                        this.Hide();
                        new AdminMainForm().Show();

                    }
                    else
                    {
                        MessageBox.Show("Не удалось добавить товар", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                }
            }

            catch (MySqlException ex)
            {
                MessageBox.Show("Ошибка базы данных" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            new AdminMainForm().Show();
        }
    }
}
