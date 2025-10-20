namespace UPPM06
{
    partial class RequestsForm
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
            this.panelButtons = new System.Windows.Forms.Panel();
            this.BackButton = new System.Windows.Forms.Button();
            this.RequestsButton1 = new System.Windows.Forms.Button();
            this.TableRequests = new System.Windows.Forms.DataGridView();
            this.ExitForm = new System.Windows.Forms.Button();
            this.RollUpForm = new System.Windows.Forms.Button();
            this.panelTables = new System.Windows.Forms.Panel();
            this.RequestsFormLabel = new System.Windows.Forms.Label();
            this.RequestsButton2 = new System.Windows.Forms.Button();
            this.panelButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TableRequests)).BeginInit();
            this.panelTables.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelButtons
            // 
            this.panelButtons.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.panelButtons.Controls.Add(this.RequestsButton2);
            this.panelButtons.Controls.Add(this.BackButton);
            this.panelButtons.Controls.Add(this.RequestsButton1);
            this.panelButtons.Location = new System.Drawing.Point(0, 0);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(200, 450);
            this.panelButtons.TabIndex = 0;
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
            this.BackButton.Text = "←-------------";
            this.BackButton.UseVisualStyleBackColor = false;
            this.BackButton.Click += new System.EventHandler(this.BackButton_Click);
            // 
            // RequestsButton1
            // 
            this.RequestsButton1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.RequestsButton1.FlatAppearance.BorderSize = 0;
            this.RequestsButton1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.RequestsButton1.ForeColor = System.Drawing.Color.White;
            this.RequestsButton1.Location = new System.Drawing.Point(24, 55);
            this.RequestsButton1.Name = "RequestsButton1";
            this.RequestsButton1.Size = new System.Drawing.Size(150, 50);
            this.RequestsButton1.TabIndex = 0;
            this.RequestsButton1.Text = "Все поручения которые выполнены в срок";
            this.RequestsButton1.UseVisualStyleBackColor = false;
            this.RequestsButton1.Click += new System.EventHandler(this.RequestsButton1_Click);
            // 
            // TableRequests
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.TableRequests.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.TableRequests.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.TableRequests.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.TableRequests.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(120)))), ((int)(((byte)(200)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.TableRequests.DefaultCellStyle = dataGridViewCellStyle3;
            this.TableRequests.EnableHeadersVisualStyles = false;
            this.TableRequests.GridColor = System.Drawing.Color.Gray;
            this.TableRequests.Location = new System.Drawing.Point(27, 55);
            this.TableRequests.Name = "TableRequests";
            this.TableRequests.RowHeadersVisible = false;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.TableRequests.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.TableRequests.Size = new System.Drawing.Size(555, 383);
            this.TableRequests.TabIndex = 0;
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
            this.panelTables.Controls.Add(this.RequestsFormLabel);
            this.panelTables.Controls.Add(this.RollUpForm);
            this.panelTables.Controls.Add(this.ExitForm);
            this.panelTables.Controls.Add(this.TableRequests);
            this.panelTables.Location = new System.Drawing.Point(206, 0);
            this.panelTables.Name = "panelTables";
            this.panelTables.Size = new System.Drawing.Size(600, 450);
            this.panelTables.TabIndex = 1;
            // 
            // RequestsFormLabel
            // 
            this.RequestsFormLabel.AutoSize = true;
            this.RequestsFormLabel.BackColor = System.Drawing.Color.Transparent;
            this.RequestsFormLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.RequestsFormLabel.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.RequestsFormLabel.Location = new System.Drawing.Point(20, 11);
            this.RequestsFormLabel.Name = "RequestsFormLabel";
            this.RequestsFormLabel.Size = new System.Drawing.Size(52, 25);
            this.RequestsFormLabel.TabIndex = 8;
            this.RequestsFormLabel.Text = "User";
            // 
            // RequestsButton2
            // 
            this.RequestsButton2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.RequestsButton2.FlatAppearance.BorderSize = 0;
            this.RequestsButton2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.RequestsButton2.ForeColor = System.Drawing.Color.White;
            this.RequestsButton2.Location = new System.Drawing.Point(24, 125);
            this.RequestsButton2.Name = "RequestsButton2";
            this.RequestsButton2.Size = new System.Drawing.Size(150, 50);
            this.RequestsButton2.TabIndex = 4;
            this.RequestsButton2.Text = "Сброс автоинкримента в таблицах";
            this.RequestsButton2.UseVisualStyleBackColor = false;
            this.RequestsButton2.Click += new System.EventHandler(this.RequestsButton2_Click);
            // 
            // RequestsForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panelButtons);
            this.Controls.Add(this.panelTables);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "RequestsForm";
            this.Text = "User";
            this.Load += new System.EventHandler(this.RequestsForm_Load);
            this.panelButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.TableRequests)).EndInit();
            this.panelTables.ResumeLayout(false);
            this.panelTables.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button RequestsButton1;
        private System.Windows.Forms.Button BackButton;
        private System.Windows.Forms.Panel panelTables;
        private System.Windows.Forms.Button RollUpForm;
        private System.Windows.Forms.Button ExitForm;
        private System.Windows.Forms.DataGridView TableRequests;
        private System.Windows.Forms.Label RequestsFormLabel;
        private System.Windows.Forms.Button RequestsButton2;
    }
}