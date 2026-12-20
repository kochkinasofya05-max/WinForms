using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace Итоговый_проект_приложение
{
    public partial class AddStudentForm : Form
    {
        public string ConnectionString { get; set; }
        public string AddMode { get; set; }
        public int Position { get; set; }

        public AddStudentForm()
        {
            InitializeComponent();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonSaveStudent_Click(object sender, EventArgs e)
        {
            string lastName = textBoxLastName.Text.Trim();
            string firstName = textBoxFirstName.Text.Trim();
            string groupName = textBoxGroupName.Text.Trim();

            if (lastName == "" || firstName == "" || groupName == "")
            {
                MessageBox.Show("Заполните фамилию, имя и группу", "Внимание");
                return;
            }

            try
            {
                using (OleDbConnection connection = new OleDbConnection(ConnectionString))
                {
                    connection.Open();

                    int newNumber = 1;

                    if (AddMode == "end")
                    {
                        string maxQuery = "SELECT MAX([Number]) FROM Students";
                        OleDbCommand maxCmd = new OleDbCommand(maxQuery, connection);
                        object result = maxCmd.ExecuteScalar();
                        newNumber = (result == null || result == DBNull.Value) ? 1 : Convert.ToInt32(result) + 1;
                    }
                    else if (AddMode == "beginning")
                    {
                        string shiftQuery = "UPDATE Students SET [Number] = [Number] + 1";
                        OleDbCommand shiftCmd = new OleDbCommand(shiftQuery, connection);
                        shiftCmd.ExecuteNonQuery();
                        newNumber = 1;
                    }
                    else if (AddMode == "position")
                    {
                        string shiftQuery = "UPDATE Students SET [Number] = [Number] + 1 WHERE [Number] >= ?";
                        OleDbCommand shiftCmd = new OleDbCommand(shiftQuery, connection);
                        shiftCmd.Parameters.AddWithValue("?", Position);
                        shiftCmd.ExecuteNonQuery();
                        newNumber = Position;
                    }

                    string insertQuery = "INSERT INTO Students (LastName, FirstName, GroupName, [Number]) VALUES (?, ?, ?, ?)";
                    OleDbCommand insertCmd = new OleDbCommand(insertQuery, connection);
                    insertCmd.Parameters.AddWithValue("?", lastName);
                    insertCmd.Parameters.AddWithValue("?", firstName);
                    insertCmd.Parameters.AddWithValue("?", groupName);
                    insertCmd.Parameters.AddWithValue("?", newNumber);
                    insertCmd.ExecuteNonQuery();

                    MessageBox.Show("Студент добавлен!", "Успешное добавление");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления: " + ex.Message, "Ошибка");
            }
        }
    }
}