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
    public partial class LoginForm1 : Form
    {
        public static string FIO {  get; private set; }
        public LoginForm1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string login = loginField.Text;
            string pass = passField.Text;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            DB db = new DB();
            DataTable dt = new DataTable();
            try
            {
                string query = "SELECT idClients, FIO, Role_id FROM Clients WHERE Login = @log AND Password = @pass";
                using (MySqlConnection connection = db.getConnection())
                using (MySqlCommand command = new MySqlCommand(query, connection))
                using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                {
                    command.Parameters.AddWithValue("@log", login);
                    command.Parameters.AddWithValue("@pass", pass);

                    adapter.Fill(dt);

                    if (dt.Rows.Count == 1)
                    {
                        string roleID = dt.Rows[0]["Role_id"].ToString();
                        FIO = dt.Rows[0]["FIO"].ToString();

                        switch (roleID)
                        {
                            case "1":
                                MessageBox.Show("Вы вошли как администратор", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                this.Hide();
                                new AdminMainForm().Show();
                                break;

                            case "2":
                                MessageBox.Show("Вы вошли как менеджер", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                this.Hide();
                                new ManagerMainForm().Show();
                                break;

                            case "3":
                                MessageBox.Show("Вы вошли как клиент", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                this.Hide();
                                new ClientMainForm().Show();
                                break;
                        }
                    }

                    else
                    {
                        MessageBox.Show("Введен неверный логин или пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Ошибка базы данных" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void LoginForm1_Load(object sender, EventArgs e)
        {
            pictureBox1.Image = Image.FromFile(@"D:\logo.png");
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
        }
    }
}
