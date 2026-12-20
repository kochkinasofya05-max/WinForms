namespace Итоговый_проект_приложение
{
    partial class MainForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.файлToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.выходToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.отчетыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.buttonExportExcel = new System.Windows.Forms.ToolStripMenuItem();
            this.dataGridViewStudents = new System.Windows.Forms.DataGridView();
            this.textBoxLastName = new System.Windows.Forms.TextBox();
            this.textBoxGroup = new System.Windows.Forms.TextBox();
            this.textBoxFirstName = new System.Windows.Forms.TextBox();
            this.buttonAdd = new System.Windows.Forms.Button();
            this.buttonDelete = new System.Windows.Forms.Button();
            this.buttonUpdate = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.textBoxEditId = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.radioById = new System.Windows.Forms.RadioButton();
            this.radioByNumber = new System.Windows.Forms.RadioButton();
            this.buttonCreateDb = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.radioAddAtBeginning = new System.Windows.Forms.RadioButton();
            this.radioAddAtEnd = new System.Windows.Forms.RadioButton();
            this.radioAddAtPosition = new System.Windows.Forms.RadioButton();
            this.radioDeleteByNumber = new System.Windows.Forms.RadioButton();
            this.textBoxAddPosition = new System.Windows.Forms.TextBox();
            this.textBoxDeleteNumber = new System.Windows.Forms.TextBox();
            this.textBoxEditNumber = new System.Windows.Forms.TextBox();
            this.radioDeleteById = new System.Windows.Forms.RadioButton();
            this.textBoxDeleteId = new System.Windows.Forms.TextBox();
            this.comboBoxGroups = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.buttonDeleteGroup = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewStudents)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.Linen;
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.файлToolStripMenuItem,
            this.отчетыToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1167, 33);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // файлToolStripMenuItem
            // 
            this.файлToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.выходToolStripMenuItem});
            this.файлToolStripMenuItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.файлToolStripMenuItem.Name = "файлToolStripMenuItem";
            this.файлToolStripMenuItem.Size = new System.Drawing.Size(80, 29);
            this.файлToolStripMenuItem.Text = "Файл";
            // 
            // выходToolStripMenuItem
            // 
            this.выходToolStripMenuItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.выходToolStripMenuItem.Name = "выходToolStripMenuItem";
            this.выходToolStripMenuItem.Size = new System.Drawing.Size(160, 34);
            this.выходToolStripMenuItem.Text = "Выход";
            this.выходToolStripMenuItem.Click += new System.EventHandler(this.выходToolStripMenuItem_Click);
            // 
            // отчетыToolStripMenuItem
            // 
            this.отчетыToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.buttonExportExcel});
            this.отчетыToolStripMenuItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.отчетыToolStripMenuItem.Name = "отчетыToolStripMenuItem";
            this.отчетыToolStripMenuItem.Size = new System.Drawing.Size(103, 29);
            this.отчетыToolStripMenuItem.Text = "Отчеты";
            // 
            // buttonExportExcel
            // 
            this.buttonExportExcel.BackColor = System.Drawing.SystemColors.HighlightText;
            this.buttonExportExcel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonExportExcel.Name = "buttonExportExcel";
            this.buttonExportExcel.Size = new System.Drawing.Size(236, 34);
            this.buttonExportExcel.Text = "Выгрузка в Excel";
            this.buttonExportExcel.Click += new System.EventHandler(this.buttonExportExcel_Click);
            // 
            // dataGridViewStudents
            // 
            this.dataGridViewStudents.AllowUserToAddRows = false;
            this.dataGridViewStudents.BackgroundColor = System.Drawing.Color.SeaShell;
            this.dataGridViewStudents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewStudents.Location = new System.Drawing.Point(0, 36);
            this.dataGridViewStudents.Name = "dataGridViewStudents";
            this.dataGridViewStudents.ReadOnly = true;
            this.dataGridViewStudents.RowHeadersWidth = 62;
            this.dataGridViewStudents.RowTemplate.Height = 28;
            this.dataGridViewStudents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewStudents.Size = new System.Drawing.Size(656, 629);
            this.dataGridViewStudents.TabIndex = 1;
            // 
            // textBoxLastName
            // 
            this.textBoxLastName.Location = new System.Drawing.Point(796, 544);
            this.textBoxLastName.Name = "textBoxLastName";
            this.textBoxLastName.Size = new System.Drawing.Size(134, 26);
            this.textBoxLastName.TabIndex = 2;
            // 
            // textBoxGroup
            // 
            this.textBoxGroup.Location = new System.Drawing.Point(796, 583);
            this.textBoxGroup.Name = "textBoxGroup";
            this.textBoxGroup.Size = new System.Drawing.Size(76, 26);
            this.textBoxGroup.TabIndex = 3;
            // 
            // textBoxFirstName
            // 
            this.textBoxFirstName.Location = new System.Drawing.Point(1004, 544);
            this.textBoxFirstName.Name = "textBoxFirstName";
            this.textBoxFirstName.Size = new System.Drawing.Size(105, 26);
            this.textBoxFirstName.TabIndex = 4;
            // 
            // buttonAdd
            // 
            this.buttonAdd.BackColor = System.Drawing.Color.GreenYellow;
            this.buttonAdd.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.buttonAdd.FlatAppearance.BorderSize = 0;
            this.buttonAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonAdd.Location = new System.Drawing.Point(790, 260);
            this.buttonAdd.Name = "buttonAdd";
            this.buttonAdd.Size = new System.Drawing.Size(228, 39);
            this.buttonAdd.TabIndex = 5;
            this.buttonAdd.Text = "Добавить студента";
            this.buttonAdd.UseVisualStyleBackColor = false;
            this.buttonAdd.Click += new System.EventHandler(this.buttonAdd_Click);
            // 
            // buttonDelete
            // 
            this.buttonDelete.BackColor = System.Drawing.Color.Coral;
            this.buttonDelete.FlatAppearance.BorderSize = 0;
            this.buttonDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonDelete.Location = new System.Drawing.Point(790, 403);
            this.buttonDelete.Name = "buttonDelete";
            this.buttonDelete.Size = new System.Drawing.Size(228, 39);
            this.buttonDelete.TabIndex = 6;
            this.buttonDelete.Text = "Удалить студента";
            this.buttonDelete.UseVisualStyleBackColor = false;
            this.buttonDelete.Click += new System.EventHandler(this.buttonDelete_Click);
            // 
            // buttonUpdate
            // 
            this.buttonUpdate.BackColor = System.Drawing.Color.SeaShell;
            this.buttonUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.buttonUpdate.Location = new System.Drawing.Point(823, 615);
            this.buttonUpdate.Name = "buttonUpdate";
            this.buttonUpdate.Size = new System.Drawing.Size(165, 39);
            this.buttonUpdate.TabIndex = 7;
            this.buttonUpdate.Text = "Сохранить";
            this.buttonUpdate.UseVisualStyleBackColor = false;
            this.buttonUpdate.Click += new System.EventHandler(this.buttonUpdate_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label4.Location = new System.Drawing.Point(702, 548);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(88, 22);
            this.label4.TabIndex = 11;
            this.label4.Text = "Фамилия";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label5.Location = new System.Drawing.Point(952, 548);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(46, 22);
            this.label5.TabIndex = 12;
            this.label5.Text = "Имя";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label6.Location = new System.Drawing.Point(721, 587);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(69, 22);
            this.label6.TabIndex = 13;
            this.label6.Text = "Группа";
            // 
            // textBoxEditId
            // 
            this.textBoxEditId.Location = new System.Drawing.Point(796, 498);
            this.textBoxEditId.Name = "textBoxEditId";
            this.textBoxEditId.Size = new System.Drawing.Size(76, 26);
            this.textBoxEditId.TabIndex = 14;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(681, 466);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(114, 22);
            this.label1.TabIndex = 15;
            this.label1.Text = "Изменение";
            // 
            // radioById
            // 
            this.radioById.AutoSize = true;
            this.radioById.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.radioById.Location = new System.Drawing.Point(705, 499);
            this.radioById.Name = "radioById";
            this.radioById.Size = new System.Drawing.Size(80, 26);
            this.radioById.TabIndex = 16;
            this.radioById.Text = "По ID";
            this.radioById.UseVisualStyleBackColor = true;
            // 
            // radioByNumber
            // 
            this.radioByNumber.AutoSize = true;
            this.radioByNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.radioByNumber.Location = new System.Drawing.Point(907, 499);
            this.radioByNumber.Name = "radioByNumber";
            this.radioByNumber.Size = new System.Drawing.Size(125, 26);
            this.radioByNumber.TabIndex = 17;
            this.radioByNumber.Text = "По номеру";
            this.radioByNumber.UseVisualStyleBackColor = true;
            // 
            // buttonCreateDb
            // 
            this.buttonCreateDb.BackColor = System.Drawing.Color.SeaShell;
            this.buttonCreateDb.FlatAppearance.BorderSize = 0;
            this.buttonCreateDb.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonCreateDb.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonCreateDb.Location = new System.Drawing.Point(734, 119);
            this.buttonCreateDb.Name = "buttonCreateDb";
            this.buttonCreateDb.Size = new System.Drawing.Size(153, 36);
            this.buttonCreateDb.TabIndex = 22;
            this.buttonCreateDb.Text = "Создать группу";
            this.buttonCreateDb.UseVisualStyleBackColor = false;
            this.buttonCreateDb.Click += new System.EventHandler(this.buttonCreateDb_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(681, 187);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(124, 22);
            this.label2.TabIndex = 23;
            this.label2.Text = "Добавление";
            // 
            // radioAddAtBeginning
            // 
            this.radioAddAtBeginning.AutoSize = true;
            this.radioAddAtBeginning.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.radioAddAtBeginning.Location = new System.Drawing.Point(680, 221);
            this.radioAddAtBeginning.Name = "radioAddAtBeginning";
            this.radioAddAtBeginning.Size = new System.Drawing.Size(112, 26);
            this.radioAddAtBeginning.TabIndex = 24;
            this.radioAddAtBeginning.Text = "В начало";
            this.radioAddAtBeginning.UseVisualStyleBackColor = true;
            // 
            // radioAddAtEnd
            // 
            this.radioAddAtEnd.AutoSize = true;
            this.radioAddAtEnd.Checked = true;
            this.radioAddAtEnd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.radioAddAtEnd.Location = new System.Drawing.Point(796, 221);
            this.radioAddAtEnd.Name = "radioAddAtEnd";
            this.radioAddAtEnd.Size = new System.Drawing.Size(102, 26);
            this.radioAddAtEnd.TabIndex = 25;
            this.radioAddAtEnd.TabStop = true;
            this.radioAddAtEnd.Text = "В конец";
            this.radioAddAtEnd.UseVisualStyleBackColor = true;
            // 
            // radioAddAtPosition
            // 
            this.radioAddAtPosition.AutoSize = true;
            this.radioAddAtPosition.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.radioAddAtPosition.Location = new System.Drawing.Point(907, 221);
            this.radioAddAtPosition.Name = "radioAddAtPosition";
            this.radioAddAtPosition.Size = new System.Drawing.Size(125, 26);
            this.radioAddAtPosition.TabIndex = 26;
            this.radioAddAtPosition.Text = "По номеру";
            this.radioAddAtPosition.UseVisualStyleBackColor = true;
            this.radioAddAtPosition.CheckedChanged += new System.EventHandler(this.radioAddAtPosition_CheckedChanged);
            // 
            // radioDeleteByNumber
            // 
            this.radioDeleteByNumber.AutoSize = true;
            this.radioDeleteByNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.radioDeleteByNumber.Location = new System.Drawing.Point(907, 356);
            this.radioDeleteByNumber.Name = "radioDeleteByNumber";
            this.radioDeleteByNumber.Size = new System.Drawing.Size(125, 26);
            this.radioDeleteByNumber.TabIndex = 30;
            this.radioDeleteByNumber.Text = "По номеру";
            this.radioDeleteByNumber.UseVisualStyleBackColor = true;
            // 
            // textBoxAddPosition
            // 
            this.textBoxAddPosition.Enabled = false;
            this.textBoxAddPosition.Location = new System.Drawing.Point(1033, 220);
            this.textBoxAddPosition.Name = "textBoxAddPosition";
            this.textBoxAddPosition.Size = new System.Drawing.Size(76, 26);
            this.textBoxAddPosition.TabIndex = 33;
            // 
            // textBoxDeleteNumber
            // 
            this.textBoxDeleteNumber.Location = new System.Drawing.Point(1033, 356);
            this.textBoxDeleteNumber.Name = "textBoxDeleteNumber";
            this.textBoxDeleteNumber.Size = new System.Drawing.Size(76, 26);
            this.textBoxDeleteNumber.TabIndex = 34;
            // 
            // textBoxEditNumber
            // 
            this.textBoxEditNumber.Location = new System.Drawing.Point(1033, 498);
            this.textBoxEditNumber.Name = "textBoxEditNumber";
            this.textBoxEditNumber.Size = new System.Drawing.Size(76, 26);
            this.textBoxEditNumber.TabIndex = 35;
            // 
            // radioDeleteById
            // 
            this.radioDeleteById.AutoSize = true;
            this.radioDeleteById.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.radioDeleteById.Location = new System.Drawing.Point(705, 357);
            this.radioDeleteById.Name = "radioDeleteById";
            this.radioDeleteById.Size = new System.Drawing.Size(80, 26);
            this.radioDeleteById.TabIndex = 36;
            this.radioDeleteById.Text = "По ID";
            this.radioDeleteById.UseVisualStyleBackColor = true;
            // 
            // textBoxDeleteId
            // 
            this.textBoxDeleteId.Location = new System.Drawing.Point(796, 357);
            this.textBoxDeleteId.Name = "textBoxDeleteId";
            this.textBoxDeleteId.Size = new System.Drawing.Size(76, 26);
            this.textBoxDeleteId.TabIndex = 37;
            // 
            // comboBoxGroups
            // 
            this.comboBoxGroups.FormattingEnabled = true;
            this.comboBoxGroups.Location = new System.Drawing.Point(833, 75);
            this.comboBoxGroups.Name = "comboBoxGroups";
            this.comboBoxGroups.Size = new System.Drawing.Size(278, 28);
            this.comboBoxGroups.TabIndex = 38;
            this.comboBoxGroups.SelectedIndexChanged += new System.EventHandler(this.comboBoxGroups_SelectedIndexChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label7.Location = new System.Drawing.Point(675, 76);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(147, 22);
            this.label7.TabIndex = 39;
            this.label7.Text = "Выбор группы:";
            // 
            // buttonDeleteGroup
            // 
            this.buttonDeleteGroup.BackColor = System.Drawing.Color.LightSalmon;
            this.buttonDeleteGroup.FlatAppearance.BorderSize = 0;
            this.buttonDeleteGroup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonDeleteGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonDeleteGroup.Location = new System.Drawing.Point(942, 119);
            this.buttonDeleteGroup.Name = "buttonDeleteGroup";
            this.buttonDeleteGroup.Size = new System.Drawing.Size(170, 36);
            this.buttonDeleteGroup.TabIndex = 40;
            this.buttonDeleteGroup.Text = "Удалить группу";
            this.buttonDeleteGroup.UseVisualStyleBackColor = false;
            this.buttonDeleteGroup.Click += new System.EventHandler(this.button1_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Sienna;
            this.panel1.Location = new System.Drawing.Point(680, 169);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(433, 1);
            this.panel1.TabIndex = 41;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(681, 325);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(101, 22);
            this.label3.TabIndex = 42;
            this.label3.Text = "Удаление";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Sienna;
            this.panel2.Location = new System.Drawing.Point(685, 315);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(434, 1);
            this.panel2.TabIndex = 43;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Sienna;
            this.panel3.Location = new System.Drawing.Point(685, 457);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(434, 1);
            this.panel3.TabIndex = 44;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AntiqueWhite;
            this.ClientSize = new System.Drawing.Size(1167, 666);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.buttonDeleteGroup);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.comboBoxGroups);
            this.Controls.Add(this.textBoxDeleteId);
            this.Controls.Add(this.radioDeleteById);
            this.Controls.Add(this.textBoxEditNumber);
            this.Controls.Add(this.textBoxDeleteNumber);
            this.Controls.Add(this.textBoxAddPosition);
            this.Controls.Add(this.radioDeleteByNumber);
            this.Controls.Add(this.radioAddAtPosition);
            this.Controls.Add(this.radioAddAtEnd);
            this.Controls.Add(this.radioAddAtBeginning);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.buttonCreateDb);
            this.Controls.Add(this.radioByNumber);
            this.Controls.Add(this.radioById);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBoxEditId);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.buttonUpdate);
            this.Controls.Add(this.buttonDelete);
            this.Controls.Add(this.buttonAdd);
            this.Controls.Add(this.textBoxFirstName);
            this.Controls.Add(this.textBoxGroup);
            this.Controls.Add(this.textBoxLastName);
            this.Controls.Add(this.dataGridViewStudents);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainForm";
            this.Text = "Списки студентов";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewStudents)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem файлToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem отчетыToolStripMenuItem;
        private System.Windows.Forms.DataGridView dataGridViewStudents;
        private System.Windows.Forms.TextBox textBoxLastName;
        private System.Windows.Forms.TextBox textBoxGroup;
        private System.Windows.Forms.TextBox textBoxFirstName;
        private System.Windows.Forms.Button buttonAdd;
        private System.Windows.Forms.Button buttonDelete;
        private System.Windows.Forms.Button buttonUpdate;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ToolStripMenuItem buttonExportExcel;
        private System.Windows.Forms.ToolStripMenuItem выходToolStripMenuItem;
        private System.Windows.Forms.TextBox textBoxEditId;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton radioById;
        private System.Windows.Forms.RadioButton radioByNumber;
        private System.Windows.Forms.Button buttonCreateDb;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RadioButton radioAddAtBeginning;
        private System.Windows.Forms.RadioButton radioAddAtEnd;
        private System.Windows.Forms.RadioButton radioAddAtPosition;
     
        private System.Windows.Forms.RadioButton radioDeleteByNumber;
        private System.Windows.Forms.TextBox textBoxAddPosition;
        private System.Windows.Forms.TextBox textBoxDeleteNumber;
        private System.Windows.Forms.TextBox textBoxEditNumber;
        private System.Windows.Forms.RadioButton radioDeleteById;
        private System.Windows.Forms.TextBox textBoxDeleteId;
        private System.Windows.Forms.ComboBox comboBoxGroups;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button buttonDeleteGroup;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
    }
}

