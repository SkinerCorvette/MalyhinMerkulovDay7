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
    public partial class ClientForm : Form
    {
        public ClientForm()
        {
            InitializeComponent();
        }
        private void ClientForm_Load(object sender, EventArgs e)
        {
            labelCurrentUser.Text = "Вы вошли как: " + UserSession.FullName;
            LoadTechTypes();
            dateTimePickerStartDate.Value = DateTime.Now;
        }

        private void LoadTechTypes()
        {
            DB db = new DB();
            DataTable table = new DataTable();

            string query = "SELECT idtechType, TechTypeName FROM techtype";
            MySqlDataAdapter adapter = new MySqlDataAdapter(query, db.getConnection());
            adapter.Fill(table);

            comboBoxTechType.DataSource = table;
            comboBoxTechType.DisplayMember = "TechTypeName";
            comboBoxTechType.ValueMember = "idtechType";
            comboBoxTechType.SelectedIndex = -1;
        }

        private int GetNewRequestStatusId()
        {
            DB db = new DB();
            DataTable table = new DataTable();

            string query = "SELECT idrequestStatus FROM requeststatus WHERE StatusName = 'Новая заявка'";
            MySqlDataAdapter adapter = new MySqlDataAdapter(query, db.getConnection());
            adapter.Fill(table);

            if (table.Rows.Count > 0)
                return Convert.ToInt32(table.Rows[0]["idrequestStatus"]);

            return 1;
        }

        private void buttonCreateRequest_Click(object sender, EventArgs e)
        {
            if (comboBoxTechType.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(textBoxTechModel.Text) ||
                string.IsNullOrWhiteSpace(textBoxProblemDescription.Text))
            {
                MessageBox.Show("Заполните все поля.");
                return;
            }

            DB db = new DB();

            string query = @"
                INSERT INTO request
                (startDate, completionDate, climateTechTypeID, climateTechModel, problemDescryption, requestStatusID, repairParts, masterID, clientID)
                VALUES
                (@startDate, @completionDate, @techTypeID, @techModel, @problemDescription, @statusID, @repairParts, @masterID, @clientID)";

            MySqlCommand command = new MySqlCommand(query, db.getConnection());

            command.Parameters.Add("@startDate", MySqlDbType.Date).Value = dateTimePickerStartDate.Value.Date;
            command.Parameters.Add("@completionDate", MySqlDbType.Date).Value = DBNull.Value;
            command.Parameters.Add("@techTypeID", MySqlDbType.Int32).Value = comboBoxTechType.SelectedValue;
            command.Parameters.Add("@techModel", MySqlDbType.VarChar).Value = textBoxTechModel.Text.Trim();
            command.Parameters.Add("@problemDescription", MySqlDbType.Text).Value = textBoxProblemDescription.Text.Trim();
            command.Parameters.Add("@statusID", MySqlDbType.Int32).Value = GetNewRequestStatusId();
            command.Parameters.Add("@repairParts", MySqlDbType.VarChar).Value = DBNull.Value;
            command.Parameters.Add("@masterID", MySqlDbType.Int32).Value = DBNull.Value;
            command.Parameters.Add("@clientID", MySqlDbType.Int32).Value = UserSession.UserId;

            try
            {
                db.openConnection();

                if (command.ExecuteNonQuery() == 1)
                {
                    MessageBox.Show("Заявка успешно создана.");
                    comboBoxTechType.SelectedIndex = -1;
                    textBoxTechModel.Clear();
                    textBoxProblemDescription.Clear();
                }
                else
                {
                    MessageBox.Show("Ошибка создания заявки.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
            finally
            {
                db.closeConnection();
            }
        }
    }
}

