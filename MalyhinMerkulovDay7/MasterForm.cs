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
    public partial class MasterForm : Form
    {
        public MasterForm()
        {
            InitializeComponent();
        }
        private void MasterForm_Load(object sender, EventArgs e)
        {
            labelCurrentUser.Text = "Вы вошли как: " + UserSession.FullName;
            LoadMyRequests();
            LoadMyRequestsToComboBox();
        }

        private void LoadMyRequests()
        {
            DB db = new DB();
            DataTable table = new DataTable();

            string query = @"
                SELECT
                    r.idRequest AS 'Номер заявки',
                    r.startDate AS 'Дата начала',
                    r.completionDate AS 'Дата завершения',
                    tt.TechTypeName AS 'Тип техники',
                    r.climateTechModel AS 'Модель техники',
                    r.problemDescryption AS 'Описание проблемы',
                    rs.StatusName AS 'Статус заявки',
                    r.repairParts AS 'Запчасти',
                    CONCAT(u.surname, ' ', u.name, ' ', u.lastname) AS 'Клиент'
                FROM request r
                INNER JOIN techtype tt ON r.climateTechTypeID = tt.idtechType
                INNER JOIN requeststatus rs ON r.requestStatusID = rs.idrequestStatus
                INNER JOIN users u ON r.clientID = u.idusers
                WHERE r.masterID = @masterID";

            MySqlCommand command = new MySqlCommand(query, db.getConnection());
            command.Parameters.Add("@masterID", MySqlDbType.Int32).Value = UserSession.UserId;

            MySqlDataAdapter adapter = new MySqlDataAdapter(command);

            try
            {
                adapter.Fill(table);
                dataGridViewMyRequests.DataSource = table;
                dataGridViewMyRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки заявок: " + ex.Message);
            }
        }

        private void LoadMyRequestsToComboBox()
        {
            DB db = new DB();
            DataTable table = new DataTable();

            string query = @"
                SELECT idRequest, CONCAT('Заявка №', idRequest, ' - ', climateTechModel) AS RequestInfo
                FROM request
                WHERE masterID = @masterID";

            MySqlCommand command = new MySqlCommand(query, db.getConnection());
            command.Parameters.Add("@masterID", MySqlDbType.Int32).Value = UserSession.UserId;

            MySqlDataAdapter adapter = new MySqlDataAdapter(command);
            adapter.Fill(table);

            comboBoxMyRequests.DataSource = table;
            comboBoxMyRequests.DisplayMember = "RequestInfo";
            comboBoxMyRequests.ValueMember = "idRequest";
            comboBoxMyRequests.SelectedIndex = -1;
        }

        private void buttonAddComment_Click(object sender, EventArgs e)
        {
            if (comboBoxMyRequests.SelectedIndex == -1 || string.IsNullOrWhiteSpace(textBoxComment.Text))
            {
                MessageBox.Show("Выберите заявку и введите комментарий.");
                return;
            }

            DB db = new DB();

            string query = @"
                INSERT INTO comments (message, masterID, requestID)
                VALUES (@message, @masterID, @requestID)";

            MySqlCommand command = new MySqlCommand(query, db.getConnection());
            command.Parameters.Add("@message", MySqlDbType.VarChar).Value = textBoxComment.Text.Trim();
            command.Parameters.Add("@masterID", MySqlDbType.Int32).Value = UserSession.UserId;
            command.Parameters.Add("@requestID", MySqlDbType.Int32).Value = comboBoxMyRequests.SelectedValue;

            try
            {
                db.openConnection();

                if (command.ExecuteNonQuery() == 1)
                {
                    MessageBox.Show("Комментарий добавлен.");
                    textBoxComment.Clear();
                }
                else
                {
                    MessageBox.Show("Ошибка при добавлении комментария.");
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
