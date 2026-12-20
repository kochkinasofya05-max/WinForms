using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;

namespace Итоговый_проект_приложение
{
    public partial class MainForm : Form
    {
        string currentDbFile = "Группа 1.accdb";
        string connectionString => $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\{currentDbFile};";

        public MainForm()
        {
            InitializeComponent();
        }

        // Загрузка списка групп 
        private void LoadGroups()
        {
            comboBoxGroups.Items.Clear();
            string[] files = Directory.GetFiles(Application.StartupPath, "*.accdb");
            foreach (string file in files)
            {
                string name = Path.GetFileNameWithoutExtension(file);
                if (name != "Template")
                    comboBoxGroups.Items.Add(name);
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadGroups();
            if (comboBoxGroups.Items.Count > 0)
                comboBoxGroups.SelectedIndex = 0;
            LoadData();
        }

        // Загрузка данных с сортировкой по Number
        private void LoadData()
        {
            try
            {
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();

                    string query = "SELECT [Number], ID, LastName, FirstName, GroupName FROM Students ORDER BY [Number]";

                    OleDbDataAdapter adapter = new OleDbDataAdapter(query, connection);
                    DataTable studentsTable = new DataTable();
                    adapter.Fill(studentsTable);

                    dataGridViewStudents.DataSource = studentsTable;

                    // Заголовки
                    dataGridViewStudents.Columns["Number"].HeaderText = "№";
                    dataGridViewStudents.Columns["Number"].Width = 40;

                    dataGridViewStudents.Columns["ID"].HeaderText = "ID";
                    dataGridViewStudents.Columns["ID"].Width = 50;

                    dataGridViewStudents.Columns["LastName"].HeaderText = "Фамилия";
                    dataGridViewStudents.Columns["FirstName"].HeaderText = "Имя";
                    dataGridViewStudents.Columns["GroupName"].HeaderText = "Группа";

                    dataGridViewStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к БД: " + ex.Message, "Ошибка");
            }
        }

        // Кнопка "Добавить"
        private void buttonAdd_Click(object sender, EventArgs e)
        {
            string mode = "end";
            int position = 0;

            if (radioAddAtBeginning.Checked)
            {
                mode = "beginning";
            }
            else if (radioAddAtPosition.Checked)
            {
                mode = "position";
                if (!int.TryParse(textBoxAddPosition.Text, out position) || position <= 0)
                {
                    MessageBox.Show("Введите корректный номер позиции", "Ошибка");
                    return;
                }
            }

            AddStudentForm addForm = new AddStudentForm();
            addForm.Owner = this;
            addForm.ConnectionString = connectionString;
            addForm.AddMode = mode;
            addForm.Position = position;

            if (addForm.ShowDialog() == DialogResult.OK)
            {
                string selectedGroup = comboBoxGroups.SelectedItem?.ToString();

                LoadGroups();
                if (!string.IsNullOrEmpty(selectedGroup) && comboBoxGroups.Items.Contains(selectedGroup))
                    comboBoxGroups.SelectedItem = selectedGroup;

                if (comboBoxGroups.SelectedItem != null)
                    currentDbFile = comboBoxGroups.SelectedItem.ToString() + ".accdb";

                dataGridViewStudents.DataSource = null;
                dataGridViewStudents.Rows.Clear();
                LoadData();
            }
        }

        // Кнопка "Удалить"
        private void buttonDelete_Click(object sender, EventArgs e)
        {
            try
            {
                int idToDelete = -1;
                int NumberToDelete = -1;
                string confirmText = "";

                if (radioDeleteById.Checked)
                {
                    if (!int.TryParse(textBoxDeleteId.Text, out idToDelete))
                    {
                        MessageBox.Show("Введите корректный ID для удаления", "Ошибка");
                        return;
                    }

                    confirmText = $"Удалить студента с ID = {idToDelete}?";

                    bool found = false;
                    foreach (DataGridViewRow row in dataGridViewStudents.Rows)
                    {
                        if (row.Cells["ID"].Value != null &&
                            Convert.ToInt32(row.Cells["ID"].Value) == idToDelete)
                        {
                            NumberToDelete = Convert.ToInt32(row.Cells["Number"].Value);
                            found = true;
                            break;
                        }
                    }

                    if (!found)
                    {
                        MessageBox.Show($"Студент с ID = {idToDelete} не найден", "Ошибка");
                        return;
                    }
                }
                else if (radioDeleteByNumber.Checked)
                {
                    if (!int.TryParse(textBoxDeleteNumber.Text, out int rowNumber))
                    {
                        MessageBox.Show("Введите корректный номер строки", "Ошибка");
                        return;
                    }

                    confirmText = $"Удалить студента по номеру строки = {rowNumber}?";

                    bool found = false;
                    foreach (DataGridViewRow row in dataGridViewStudents.Rows)
                    {
                        if (row.Cells["Number"].Value != null &&
                            Convert.ToInt32(row.Cells["Number"].Value) == rowNumber)
                        {
                            idToDelete = Convert.ToInt32(row.Cells["ID"].Value);
                            NumberToDelete = rowNumber;
                            found = true;
                            break;
                        }
                    }

                    if (!found)
                    {
                        MessageBox.Show($"Студент с номером {rowNumber} не найден", "Ошибка");
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Выберите способ удаления: по ID или по номеру", "Внимание");
                    return;
                }

                if (MessageBox.Show(confirmText, "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                    return;

                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();

                    // 1. Удаляем по ID
                    string deleteQuery = "DELETE FROM Students WHERE ID = ?";
                    OleDbCommand deleteCmd = new OleDbCommand(deleteQuery, connection);
                    deleteCmd.Parameters.AddWithValue("?", idToDelete);
                    int rowsAffected = deleteCmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        // 2. Пересчитываем Number (убираем пропуск)
                        string reNumberQuery = "UPDATE Students SET [Number] = [Number] - 1 WHERE [Number] > ?";
                        OleDbCommand reNumberCmd = new OleDbCommand(reNumberQuery, connection);
                        reNumberCmd.Parameters.AddWithValue("?", NumberToDelete);
                        reNumberCmd.ExecuteNonQuery();

                        MessageBox.Show("Студент успешно удален", "Успех");
                    }
                    else
                    {
                        MessageBox.Show("Студент с таким ID не найден в базе", "Ошибка");
                    }
                }

                dataGridViewStudents.DataSource = null;
                dataGridViewStudents.Rows.Clear();
                LoadData();

                textBoxDeleteId.Clear();
                textBoxDeleteNumber.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message, "Ошибка");
            }
        }

        // Кнопка "Сохранить" (вести изменение)
        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            if (!radioById.Checked && !radioByNumber.Checked)
            {
                MessageBox.Show("Выберите способ поиска: по ID или по номеру", "Внимание");
                return;
            }

            string newLastName = textBoxLastName.Text.Trim();
            string newFirstName = textBoxFirstName.Text.Trim();
            string newGroup = textBoxGroup.Text.Trim();

            if (newLastName == "" || newFirstName == "" || newGroup == "")
            {
                MessageBox.Show("Заполните новые Фамилию, Имя и Группу", "Внимание");
                return;
            }

            try
            {
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();

                    int idToUpdate = -1;

                    if (radioById.Checked)
                    {
                        if (!int.TryParse(textBoxEditId.Text, out idToUpdate))
                        {
                            MessageBox.Show("Введите корректный ID", "Ошибка");
                            return;
                        }

                        bool found = false;
                        foreach (DataGridViewRow row in dataGridViewStudents.Rows)
                        {
                            if (row.Cells["ID"].Value != null &&
                                Convert.ToInt32(row.Cells["ID"].Value) == idToUpdate)
                            {
                                found = true;
                                break;
                            }
                        }

                        if (!found)
                        {
                            MessageBox.Show($"Студент с ID = {idToUpdate} не найден", "Ошибка");
                            return;
                        }
                    }
                    else if (radioByNumber.Checked)
                    {
                        if (!int.TryParse(textBoxEditNumber.Text, out int rowNumber))
                        {
                            MessageBox.Show("Введите корректный номер строки", "Ошибка");
                            return;
                        }

                        bool found = false;
                        foreach (DataGridViewRow row in dataGridViewStudents.Rows)
                        {
                            if (row.Cells["Number"].Value != null &&
                                Convert.ToInt32(row.Cells["Number"].Value) == rowNumber)
                            {
                                idToUpdate = Convert.ToInt32(row.Cells["ID"].Value);
                                found = true;
                                break;
                            }
                        }

                        if (!found)
                        {
                            MessageBox.Show($"Студент с номером {rowNumber} не найден", "Ошибка");
                            return;
                        }
                    }

                    string query = "UPDATE Students SET LastName = ?, FirstName = ?, GroupName = ? WHERE ID = ?";
                    OleDbCommand command = new OleDbCommand(query, connection);
                    command.Parameters.AddWithValue("?", newLastName);
                    command.Parameters.AddWithValue("?", newFirstName);
                    command.Parameters.AddWithValue("?", newGroup);
                    command.Parameters.AddWithValue("?", idToUpdate);

                    int rowsAffected = command.ExecuteNonQuery();
                    if (rowsAffected > 0)
                        MessageBox.Show("Данные студента обновлены");
                    else
                        MessageBox.Show("Студент с таким ID не найден");
                }

                dataGridViewStudents.DataSource = null;
                dataGridViewStudents.Rows.Clear();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка обновления: " + ex.Message);
            }
        }

        // Выгрузка в Excel
        private void buttonExportExcel_Click(object sender, EventArgs e)
        {
            try
            {
                Excel.Application excelApp = new Excel.Application();
                excelApp.Visible = true;
                excelApp.Workbooks.Add();
                Excel.Worksheet worksheet = (Excel.Worksheet)excelApp.ActiveSheet;

                worksheet.Cells[1, 1] = "Фамилия";
                worksheet.Cells[1, 2] = "Имя";
                worksheet.Cells[1, 3] = "Группа";

                string[] files = Directory.GetFiles(Application.StartupPath, "*.accdb");
                List<(string LastName, string FirstName, string GroupName)> allStudents = new List<(string, string, string)>();

                foreach (string file in files)
                {
                    string fileName = Path.GetFileNameWithoutExtension(file);
                    if (fileName == "Template") continue;

                    string connStr = $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={file};";
                    using (OleDbConnection connection = new OleDbConnection(connStr))
                    {
                        connection.Open();
                        string query = "SELECT LastName, FirstName, GroupName FROM Students";
                        OleDbCommand command = new OleDbCommand(query, connection);
                        OleDbDataReader reader = command.ExecuteReader();

                        while (reader.Read())
                        {
                            allStudents.Add((
                                reader["LastName"].ToString(),
                                reader["FirstName"].ToString(),
                                reader["GroupName"].ToString()
                            ));
                        }
                        reader.Close();
                    }
                }

                allStudents.Sort((a, b) => string.Compare(a.LastName, b.LastName, StringComparison.OrdinalIgnoreCase));

                int row = 2;
                foreach (var student in allStudents)
                {
                    worksheet.Cells[row, 1] = student.LastName;
                    worksheet.Cells[row, 2] = student.FirstName;
                    worksheet.Cells[row, 3] = student.GroupName;
                    row++;
                }

                worksheet.Columns.AutoFit();
                MessageBox.Show($"Общий список ({allStudents.Count} студентов) выгружен в Excel", "Успешная выгрузка");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при экспорте в Excel: " + ex.Message, "Ошибка");
            }
        }

        // Кнопка "Создать БД"
        private void buttonCreateDb_Click(object sender, EventArgs e)
        {
            string groupName = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите название новой группы:",
                "Создание БД", "Группа ");

            if (string.IsNullOrWhiteSpace(groupName)) return;

            string templatePath = Path.Combine(Application.StartupPath, "Template.accdb");
            string newFilePath = Path.Combine(Application.StartupPath, groupName + ".accdb");

            if (File.Exists(newFilePath))
            {
                MessageBox.Show("База для такой группы уже существует!", "Ошибка");
                return;
            }

            File.Copy(templatePath, newFilePath);
            MessageBox.Show($"База для группы '{groupName}' создана", "Создание завершено");

            comboBoxGroups.Items.Add(groupName);
            comboBoxGroups.SelectedItem = groupName;
            currentDbFile = groupName + ".accdb";
            LoadData();
        }

        private void comboBoxGroups_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxGroups.SelectedItem != null)
            {
                currentDbFile = comboBoxGroups.SelectedItem.ToString() + ".accdb";
                LoadData();
            }
        }

        private void radioAddAtPosition_CheckedChanged(object sender, EventArgs e)
        {
            textBoxAddPosition.Enabled = radioAddAtPosition.Checked;
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Кнопка "Удалить группу" (button1)
        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBoxGroups.SelectedItem == null)
            {
                MessageBox.Show("Выберите группу для удаления", "Внимание");
                return;
            }

            string groupName = comboBoxGroups.SelectedItem.ToString();
            string filePath = Path.Combine(Application.StartupPath, groupName + ".accdb");

            if (!File.Exists(filePath))
            {
                MessageBox.Show("Файл базы данных не найден", "Ошибка");
                return;
            }

            if (MessageBox.Show($"Удалить базу группы '{groupName}'? Все данные будут потеряны!", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                return;

            try
            {
                File.Delete(filePath);
                MessageBox.Show($"'{groupName}' удалена", "Успешное удаление");

                LoadGroups();

                if (comboBoxGroups.Items.Count == 0)
                {
                    dataGridViewStudents.DataSource = null;
                    dataGridViewStudents.Rows.Clear();
                    currentDbFile = "";
                }
                else
                {
                    comboBoxGroups.SelectedIndex = 0;
                    currentDbFile = comboBoxGroups.SelectedItem.ToString() + ".accdb";
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления базы: " + ex.Message, "Ошибка");
            }
        }
    }
}