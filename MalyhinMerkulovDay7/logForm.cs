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

namespace MalyhinMerkulovDay7
{
    public partial class logForm : Form
    {
        public logForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxLogin.Text) ||
               string.IsNullOrWhiteSpace(textBoxPassword.Text))
            {
                MessageBox.Show("Введите логин и пароль.");
                return;
            }

            DB db = new DB();
            DataTable table = new DataTable();

            string query = "SELECT idusers, surname, name, lastname, roleID, RoleName FROM users INNER JOIN role r ON roleID = idRole WHERE login = @login AND password = @password";

            MySqlCommand command = new MySqlCommand(query, db.getConnection());
            command.Parameters.Add("@login", MySqlDbType.VarChar).Value = textBoxLogin.Text.Trim();
            command.Parameters.Add("@password", MySqlDbType.VarChar).Value = textBoxPassword.Text.Trim();

            MySqlDataAdapter adapter = new MySqlDataAdapter(command);

            try
            {
                adapter.Fill(table);

                if (table.Rows.Count > 0)
                {
                    UserSession.UserId = Convert.ToInt32(table.Rows[0]["idusers"]);
                    UserSession.FullName = $"{table.Rows[0]["surname"]} {table.Rows[0]["name"]} {table.Rows[0]["lastname"]}";
                    UserSession.RoleId = Convert.ToInt32(table.Rows[0]["roleID"]);
                    UserSession.RoleName = table.Rows[0]["RoleName"].ToString();

                    MessageBox.Show("Авторизация успешна.");

                    this.Hide();

                    if (UserSession.RoleId == 1)
                    {
                        ManagerForm managerForm = new ManagerForm();
                        managerForm.ShowDialog();
                    }
                    else if (UserSession.RoleId == 2)
                    {
                        MasterForm masterForm = new MasterForm();
                        masterForm.ShowDialog();
                    }
                    else if (UserSession.RoleId == 3)
                    {
                        ClientForm clientForm = new ClientForm();
                        clientForm.ShowDialog();
                    }
                    else
                    {
                        MessageBox.Show("Неизвестная роль пользователя.");
                    }

                    this.Show();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при авторизации: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            regForm regForm = new regForm();
            regForm.Show();
        }
    }
}
