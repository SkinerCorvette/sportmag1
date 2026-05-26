using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SportStore123
{
    
    public partial class ManagerOrders : Form
    {
        BindingSource bindingSource;
        DataTable ordertable;
        public ManagerOrders()
        {
            InitializeComponent();
            LoadOrdersData();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            new ManagerMainForm().Show();
        }

        private void LoadOrdersData()
        {
            DB db = new DB();
            ordertable = new DataTable();
            bindingSource = new BindingSource();

            string query = "SELECT idOrders, ArticleOrder, FIO, OrderStatusName, Street, HouseNumber, OrderDate, DeliveryDate FROM Orders LEFT JOIN Clients ON Orders.User_id = Clients.idClients LEFT JOIN OrderStatus ON Orders.Status_id = OrderStatus.idOrderStatus " +
                "LEFT JOIN PickUpPoint ON Orders.Pickpoint_id";
            try
            {
                using (MySqlConnection connection = db.getConnection())
                using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection))
                {
                    adapter.Fill(ordertable);
                    bindingSource.DataSource = ordertable;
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
            ArtL.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            PointL.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString() + " " + dataGridView1.CurrentRow.Cells[5].Value.ToString();
            StatusL.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            DeliveryL.Text = dataGridView1.CurrentRow.Cells[7].Value.ToString();
            OrderL.Text = dataGridView1.CurrentRow.Cells[6].Value.ToString();

        }

        private void ManagerOrders_Load(object sender, EventArgs e)
        {
            labelFIO.Text = LoginForm1.FIO;
        }
    }
}
