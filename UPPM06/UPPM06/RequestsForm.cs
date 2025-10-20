using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace UPPM06
{
    public partial class RequestsForm : Form
    {
        private readonly string currentUserLogin;
        private bool isDragging = false;
        private Point lastCursor;
        private Point lastForm;

        private readonly SQLiteConnection conn;

        public RequestsForm(string userLogin = "")
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

            currentUserLogin = userLogin;
            RequestsFormLabel.Text = $"Добро пожаловать (Администратор): {currentUserLogin}";

            // Подключаем обработчики перетаскивания
            panelButtons.MouseDown += RequestsForm_MouseDown;
            panelButtons.MouseMove += RequestsForm_MouseMove;
            panelButtons.MouseUp += RequestsForm_MouseUp;

            panelTables.MouseDown += RequestsForm_MouseDown;
            panelTables.MouseMove += RequestsForm_MouseMove;
            panelTables.MouseUp += RequestsForm_MouseUp;

            // Инициализация соединения
            conn = new SQLiteConnection("Data Source=UPPM06.db");
        }

        private void RequestsForm_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = true;
                lastCursor = Cursor.Position;
                lastForm = this.Location;
            }
        }

        private void RequestsForm_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                Point delta = new Point(Cursor.Position.X - lastCursor.X, Cursor.Position.Y - lastCursor.Y);
                this.Location = new Point(lastForm.X + delta.X, lastForm.Y + delta.Y);
            }
        }

        private void RequestsForm_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
                isDragging = false;
        }

        private void RequestsForm_Load(object sender, EventArgs e)
        {
            TableRequests.Visible = false;
        }

        private void ExitForm_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите выйти?", "Выход", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            Application.Exit();
        }

        private void RollUpForm_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            string login = currentUserLogin; // где пользователь вводит логин
            AdminForm AdminForm = new AdminForm(login);
            AdminForm.Show();
            Hide();
        }

        private void RequestsButton1_Click(object sender, EventArgs e)
        {
            TableRequests.Visible = true;
            string query = "SELECT \r\n    a.assignment_id AS \"ID поручения\",\r\n    e.full_name AS \"Сотрудник\",\r\n    e.position AS \"Должность\",\r\n    w.code AS \"Шифр работы\",\r\n    w.name AS \"Название работы\",\r\n    a.issue_date AS \"Дата выдачи поручения\",\r\n    a.labor_intensity AS \"Трудоемкость поручения\",\r\n    a.planned_end_date AS \"Плановая дата окончания\",\r\n    a.actual_end_date AS \"Реальная дата окончания\"\r\nFROM assignments a\r\nJOIN workers e ON a.worker_id = e.worker_id\r\nJOIN works w ON a.work_id = w.work_id\r\nWHERE a.actual_end_date <= a.planned_end_date\r\nORDER BY a.actual_end_date;";

            SQLiteCommand cmd = new SQLiteCommand(query, conn);

            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                SQLiteDataReader reader = cmd.ExecuteReader();
                DataTable dataTable = new DataTable();
                dataTable.Load(reader);
                TableRequests.DataSource = dataTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        private void RequestsButton2_Click(object sender, EventArgs e)
        {
            TableRequests.Visible = false;
            string query = "UPDATE sqlite_sequence SET seq = 0 WHERE name = 'users';\r\nUPDATE sqlite_sequence SET seq = 0 WHERE name = 'assignments';\r\nUPDATE sqlite_sequence SET seq = 0 WHERE name = 'workers';\r\nUPDATE sqlite_sequence SET seq = 0 WHERE name = 'works';";

            SQLiteCommand cmd = new SQLiteCommand(query, conn);

            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                SQLiteDataReader reader = cmd.ExecuteReader();
                DataTable dataTable = new DataTable();
                dataTable.Load(reader);
                TableRequests.DataSource = dataTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }
    }
}
