using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace UPPM06
{
    public partial class AdminForm : Form
    {
        private readonly string currentUserLogin;
        private bool isDragging = false;
        private Point lastCursor;
        private Point lastForm;

        private readonly SQLiteConnection conn;
        private SQLiteDataAdapter adapter;
        private SQLiteCommandBuilder builder;
        private DataTable currentTable;
        private string currentTableName = "";

        private ContextMenuStrip contextMenu;
        private ToolStripMenuItem deleteMenuItem;

        public AdminForm(string userLogin = "")
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

            currentUserLogin = userLogin;
            AdminFormLable.Text = $"Добро пожаловать (Администратор): {currentUserLogin}";

            // Подключаем обработчики перетаскивания
            panelButtons.MouseDown += AdminForm_MouseDown;
            panelButtons.MouseMove += AdminForm_MouseMove;
            panelButtons.MouseUp += AdminForm_MouseUp;

            panelTables.MouseDown += AdminForm_MouseDown;
            panelTables.MouseMove += AdminForm_MouseMove;
            panelTables.MouseUp += AdminForm_MouseUp;

            // Инициализация соединения
            conn = new SQLiteConnection("Data Source=UPPM06.db");
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            TableWorks.Visible = false;
            TableWorkers.Visible = false;
            TableAssignments.Visible = false;
            DeleteButton.Visible = false;

            DeleteButton = new Button
            {
                Text = "Удалить",
                BackColor = Color.IndianRed,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(20, 400),
                Size = new Size(120, 35)
            };
            DeleteButton.Click += DeleteButton_Click;

            this.Controls.Add(DeleteButton);

            // Контекстное меню
            contextMenu = new ContextMenuStrip();
            deleteMenuItem = new ToolStripMenuItem("Удалить запись");
            deleteMenuItem.Click += DeleteMenuItem_Click;
            contextMenu.Items.Add(deleteMenuItem);

            // Назначаем меню на все таблицы
            TableWorks.ContextMenuStrip = contextMenu;
            TableWorkers.ContextMenuStrip = contextMenu;
            TableAssignments.ContextMenuStrip = contextMenu;

            // Обработка ПКМ по строкам
            TableWorks.CellMouseDown += Table_CellMouseDown;
            TableWorkers.CellMouseDown += Table_CellMouseDown;
            TableAssignments.CellMouseDown += Table_CellMouseDown;
        }

        private void AdminForm_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = true;
                lastCursor = Cursor.Position;
                lastForm = this.Location;
            }
        }

        private void AdminForm_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                Point delta = new Point(Cursor.Position.X - lastCursor.X, Cursor.Position.Y - lastCursor.Y);
                this.Location = new Point(lastForm.X + delta.X, lastForm.Y + delta.Y);
            }
        }

        private void AdminForm_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
                isDragging = false;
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

        // ==================== ЗАГРУЗКА ТАБЛИЦ ====================
        private void LoadTable(string tableName, DataGridView grid)
{
    try
    {
        // Открываем соединение только если оно не открыто
        if (conn.State != ConnectionState.Open)
            conn.Open();

        adapter = new SQLiteDataAdapter($"SELECT * FROM {tableName}", conn);
        builder = new SQLiteCommandBuilder(adapter)
        {
            ConflictOption = ConflictOption.OverwriteChanges,
            SetAllValues = false
        };

        currentTable = new DataTable();
        adapter.Fill(currentTable);

        // Указываем, какой столбец является первичным ключом
        if (tableName == "works" && currentTable.Columns.Contains("work_id"))
            currentTable.PrimaryKey = new DataColumn[] { currentTable.Columns["work_id"] };
        else if (tableName == "workers" && currentTable.Columns.Contains("worker_id"))
            currentTable.PrimaryKey = new DataColumn[] { currentTable.Columns["worker_id"] };
        else if (tableName == "assignments" && currentTable.Columns.Contains("assignment_id"))
            currentTable.PrimaryKey = new DataColumn[] { currentTable.Columns["assignment_id"] };
        else if (tableName == "users" && currentTable.Columns.Contains("user_id"))
            currentTable.PrimaryKey = new DataColumn[] { currentTable.Columns["user_id"] };

        grid.DataSource = currentTable;
        currentTableName = tableName;

        // Делаем ключевую колонку только для чтения
        string keyColumn = "";
        if (tableName == "works")
        keyColumn = "work_id";
        else if (tableName == "workers")
        keyColumn = "worker_id";
        else if (tableName == "assignments")
        keyColumn = "assignment_id";
        else if (tableName == "users")
        keyColumn = "user_id";
        if (grid.Columns.Contains(keyColumn))
            grid.Columns[keyColumn].ReadOnly = false;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при загрузке таблицы: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
           // Закрываем соединение только если мы его открыли в этом методе
           if (conn.State == ConnectionState.Open)
               conn.Close();
        }
}

        private void TableWorksButton_Click(object sender, EventArgs e)
        {
            TableWorks.Visible = true;
            TableWorkers.Visible = false;
            TableAssignments.Visible = false;

            LoadTable("works", TableWorks);
            TableWorks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        private void TableWorkersButton_Click(object sender, EventArgs e)
        {
            TableWorks.Visible = false;
            TableWorkers.Visible = true;
            TableAssignments.Visible = false;

            LoadTable("workers", TableWorkers);
            TableWorkers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        private void TableAssignmentsButton_Click(object sender, EventArgs e)
        {
            TableWorks.Visible = false;
            TableWorkers.Visible = false;
            TableAssignments.Visible = true;

            LoadTable("assignments", TableAssignments);

            if (TableAssignments.Columns.Count >= 7)
            {
                TableAssignments.Columns[0].HeaderText = "ID Назначения";
                TableAssignments.Columns[1].HeaderText = "Название работы";
                TableAssignments.Columns[2].HeaderText = "ID Работника";
                TableAssignments.Columns[3].HeaderText = "Дата выдачи работы";
                TableAssignments.Columns[4].HeaderText = "Трудоёмкость";
                TableAssignments.Columns[5].HeaderText = "Плановая дата окончания";
                TableAssignments.Columns[6].HeaderText = "Реальная дата окончания";
            }

            TableAssignments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        // ==================== СОХРАНЕНИЕ ====================
        private void SaveChangesButton_Click(object sender, EventArgs e)
        {
            if (adapter == null || currentTable == null)
            {
                MessageBox.Show("Нет данных для сохранения.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                conn.Open();
                adapter.Update(currentTable);
                MessageBox.Show("Изменения успешно сохранены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conn.Close();
            }
        }

        // ==================== ВЫХОД ИЗ АККАУНТА ====================
        private void BackButton_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите выйти из аккаунта?", "Выход", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Registration Registration = new Registration();
                Registration.Show();
                Hide();
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            DeleteSelectedRow();
        }
        private void DeleteSelectedRow()
        {
            if (currentTable == null || adapter == null)
            {
                MessageBox.Show("Нет данных для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridView grid = null;

            if (TableWorks.Visible) grid = TableWorks;
            else if (TableWorkers.Visible) grid = TableWorkers;
            else if (TableAssignments.Visible) grid = TableAssignments;

            if (grid == null || grid.CurrentRow == null)
            {
                MessageBox.Show("Выберите строку для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Удалить выбранную запись?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            try
            {
                int rowIndex = grid.CurrentRow.Index;

                // Определяем имя ключевого столбца и значение ключа до удаления строки
                string keyColumn = null;
                if (currentTableName == "works") keyColumn = "work_id";
                else if (currentTableName == "workers") keyColumn = "worker_id";
                else if (currentTableName == "assignments") keyColumn = "assignment_id";

                object keyValue = null;
                if (!string.IsNullOrEmpty(keyColumn) && grid.Columns.Contains(keyColumn))
                    keyValue = grid.Rows[rowIndex].Cells[keyColumn].Value;

                // Удаляем зависимые записи из assignments, если необходимо
                if (currentTableName == "works" || currentTableName == "workers")
                {
                    if (keyValue != null)
                    {
                        if (conn.State != ConnectionState.Open)
                            conn.Open();

                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.CommandText = "PRAGMA foreign_keys = ON;";
                            cmd.ExecuteNonQuery();
                        }

                        using (var cmd = conn.CreateCommand())
                        {
                            if (currentTableName == "works")
                            {
                                cmd.CommandText = "DELETE FROM assignments WHERE work_id = @id";
                            }
                            else // workers
                            {
                                cmd.CommandText = "DELETE FROM assignments WHERE worker_id = @id";
                            }
                            cmd.Parameters.AddWithValue("@id", keyValue);
                            cmd.ExecuteNonQuery();
                        }

                        // Закрываем соединение, чтобы избежать состояния, когда другой код ожидает закрытое соединение
                        conn.Close();
                    }
                }

                // Удаляем строку из DataTable / DataGridView
                grid.Rows.RemoveAt(rowIndex); // удаляем из DataGridView (и DataTable)

                // Обновляем базу данных для текущей таблицы
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                // Включаем foreign keys и выполняем обновление
                new SQLiteCommand("PRAGMA foreign_keys = ON;", conn).ExecuteNonQuery();
                adapter.Update(currentTable); // обновляем базу

                MessageBox.Show("Запись успешно удалена.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Автообновление текущей таблицы без перезагрузки формы
                ReloadCurrentTable(grid);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        private void DeleteMenuItem_Click(object sender, EventArgs e)
        {
            DeleteSelectedRow();
        }

        private void Table_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                DataGridView grid = sender as DataGridView;
                grid.ClearSelection();
                grid.Rows[e.RowIndex].Selected = true;
                grid.CurrentCell = grid.Rows[e.RowIndex].Cells[e.ColumnIndex];
            }
        }

        private void ReloadCurrentTable(DataGridView grid)
        {
            if (currentTableName == "works")
                LoadTable("works", grid);
            else if (currentTableName == "workers")
                LoadTable("workers", grid);
            else if (currentTableName == "assignments")
                LoadTable("assignments", grid);
        }

        private void RequestsButton_Click(object sender, EventArgs e)
        {
            string login = currentUserLogin; // где пользователь вводит логин
            RequestsForm RequestsForm = new RequestsForm(login);
            RequestsForm.Show();
            Hide();
        }

        private void TableUsersButton_Click(object sender, EventArgs e)
        {
            TableWorks.Visible = false;
            TableWorkers.Visible = false;
            TableAssignments.Visible = true;

            LoadTable("users", TableAssignments);

            if (TableAssignments.Columns.Count >= 4)
            {
                TableAssignments.Columns[0].HeaderText = "ID Пользователя";
                TableAssignments.Columns[1].HeaderText = "Логин";
                TableAssignments.Columns[2].HeaderText = "Пароль";
                TableAssignments.Columns[3].HeaderText = "Админка";
            }

            TableAssignments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }
    }
}

