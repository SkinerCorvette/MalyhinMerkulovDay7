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
    public partial class ManagerForm : Form
    {
        private int selectedRequestId = -1;
        public ManagerForm()
        {
            InitializeComponent();
        }
        private void ManagerForm_Load(object sender, EventArgs e)
        {
            labelCurrentUser.Text = "Вы вошли как: " + UserSession.FullName;

            LoadTechTypes();
            LoadStatuses();
            LoadMasters();
            LoadClients();
            LoadRequests();
            LoadSortFields();

            checkBoxCompletionDateNull.Checked = true;
        }

        private void LoadRequests(string search = "", string orderBy = "", string orderDirection = "ASC")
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
                    CONCAT(u1.surname, ' ', u1.name, ' ', u1.lastname) AS 'Мастер',
                    CONCAT(u2.surname, ' ', u2.name, ' ', u2.lastname) AS 'Клиент'
                FROM request r
                INNER JOIN techtype tt ON r.climateTechTypeID = tt.idtechType
                INNER JOIN requeststatus rs ON r.requestStatusID = rs.idrequestStatus
                LEFT JOIN users u1 ON r.masterID = u1.idusers
                INNER JOIN users u2 ON r.clientID = u2.idusers
                WHERE 
                    CAST(r.idRequest AS CHAR) LIKE @search
                    OR tt.TechTypeName LIKE @search
                    OR r.climateTechModel LIKE @search
                    OR r.problemDescryption LIKE @search
                    OR rs.StatusName LIKE @search";

            if (!string.IsNullOrWhiteSpace(orderBy))
            {
                query += $" ORDER BY {orderBy} {orderDirection}";
            }

            MySqlCommand command = new MySqlCommand(query, db.getConnection());
            command.Parameters.Add("@search", MySqlDbType.VarChar).Value = "%" + search + "%";

            MySqlDataAdapter adapter = new MySqlDataAdapter(command);

            try
            {
                adapter.Fill(table);
                dataGridViewRequests.DataSource = table;
                dataGridViewRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки заявок: " + ex.Message);
            }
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

        private void LoadStatuses()
        {
            DB db = new DB();
            DataTable table = new DataTable();

            string query = "SELECT idrequestStatus, StatusName FROM requeststatus";
            MySqlDataAdapter adapter = new MySqlDataAdapter(query, db.getConnection());
            adapter.Fill(table);

            comboBoxRequestStatus.DataSource = table;
            comboBoxRequestStatus.DisplayMember = "StatusName";
            comboBoxRequestStatus.ValueMember = "idrequestStatus";
            comboBoxRequestStatus.SelectedIndex = -1;
        }

        private void LoadMasters()
        {
            DB db = new DB();
            DataTable table = new DataTable();

            string query = @"
                SELECT idusers, CONCAT(surname, ' ', name, ' ', lastname) AS FullName
                FROM users
                WHERE roleID = 2";

            MySqlDataAdapter adapter = new MySqlDataAdapter(query, db.getConnection());
            adapter.Fill(table);

            comboBoxMaster.DataSource = table;
            comboBoxMaster.DisplayMember = "FullName";
            comboBoxMaster.ValueMember = "idusers";
            comboBoxMaster.SelectedIndex = -1;
        }

        private void LoadClients()
        {
            DB db = new DB();
            DataTable table = new DataTable();

            string query = @"
                SELECT idusers, CONCAT(surname, ' ', name, ' ', lastname) AS FullName
                FROM users
                WHERE roleID = 3";

            MySqlDataAdapter adapter = new MySqlDataAdapter(query, db.getConnection());
            adapter.Fill(table);

            comboBoxClient.DataSource = table;
            comboBoxClient.DisplayMember = "FullName";
            comboBoxClient.ValueMember = "idusers";
            comboBoxClient.SelectedIndex = -1;
        }

        private void LoadSortFields()
        {
            comboBoxSortField.Items.Clear();
            comboBoxSortField.Items.Add("Дата начала");
            comboBoxSortField.Items.Add("Статус заявки");
            comboBoxSortField.Items.Add("Тип техники");

            comboBoxSortOrder.Items.Clear();
            comboBoxSortOrder.Items.Add("По возрастанию");
            comboBoxSortOrder.Items.Add("По убыванию");

            comboBoxSortField.SelectedIndex = 0;
            comboBoxSortOrder.SelectedIndex = 0;
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateFieldsForManager())
                return;

            DB db = new DB();

            string query = @"
                INSERT INTO request
                (startDate, completionDate, climateTechTypeID, climateTechModel, problemDescryption, requestStatusID, repairParts, masterID, clientID)
                VALUES
                (@startDate, @completionDate, @techTypeID, @techModel, @problemDescription, @statusID, @repairParts, @masterID, @clientID)";

            MySqlCommand command = new MySqlCommand(query, db.getConnection());

            command.Parameters.Add("@startDate", MySqlDbType.Date).Value = dateTimePickerStartDate.Value.Date;
            command.Parameters.Add("@completionDate", MySqlDbType.Date).Value =
                checkBoxCompletionDateNull.Checked ? (object)DBNull.Value : dateTimePickerCompletionDate.Value.Date;
            command.Parameters.Add("@techTypeID", MySqlDbType.Int32).Value = comboBoxTechType.SelectedValue;
            command.Parameters.Add("@techModel", MySqlDbType.VarChar).Value = textBoxTechModel.Text.Trim();
            command.Parameters.Add("@problemDescription", MySqlDbType.Text).Value = textBoxProblemDescription.Text.Trim();
            command.Parameters.Add("@statusID", MySqlDbType.Int32).Value = comboBoxRequestStatus.SelectedValue;
            command.Parameters.Add("@repairParts", MySqlDbType.VarChar).Value =
                string.IsNullOrWhiteSpace(textBoxRepairParts.Text) ? (object)DBNull.Value : textBoxRepairParts.Text.Trim();
            command.Parameters.Add("@masterID", MySqlDbType.Int32).Value =
                comboBoxMaster.SelectedIndex == -1 ? (object)DBNull.Value : comboBoxMaster.SelectedValue;
            command.Parameters.Add("@clientID", MySqlDbType.Int32).Value = comboBoxClient.SelectedValue;

            try
            {
                db.openConnection();

                if (command.ExecuteNonQuery() == 1)
                {
                    MessageBox.Show("Заявка успешно добавлена.");
                    LoadRequests();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Ошибка при добавлении заявки.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления: " + ex.Message);
            }
            finally
            {
                db.closeConnection();
            }
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            if (selectedRequestId == -1)
            {
                MessageBox.Show("Выберите заявку для редактирования.");
                return;
            }

            if (!ValidateFieldsForManager())
                return;

            DB db = new DB();

            string query = @"
                UPDATE request
                SET startDate = @startDate,
                    completionDate = @completionDate,
                    climateTechTypeID = @techTypeID,
                    climateTechModel = @techModel,
                    problemDescryption = @problemDescription,
                    requestStatusID = @statusID,
                    repairParts = @repairParts,
                    masterID = @masterID,
                    clientID = @clientID
                WHERE idRequest = @idRequest";

            MySqlCommand command = new MySqlCommand(query, db.getConnection());

            command.Parameters.Add("@startDate", MySqlDbType.Date).Value = dateTimePickerStartDate.Value.Date;
            command.Parameters.Add("@completionDate", MySqlDbType.Date).Value =
                checkBoxCompletionDateNull.Checked ? (object)DBNull.Value : dateTimePickerCompletionDate.Value.Date;
            command.Parameters.Add("@techTypeID", MySqlDbType.Int32).Value = comboBoxTechType.SelectedValue;
            command.Parameters.Add("@techModel", MySqlDbType.VarChar).Value = textBoxTechModel.Text.Trim();
            command.Parameters.Add("@problemDescription", MySqlDbType.Text).Value = textBoxProblemDescription.Text.Trim();
            command.Parameters.Add("@statusID", MySqlDbType.Int32).Value = comboBoxRequestStatus.SelectedValue;
            command.Parameters.Add("@repairParts", MySqlDbType.VarChar).Value =
                string.IsNullOrWhiteSpace(textBoxRepairParts.Text) ? (object)DBNull.Value : textBoxRepairParts.Text.Trim();
            command.Parameters.Add("@masterID", MySqlDbType.Int32).Value =
                comboBoxMaster.SelectedIndex == -1 ? (object)DBNull.Value : comboBoxMaster.SelectedValue;
            command.Parameters.Add("@clientID", MySqlDbType.Int32).Value = comboBoxClient.SelectedValue;
            command.Parameters.Add("@idRequest", MySqlDbType.Int32).Value = selectedRequestId;

            try
            {
                db.openConnection();

                if (command.ExecuteNonQuery() == 1)
                {
                    MessageBox.Show("Заявка успешно изменена.");
                    LoadRequests();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Ошибка при изменении заявки.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка обновления: " + ex.Message);
            }
            finally
            {
                db.closeConnection();
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (selectedRequestId == -1)
            {
                MessageBox.Show("Выберите заявку для удаления.");
                return;
            }

            DialogResult result = MessageBox.Show("Удалить выбранную заявку?", "Подтверждение", MessageBoxButtons.YesNo);
            if (result != DialogResult.Yes)
                return;

            DB db = new DB();

            string query = "DELETE FROM request WHERE idRequest = @idRequest";
            MySqlCommand command = new MySqlCommand(query, db.getConnection());
            command.Parameters.Add("@idRequest", MySqlDbType.Int32).Value = selectedRequestId;

            try
            {
                db.openConnection();

                if (command.ExecuteNonQuery() == 1)
                {
                    MessageBox.Show("Заявка удалена.");
                    LoadRequests();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Ошибка при удалении.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message);
            }
            finally
            {
                db.closeConnection();
            }
        }

        private void dataGridViewRequests_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewRequests.Rows[e.RowIndex];

                selectedRequestId = Convert.ToInt32(row.Cells["Номер заявки"].Value);
                dateTimePickerStartDate.Value = Convert.ToDateTime(row.Cells["Дата начала"].Value);

                if (row.Cells["Дата завершения"].Value == DBNull.Value || row.Cells["Дата завершения"].Value == null || row.Cells["Дата завершения"].Value.ToString() == "")
                {
                    checkBoxCompletionDateNull.Checked = true;
                }
                else
                {
                    checkBoxCompletionDateNull.Checked = false;
                    dateTimePickerCompletionDate.Value = Convert.ToDateTime(row.Cells["Дата завершения"].Value);
                }

                comboBoxTechType.Text = row.Cells["Тип техники"].Value.ToString();
                textBoxTechModel.Text = row.Cells["Модель техники"].Value.ToString();
                textBoxProblemDescription.Text = row.Cells["Описание проблемы"].Value.ToString();
                comboBoxRequestStatus.Text = row.Cells["Статус заявки"].Value.ToString();
                textBoxRepairParts.Text = row.Cells["Запчасти"].Value?.ToString() ?? "";
                comboBoxMaster.Text = row.Cells["Мастер"].Value?.ToString() ?? "";
                comboBoxClient.Text = row.Cells["Клиент"].Value.ToString();
            }
        }

        private void buttonRefresh_Click(object sender, EventArgs e)
        {
            LoadRequests();
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            LoadRequests(textBoxSearch.Text.Trim());
        }

        private void buttonSort_Click(object sender, EventArgs e)
        {
            string orderBy = "";
            string orderDirection = comboBoxSortOrder.SelectedIndex == 0 ? "ASC" : "DESC";

            switch (comboBoxSortField.Text)
            {
                case "Дата начала":
                    orderBy = "r.startDate";
                    break;
                case "Статус заявки":
                    orderBy = "rs.StatusName";
                    break;
                case "Тип техники":
                    orderBy = "tt.TechTypeName";
                    break;
                default:
                    orderBy = "r.idRequest";
                    break;
            }

            LoadRequests(textBoxSearch.Text.Trim(), orderBy, orderDirection);
        }

        private bool ValidateFieldsForManager()
        {
            if (comboBoxTechType.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(textBoxTechModel.Text) ||
                string.IsNullOrWhiteSpace(textBoxProblemDescription.Text) ||
                comboBoxRequestStatus.SelectedIndex == -1 ||
                comboBoxClient.SelectedIndex == -1)
            {
                MessageBox.Show("Заполните обязательные поля.");
                return false;
            }

            return true;
        }

        private void ClearFields()
        {
            selectedRequestId = -1;
            dateTimePickerStartDate.Value = DateTime.Now;
            dateTimePickerCompletionDate.Value = DateTime.Now;
            checkBoxCompletionDateNull.Checked = true;
            comboBoxTechType.SelectedIndex = -1;
            textBoxTechModel.Clear();
            textBoxProblemDescription.Clear();
            comboBoxRequestStatus.SelectedIndex = -1;
            textBoxRepairParts.Clear();
            comboBoxMaster.SelectedIndex = -1;
            comboBoxClient.SelectedIndex = -1;
        }
    }
}

