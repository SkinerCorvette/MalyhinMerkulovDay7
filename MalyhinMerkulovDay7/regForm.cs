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
    public partial class regForm : Form
    {
        public regForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxSurname.Text) ||
                string.IsNullOrWhiteSpace(textBoxName.Text) ||
                string.IsNullOrWhiteSpace(textBoxLastname.Text) ||
                string.IsNullOrWhiteSpace(textBoxPhone.Text) ||
                string.IsNullOrWhiteSpace(textBoxLogin.Text) ||
                string.IsNullOrWhiteSpace(textBoxPassword.Text))
            {
                MessageBox.Show("Заполните все поля.");
                return;
            }

            DB db = new DB();

            string query = "INSERT INTO users (surname, name, lastname, phone, login, password, roleID) VALUES (@surname, @name, @lastname, @phone, @login, @password, @roleID)";

            MySqlCommand command = new MySqlCommand(query, db.getConnection());
            command.Parameters.Add("@surname", MySqlDbType.VarChar).Value = textBoxSurname.Text.Trim();
            command.Parameters.Add("@name", MySqlDbType.VarChar).Value = textBoxName.Text.Trim();
            command.Parameters.Add("@lastname", MySqlDbType.VarChar).Value = textBoxLastname.Text.Trim();
            command.Parameters.Add("@phone", MySqlDbType.Int64).Value = Convert.ToInt64(textBoxPhone.Text.Trim());
            command.Parameters.Add("@login", MySqlDbType.VarChar).Value = textBoxLogin.Text.Trim();
            command.Parameters.Add("@password", MySqlDbType.VarChar).Value = textBoxPassword.Text.Trim();
            command.Parameters.Add("@roleID", MySqlDbType.Int32).Value = 3;

            try
            {
                db.openConnection();

                if (command.ExecuteNonQuery() == 1)
                {
                    MessageBox.Show("Регистрация прошла успешно.");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Ошибка регистрации.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при регистрации: " + ex.Message);
            }
            finally
            {
                db.closeConnection();
            }
        }
    }
}
