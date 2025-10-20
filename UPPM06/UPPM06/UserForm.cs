using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace UPPM06
{
    public partial class UserForm : Form
    {
        private readonly string currentUserLogin;
        private bool isDragging = false;
        private Point lastCursor;
        private Point lastForm;

        public UserForm(string userLogin = "")
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

            currentUserLogin = userLogin; // сохраняем логин

            // Отобразим логин на лейбле
            UserFormLable.Text = $"Добро пожаловать(Администратор): {currentUserLogin}";

            //Подключаем обработчики для перетаскивания формы
            panelButtons.MouseDown += UserForm_MouseDown;
            panelButtons.MouseMove += UserForm_MouseMove;
            panelButtons.MouseUp += UserForm_MouseUp;

            panelTables.MouseDown += UserForm_MouseDown;
            panelTables.MouseMove += UserForm_MouseMove;
            panelTables.MouseUp += UserForm_MouseUp;
        }
        private void UserForm_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = true;
                lastCursor = Cursor.Position;
                lastForm = this.Location;
            }
        }

        private void UserForm_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                Point delta = new Point(Cursor.Position.X - lastCursor.X, Cursor.Position.Y - lastCursor.Y);
                this.Location = new Point(lastForm.X + delta.X, lastForm.Y + delta.Y);
            }
        }

        private void UserForm_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = false;
            }
        }

        private void UserForm_Load(object sender, EventArgs e)
        {
            TableWorks.Visible = false;
            TableWorkers.Visible = false;
            TableAssignments.Visible = false;
        }
        private void ExitForm_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Вы уверены, что хотите выйти?", "Подтверждение выхода", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void RollUpForm_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
        private void TableWorksButton_Click(object sender, EventArgs e)
        {
            TableWorks.Visible = true;
            TableWorkers.Visible = false;
            TableAssignments.Visible = false;
            SQLiteConnection conn = new SQLiteConnection("Data Source=UPPM06.db");
            conn.Open();
            SQLiteDataAdapter sda = new SQLiteDataAdapter("SELECT * FROM works", conn);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            TableWorks.DataSource = dt;
            conn.Close();

            TableWorks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }
        private void TableWorkersButton_Click(object sender, EventArgs e)
        {
            TableWorks.Visible = false;
            TableWorkers.Visible = true;
            TableAssignments.Visible = false;
            SQLiteConnection conn = new SQLiteConnection("Data Source=UPPM06.db");
            conn.Open();
            SQLiteDataAdapter sda = new SQLiteDataAdapter("SELECT * FROM workers", conn);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            TableWorkers.DataSource = dt;
            conn.Close();

            TableWorkers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        private void TableAssignmentsButton_Click(object sender, EventArgs e)
        {
            TableWorks.Visible = false;
            TableWorkers.Visible = false;
            TableAssignments.Visible = true;

            using (SQLiteConnection conn = new SQLiteConnection("Data Source=UPPM06.db"))
            {
                conn.Open();
                SQLiteDataAdapter sda = new SQLiteDataAdapter("SELECT * FROM assignments", conn);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                TableAssignments.DataSource = dt;
                TableAssignments.Columns[0].HeaderText = "ID Назначения";
                TableAssignments.Columns[1].HeaderText = "Название работы";
                TableAssignments.Columns[2].HeaderText = "ФИО работника";
                TableAssignments.Columns[3].HeaderText = "Дата выдачи работы";
                TableAssignments.Columns[4].HeaderText = "Трудоёмкость";
                TableAssignments.Columns[5].HeaderText = "Плановая дата окончания";
                TableAssignments.Columns[6].HeaderText = "Реальная дата окончания";
                conn.Close();

                TableAssignments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            }
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Вы уверены, что хотите выйти из аккаунта?", "Подтверждение выхода", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                Registration Registration = new Registration();
                Registration.Show();
                Hide();
            }
        }
    }
}   