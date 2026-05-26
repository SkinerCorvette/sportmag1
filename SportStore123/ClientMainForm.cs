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
    public partial class ClientMainForm : Form
    {
        BindingSource bindingSource;
        DataTable prodtable;
        public ClientMainForm()
        {
            InitializeComponent();
            LoadProdData();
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

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            new LoginForm1().Show();
        }
    }
}
