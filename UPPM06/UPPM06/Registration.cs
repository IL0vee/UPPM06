using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SQLite;

namespace UPPM06
{
    public partial class Registration : Form
    {
        // Для перетаскивания формы
        private bool isDragging = false;
        private Point lastCursor;
        private Point lastForm;

        public Registration()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

            // Подключаем обработчики для перетаскивания формы
            this.MouseDown += Registration_MouseDown;
            this.MouseMove += Registration_MouseMove;
            this.MouseUp += Registration_MouseUp;
        }

        // ===== Перетаскивание формы =====
        private void Registration_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = true;
                lastCursor = Cursor.Position;
                lastForm = this.Location;
            }
        }

        private void Registration_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                Point delta = new Point(Cursor.Position.X - lastCursor.X, Cursor.Position.Y - lastCursor.Y);
                this.Location = new Point(lastForm.X + delta.X, lastForm.Y + delta.Y);
            }
        }

        private void Registration_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = false;
            }
        }

        // ===== Выход из приложения =====
        private void ExitForm_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Вы уверены, что хотите выйти?", "Подтверждение выхода", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // ===== Свернуть форму =====
        private void RollUpForm_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        // ===== Авторизация =====
        private void AuthorizationButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LoginTextBox.Text) || string.IsNullOrWhiteSpace(PasswordTextBox.Text))
            {
                MessageBox.Show("Не все поля заполнены", "Error");
                return;
            }

            using (SQLiteConnection conn = new SQLiteConnection("Data Source=UPPM06.db"))
            {
                conn.Open();
                string query = "SELECT * FROM users WHERE login=@login AND password=@password";
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@login", LoginTextBox.Text);
                    cmd.Parameters.AddWithValue("@password", PasswordTextBox.Text);

                    using (SQLiteDataAdapter sda = new SQLiteDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        sda.Fill(dt);

                        if (dt.Rows.Count > 0)
                        {
                            object adminValue = dt.Rows[0]["admin"];
                            bool isAdmin = adminValue != DBNull.Value && Convert.ToInt32(adminValue) == 1;

                            if (isAdmin)
                            {
                                MessageBox.Show("Вы авторизовались как администратор", "Authorization successful");
                                string login = LoginTextBox.Text; // где пользователь вводит логин
                                AdminForm AdminForm = new AdminForm(login);
                                AdminForm.Show();
                                Hide();
                            }
                            else
                            {
                                MessageBox.Show("Вы авторизовались как пользователь", "Authorization successful");
                                string login = LoginTextBox.Text; // где пользователь вводит логин
                                UserForm userForm = new UserForm(login); // форма для обычного пользователя
                                userForm.Show();
                                Hide();
                                // Пример из формы регистрации / входа
                            }
                        }
                        else
                        {
                            MessageBox.Show("Ошибка авторизации", "Error");
                        }
                    }
                }
            }
        }

        // ===== Регистрация =====
        private void RegistrationButton_Click(object sender, EventArgs e)
        {
            string login = LoginTextBox.Text;
            string password = PasswordTextBox.Text;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Не все поля заполнены", "Error");
                return;
            }

            int adminValue = AdminCheckBox.Checked ? 1 : 0; // 1 если галочка отмечена

            using (SQLiteConnection conn = new SQLiteConnection("Data Source=UPPM06.db"))
            {
                conn.Open();

                string query = @"INSERT INTO users (login, password, admin) 
                                 VALUES (@login, @password, @admin)";

                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@password", password);
                    cmd.Parameters.AddWithValue("@admin", adminValue);

                    int number = cmd.ExecuteNonQuery();
                    if (number > 0)
                        MessageBox.Show("Регистрация завершена", "Registration successful");
                    else
                        MessageBox.Show("Ошибка при регистрации", "Error");
                }
            }
        }

        // ===== Видимость пароля =====
        private void PassVisibleButton_Click(object sender, EventArgs e)
        {
            PasswordTextBox.UseSystemPasswordChar = !PasswordTextBox.UseSystemPasswordChar;
        }

        private void PasswordTextBox_TextChanged(object sender, EventArgs e)
        {
            // Пароль по умолчанию скрыт
            PasswordTextBox.UseSystemPasswordChar = true;
        }
    }
}
