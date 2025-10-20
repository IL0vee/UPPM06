namespace UPPM06
{
    partial class AdminForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle19 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.RequestsButton = new System.Windows.Forms.Button();
            this.SaveChangesButton = new System.Windows.Forms.Button();
            this.BackButton = new System.Windows.Forms.Button();
            this.TableWorksButton = new System.Windows.Forms.Button();
            this.TableWorkersButton = new System.Windows.Forms.Button();
            this.TableAssignmentsButton = new System.Windows.Forms.Button();
            this.DeleteButton = new System.Windows.Forms.Button();
            this.TableAssignments = new System.Windows.Forms.DataGridView();
            this.TableWorkers = new System.Windows.Forms.DataGridView();
            this.worker_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.full_name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.position = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.personnel_number = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TableWorks = new System.Windows.Forms.DataGridView();
            this.work_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.code = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.labor_intensity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.end_date = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ExitForm = new System.Windows.Forms.Button();
            this.RollUpForm = new System.Windows.Forms.Button();
            this.panelTables = new System.Windows.Forms.Panel();
            this.AdminFormLable = new System.Windows.Forms.Label();
            this.TableUsersButton = new System.Windows.Forms.Button();
            this.panelButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TableAssignments)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TableWorkers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TableWorks)).BeginInit();
            this.panelTables.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelButtons
            // 
            this.panelButtons.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.panelButtons.Controls.Add(this.TableUsersButton);
            this.panelButtons.Controls.Add(this.RequestsButton);
            this.panelButtons.Controls.Add(this.SaveChangesButton);
            this.panelButtons.Controls.Add(this.BackButton);
            this.panelButtons.Controls.Add(this.TableWorksButton);
            this.panelButtons.Controls.Add(this.TableWorkersButton);
            this.panelButtons.Controls.Add(this.TableAssignmentsButton);
            this.panelButtons.Location = new System.Drawing.Point(0, 0);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(200, 450);
            this.panelButtons.TabIndex = 0;
            // 
            // RequestsButton
            // 
            this.RequestsButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.RequestsButton.FlatAppearance.BorderSize = 0;
            this.RequestsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.RequestsButton.ForeColor = System.Drawing.Color.White;
            this.RequestsButton.Location = new System.Drawing.Point(24, 326);
            this.RequestsButton.Name = "RequestsButton";
            this.RequestsButton.Size = new System.Drawing.Size(150, 50);
            this.RequestsButton.TabIndex = 5;
            this.RequestsButton.Text = "Запросы";
            this.RequestsButton.UseVisualStyleBackColor = false;
            this.RequestsButton.Click += new System.EventHandler(this.RequestsButton_Click);
            // 
            // SaveChangesButton
            // 
            this.SaveChangesButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.SaveChangesButton.FlatAppearance.BorderSize = 0;
            this.SaveChangesButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SaveChangesButton.ForeColor = System.Drawing.Color.White;
            this.SaveChangesButton.Location = new System.Drawing.Point(24, 270);
            this.SaveChangesButton.Name = "SaveChangesButton";
            this.SaveChangesButton.Size = new System.Drawing.Size(150, 50);
            this.SaveChangesButton.TabIndex = 4;
            this.SaveChangesButton.Text = "Сохранить";
            this.SaveChangesButton.UseVisualStyleBackColor = false;
            this.SaveChangesButton.Click += new System.EventHandler(this.SaveChangesButton_Click);
            // 
            // BackButton
            // 
            this.BackButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.BackButton.FlatAppearance.BorderSize = 0;
            this.BackButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BackButton.ForeColor = System.Drawing.Color.White;
            this.BackButton.Location = new System.Drawing.Point(24, 388);
            this.BackButton.Name = "BackButton";
            this.BackButton.Size = new System.Drawing.Size(150, 50);
            this.BackButton.TabIndex = 3;
            this.BackButton.Text = "Выйти из аккаунта";
            this.BackButton.UseVisualStyleBackColor = false;
            this.BackButton.Click += new System.EventHandler(this.BackButton_Click);
            // 
            // TableWorksButton
            // 
            this.TableWorksButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.TableWorksButton.FlatAppearance.BorderSize = 0;
            this.TableWorksButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.TableWorksButton.ForeColor = System.Drawing.Color.White;
            this.TableWorksButton.Location = new System.Drawing.Point(24, 46);
            this.TableWorksButton.Name = "TableWorksButton";
            this.TableWorksButton.Size = new System.Drawing.Size(150, 50);
            this.TableWorksButton.TabIndex = 0;
            this.TableWorksButton.Text = "Таблица \"Работа\"";
            this.TableWorksButton.UseVisualStyleBackColor = false;
            this.TableWorksButton.Click += new System.EventHandler(this.TableWorksButton_Click);
            // 
            // TableWorkersButton
            // 
            this.TableWorkersButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.TableWorkersButton.FlatAppearance.BorderSize = 0;
            this.TableWorkersButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.TableWorkersButton.ForeColor = System.Drawing.Color.White;
            this.TableWorkersButton.Location = new System.Drawing.Point(24, 102);
            this.TableWorkersButton.Name = "TableWorkersButton";
            this.TableWorkersButton.Size = new System.Drawing.Size(150, 50);
            this.TableWorkersButton.TabIndex = 1;
            this.TableWorkersButton.Text = "Таблица \"Работники\"";
            this.TableWorkersButton.UseVisualStyleBackColor = false;
            this.TableWorkersButton.Click += new System.EventHandler(this.TableWorkersButton_Click);
            // 
            // TableAssignmentsButton
            // 
            this.TableAssignmentsButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.TableAssignmentsButton.FlatAppearance.BorderSize = 0;
            this.TableAssignmentsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.TableAssignmentsButton.ForeColor = System.Drawing.Color.White;
            this.TableAssignmentsButton.Location = new System.Drawing.Point(24, 158);
            this.TableAssignmentsButton.Name = "TableAssignmentsButton";
            this.TableAssignmentsButton.Size = new System.Drawing.Size(150, 50);
            this.TableAssignmentsButton.TabIndex = 2;
            this.TableAssignmentsButton.Text = "Таблица \"Назначения\"";
            this.TableAssignmentsButton.UseVisualStyleBackColor = false;
            this.TableAssignmentsButton.Click += new System.EventHandler(this.TableAssignmentsButton_Click);
            // 
            // DeleteButton
            // 
            this.DeleteButton.BackColor = System.Drawing.Color.Black;
            this.DeleteButton.FlatAppearance.BorderSize = 0;
            this.DeleteButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.DeleteButton.ForeColor = System.Drawing.Color.White;
            this.DeleteButton.Location = new System.Drawing.Point(432, 388);
            this.DeleteButton.Name = "DeleteButton";
            this.DeleteButton.Size = new System.Drawing.Size(150, 50);
            this.DeleteButton.TabIndex = 5;
            this.DeleteButton.UseVisualStyleBackColor = false;
            this.DeleteButton.Click += new System.EventHandler(this.DeleteButton_Click);
            // 
            // TableAssignments
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.TableAssignments.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.TableAssignments.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.TableAssignments.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.TableAssignments.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(120)))), ((int)(((byte)(200)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.TableAssignments.DefaultCellStyle = dataGridViewCellStyle3;
            this.TableAssignments.EnableHeadersVisualStyles = false;
            this.TableAssignments.GridColor = System.Drawing.Color.Gray;
            this.TableAssignments.Location = new System.Drawing.Point(25, 55);
            this.TableAssignments.Name = "TableAssignments";
            this.TableAssignments.RowHeadersVisible = false;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.TableAssignments.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.TableAssignments.Size = new System.Drawing.Size(555, 383);
            this.TableAssignments.TabIndex = 0;
            // 
            // TableWorkers
            // 
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.TableWorkers.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
            this.TableWorkers.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.TableWorkers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.TableWorkers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.TableWorkers.ColumnHeadersHeight = 40;
            this.TableWorkers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.worker_id,
            this.full_name,
            this.position,
            this.personnel_number});
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(120)))), ((int)(((byte)(200)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.TableWorkers.DefaultCellStyle = dataGridViewCellStyle9;
            this.TableWorkers.EnableHeadersVisualStyles = false;
            this.TableWorkers.GridColor = System.Drawing.Color.Gray;
            this.TableWorkers.Location = new System.Drawing.Point(25, 55);
            this.TableWorkers.Name = "TableWorkers";
            this.TableWorkers.RowHeadersVisible = false;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.TableWorkers.RowsDefaultCellStyle = dataGridViewCellStyle10;
            this.TableWorkers.Size = new System.Drawing.Size(555, 383);
            this.TableWorkers.TabIndex = 0;
            // 
            // worker_id
            // 
            this.worker_id.DataPropertyName = "worker_id";
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.worker_id.DefaultCellStyle = dataGridViewCellStyle7;
            this.worker_id.HeaderText = "ID Работника";
            this.worker_id.Name = "worker_id";
            // 
            // full_name
            // 
            this.full_name.DataPropertyName = "full_name";
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.full_name.DefaultCellStyle = dataGridViewCellStyle8;
            this.full_name.HeaderText = "ФИО работника";
            this.full_name.Name = "full_name";
            // 
            // position
            // 
            this.position.DataPropertyName = "position";
            this.position.HeaderText = "Должность";
            this.position.Name = "position";
            // 
            // personnel_number
            // 
            this.personnel_number.DataPropertyName = "personnel_number";
            this.personnel_number.HeaderText = "Табельный номер";
            this.personnel_number.Name = "personnel_number";
            // 
            // TableWorks
            // 
            dataGridViewCellStyle11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.TableWorks.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle11;
            this.TableWorks.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.TableWorks.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle12.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.TableWorks.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle12;
            this.TableWorks.ColumnHeadersHeight = 40;
            this.TableWorks.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.work_id,
            this.code,
            this.name,
            this.labor_intensity,
            this.end_date});
            dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle18.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle18.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle18.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle18.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(120)))), ((int)(((byte)(200)))));
            dataGridViewCellStyle18.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle18.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.TableWorks.DefaultCellStyle = dataGridViewCellStyle18;
            this.TableWorks.EnableHeadersVisualStyles = false;
            this.TableWorks.GridColor = System.Drawing.Color.Gray;
            this.TableWorks.Location = new System.Drawing.Point(25, 55);
            this.TableWorks.Name = "TableWorks";
            this.TableWorks.RowHeadersVisible = false;
            dataGridViewCellStyle19.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.TableWorks.RowsDefaultCellStyle = dataGridViewCellStyle19;
            this.TableWorks.Size = new System.Drawing.Size(555, 383);
            this.TableWorks.TabIndex = 0;
            // 
            // work_id
            // 
            this.work_id.DataPropertyName = "work_id";
            dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.work_id.DefaultCellStyle = dataGridViewCellStyle13;
            this.work_id.HeaderText = "ID Работы";
            this.work_id.Name = "work_id";
            // 
            // code
            // 
            this.code.DataPropertyName = "code";
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.code.DefaultCellStyle = dataGridViewCellStyle14;
            this.code.HeaderText = "Шифр работы";
            this.code.Name = "code";
            // 
            // name
            // 
            this.name.DataPropertyName = "name";
            dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.name.DefaultCellStyle = dataGridViewCellStyle15;
            this.name.HeaderText = "Название";
            this.name.Name = "name";
            // 
            // labor_intensity
            // 
            this.labor_intensity.DataPropertyName = "labor_intensity";
            dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.labor_intensity.DefaultCellStyle = dataGridViewCellStyle16;
            this.labor_intensity.HeaderText = "Трудоёмкость";
            this.labor_intensity.Name = "labor_intensity";
            // 
            // end_date
            // 
            this.end_date.DataPropertyName = "end_date";
            dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.end_date.DefaultCellStyle = dataGridViewCellStyle17;
            this.end_date.HeaderText = "Дата завершения";
            this.end_date.Name = "end_date";
            // 
            // ExitForm
            // 
            this.ExitForm.BackColor = System.Drawing.Color.Transparent;
            this.ExitForm.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.ExitForm.ForeColor = System.Drawing.Color.White;
            this.ExitForm.Location = new System.Drawing.Point(550, 11);
            this.ExitForm.Margin = new System.Windows.Forms.Padding(2);
            this.ExitForm.Name = "ExitForm";
            this.ExitForm.Size = new System.Drawing.Size(30, 29);
            this.ExitForm.TabIndex = 6;
            this.ExitForm.Text = "✕";
            this.ExitForm.UseVisualStyleBackColor = false;
            this.ExitForm.Click += new System.EventHandler(this.ExitForm_Click);
            // 
            // RollUpForm
            // 
            this.RollUpForm.BackColor = System.Drawing.Color.Transparent;
            this.RollUpForm.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.RollUpForm.ForeColor = System.Drawing.Color.DarkGray;
            this.RollUpForm.Location = new System.Drawing.Point(517, 11);
            this.RollUpForm.Margin = new System.Windows.Forms.Padding(2);
            this.RollUpForm.Name = "RollUpForm";
            this.RollUpForm.Size = new System.Drawing.Size(29, 29);
            this.RollUpForm.TabIndex = 7;
            this.RollUpForm.Text = "—";
            this.RollUpForm.UseVisualStyleBackColor = false;
            this.RollUpForm.Click += new System.EventHandler(this.RollUpForm_Click);
            // 
            // panelTables
            // 
            this.panelTables.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.panelTables.Controls.Add(this.AdminFormLable);
            this.panelTables.Controls.Add(this.RollUpForm);
            this.panelTables.Controls.Add(this.ExitForm);
            this.panelTables.Controls.Add(this.TableWorks);
            this.panelTables.Controls.Add(this.TableWorkers);
            this.panelTables.Controls.Add(this.DeleteButton);
            this.panelTables.Controls.Add(this.TableAssignments);
            this.panelTables.Location = new System.Drawing.Point(206, 0);
            this.panelTables.Name = "panelTables";
            this.panelTables.Size = new System.Drawing.Size(600, 450);
            this.panelTables.TabIndex = 1;
            // 
            // AdminFormLable
            // 
            this.AdminFormLable.AutoSize = true;
            this.AdminFormLable.BackColor = System.Drawing.Color.Transparent;
            this.AdminFormLable.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.AdminFormLable.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.AdminFormLable.Location = new System.Drawing.Point(20, 11);
            this.AdminFormLable.Name = "AdminFormLable";
            this.AdminFormLable.Size = new System.Drawing.Size(52, 25);
            this.AdminFormLable.TabIndex = 8;
            this.AdminFormLable.Text = "User";
            // 
            // TableUsersButton
            // 
            this.TableUsersButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.TableUsersButton.FlatAppearance.BorderSize = 0;
            this.TableUsersButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.TableUsersButton.ForeColor = System.Drawing.Color.White;
            this.TableUsersButton.Location = new System.Drawing.Point(24, 214);
            this.TableUsersButton.Name = "TableUsersButton";
            this.TableUsersButton.Size = new System.Drawing.Size(150, 50);
            this.TableUsersButton.TabIndex = 6;
            this.TableUsersButton.Text = "Таблица \"Пользователи\"";
            this.TableUsersButton.UseVisualStyleBackColor = false;
            this.TableUsersButton.Click += new System.EventHandler(this.TableUsersButton_Click);
            // 
            // AdminForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panelButtons);
            this.Controls.Add(this.panelTables);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "AdminForm";
            this.Text = "UserForm";
            this.Load += new System.EventHandler(this.AdminForm_Load);
            this.panelButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.TableAssignments)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TableWorkers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TableWorks)).EndInit();
            this.panelTables.ResumeLayout(false);
            this.panelTables.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button BackButton;
        private System.Windows.Forms.Button TableWorksButton;
        private System.Windows.Forms.Button TableWorkersButton;
        private System.Windows.Forms.Button TableAssignmentsButton;
        private System.Windows.Forms.Panel panelTables;
        private System.Windows.Forms.Label AdminFormLable;
        private System.Windows.Forms.Button RollUpForm;
        private System.Windows.Forms.Button ExitForm;
        private System.Windows.Forms.DataGridView TableWorks;
        private System.Windows.Forms.DataGridView TableWorkers;
        private System.Windows.Forms.DataGridView TableAssignments;
        private System.Windows.Forms.DataGridViewTextBoxColumn work_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn code;
        private System.Windows.Forms.DataGridViewTextBoxColumn name;
        private System.Windows.Forms.DataGridViewTextBoxColumn labor_intensity;
        private System.Windows.Forms.DataGridViewTextBoxColumn end_date;
        private System.Windows.Forms.DataGridViewTextBoxColumn worker_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn full_name;
        private System.Windows.Forms.DataGridViewTextBoxColumn position;
        private System.Windows.Forms.DataGridViewTextBoxColumn personnel_number;
        private System.Windows.Forms.Button SaveChangesButton;
        private System.Windows.Forms.Button DeleteButton;
        private System.Windows.Forms.Button RequestsButton;
        private System.Windows.Forms.Button TableUsersButton;
    }
}