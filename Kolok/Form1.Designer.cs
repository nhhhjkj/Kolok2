namespace Kolok
{
    partial class Form1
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
            this.lblCarNumber = new System.Windows.Forms.Label();
            this.btnEntry = new System.Windows.Forms.Button();
            this.fileSystemWatcher1 = new System.IO.FileSystemWatcher();
            this.lblEntryTime = new System.Windows.Forms.Label();
            this.textBoxCarNumber = new System.Windows.Forms.TextBox();
            this.textBoxEntryHours = new System.Windows.Forms.TextBox();
            this.lblEntryColor = new System.Windows.Forms.Label();
            this.textBoxEntryMinuts = new System.Windows.Forms.TextBox();
            this.textBoxBackMinuts = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxBackHours = new System.Windows.Forms.TextBox();
            this.lblBackTime = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.listBoxCars = new System.Windows.Forms.ListBox();
            this.lblCars = new System.Windows.Forms.Label();
            this.rbAll = new System.Windows.Forms.RadioButton();
            this.rbParked = new System.Windows.Forms.RadioButton();
            this.rbDeparted = new System.Windows.Forms.RadioButton();
            this.labelCarCount = new System.Windows.Forms.Label();
            this.labelRevenue = new System.Windows.Forms.Label();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            ((System.ComponentModel.ISupportInitialize)(this.fileSystemWatcher1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblCarNumber
            // 
            this.lblCarNumber.AutoSize = true;
            this.lblCarNumber.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCarNumber.Location = new System.Drawing.Point(20, 25);
            this.lblCarNumber.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCarNumber.Name = "lblCarNumber";
            this.lblCarNumber.Size = new System.Drawing.Size(110, 19);
            this.lblCarNumber.TabIndex = 0;
            this.lblCarNumber.Text = "Номер машины";
            // 
            // btnEntry
            // 
            this.btnEntry.BackColor = System.Drawing.Color.White;
            this.btnEntry.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEntry.Location = new System.Drawing.Point(315, 53);
            this.btnEntry.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnEntry.Name = "btnEntry";
            this.btnEntry.Size = new System.Drawing.Size(90, 30);
            this.btnEntry.TabIndex = 1;
            this.btnEntry.Text = "Вьезд";
            this.btnEntry.UseVisualStyleBackColor = false;
            // 
            // fileSystemWatcher1
            // 
            this.fileSystemWatcher1.EnableRaisingEvents = true;
            this.fileSystemWatcher1.SynchronizingObject = this;
            // 
            // lblEntryTime
            // 
            this.lblEntryTime.AutoSize = true;
            this.lblEntryTime.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lblEntryTime.Location = new System.Drawing.Point(195, 25);
            this.lblEntryTime.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEntryTime.Name = "lblEntryTime";
            this.lblEntryTime.Size = new System.Drawing.Size(88, 17);
            this.lblEntryTime.TabIndex = 2;
            this.lblEntryTime.Text = "Вьезд(чч:мм):";
            // 
            // textBoxCarNumber
            // 
            this.textBoxCarNumber.Location = new System.Drawing.Point(20, 55);
            this.textBoxCarNumber.MaxLength = 9;
            this.textBoxCarNumber.Name = "textBoxCarNumber";
            this.textBoxCarNumber.Size = new System.Drawing.Size(150, 25);
            this.textBoxCarNumber.TabIndex = 3;
            // 
            // textBoxEntryHours
            // 
            this.textBoxEntryHours.Location = new System.Drawing.Point(195, 55);
            this.textBoxEntryHours.MaxLength = 2;
            this.textBoxEntryHours.Name = "textBoxEntryHours";
            this.textBoxEntryHours.Size = new System.Drawing.Size(35, 25);
            this.textBoxEntryHours.TabIndex = 4;
            this.textBoxEntryHours.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblEntryColor
            // 
            this.lblEntryColor.AutoSize = true;
            this.lblEntryColor.Location = new System.Drawing.Point(236, 58);
            this.lblEntryColor.Name = "lblEntryColor";
            this.lblEntryColor.Size = new System.Drawing.Size(11, 17);
            this.lblEntryColor.TabIndex = 5;
            this.lblEntryColor.Text = ":";
            this.lblEntryColor.Click += new System.EventHandler(this.lblEntryColor_Click);
            // 
            // textBoxEntryMinuts
            // 
            this.textBoxEntryMinuts.Location = new System.Drawing.Point(253, 55);
            this.textBoxEntryMinuts.MaxLength = 2;
            this.textBoxEntryMinuts.Name = "textBoxEntryMinuts";
            this.textBoxEntryMinuts.Size = new System.Drawing.Size(35, 25);
            this.textBoxEntryMinuts.TabIndex = 6;
            this.textBoxEntryMinuts.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBoxBackMinuts
            // 
            this.textBoxBackMinuts.Location = new System.Drawing.Point(508, 57);
            this.textBoxBackMinuts.MaxLength = 2;
            this.textBoxBackMinuts.Name = "textBoxBackMinuts";
            this.textBoxBackMinuts.Size = new System.Drawing.Size(35, 25);
            this.textBoxBackMinuts.TabIndex = 11;
            this.textBoxBackMinuts.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(491, 60);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(11, 17);
            this.label1.TabIndex = 10;
            this.label1.Text = ":";
            // 
            // textBoxBackHours
            // 
            this.textBoxBackHours.Location = new System.Drawing.Point(450, 57);
            this.textBoxBackHours.MaxLength = 2;
            this.textBoxBackHours.Name = "textBoxBackHours";
            this.textBoxBackHours.Size = new System.Drawing.Size(35, 25);
            this.textBoxBackHours.TabIndex = 9;
            this.textBoxBackHours.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblBackTime
            // 
            this.lblBackTime.AutoSize = true;
            this.lblBackTime.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lblBackTime.Location = new System.Drawing.Point(450, 27);
            this.lblBackTime.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBackTime.Name = "lblBackTime";
            this.lblBackTime.Size = new System.Drawing.Size(90, 17);
            this.lblBackTime.TabIndex = 8;
            this.lblBackTime.Text = "Выезд(чч:мм):";
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.White;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Location = new System.Drawing.Point(570, 55);
            this.btnBack.Margin = new System.Windows.Forms.Padding(4);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(90, 30);
            this.btnBack.TabIndex = 7;
            this.btnBack.Text = "Выезд";
            this.btnBack.UseVisualStyleBackColor = false;
            // 
            // listBoxCars
            // 
            this.listBoxCars.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listBoxCars.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.listBoxCars.FormattingEnabled = true;
            this.listBoxCars.ItemHeight = 17;
            this.listBoxCars.Location = new System.Drawing.Point(20, 155);
            this.listBoxCars.Name = "listBoxCars";
            this.listBoxCars.Size = new System.Drawing.Size(798, 344);
            this.listBoxCars.TabIndex = 12;
            this.listBoxCars.SelectedIndexChanged += new System.EventHandler(this.listBoxCars_SelectedIndexChanged);
            // 
            // lblCars
            // 
            this.lblCars.AutoSize = true;
            this.lblCars.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblCars.Location = new System.Drawing.Point(20, 135);
            this.lblCars.Name = "lblCars";
            this.lblCars.Size = new System.Drawing.Size(142, 17);
            this.lblCars.TabIndex = 13;
            this.lblCars.Text = "Список автомобилей";
            // 
            // rbAll
            // 
            this.rbAll.AutoSize = true;
            this.rbAll.Location = new System.Drawing.Point(20, 105);
            this.rbAll.Name = "rbAll";
            this.rbAll.Size = new System.Drawing.Size(46, 21);
            this.rbAll.TabIndex = 14;
            this.rbAll.TabStop = true;
            this.rbAll.Text = "Все";
            this.rbAll.UseVisualStyleBackColor = true;
            // 
            // rbParked
            // 
            this.rbParked.AutoSize = true;
            this.rbParked.Location = new System.Drawing.Point(110, 105);
            this.rbParked.Name = "rbParked";
            this.rbParked.Size = new System.Drawing.Size(92, 21);
            this.rbParked.TabIndex = 15;
            this.rbParked.TabStop = true;
            this.rbParked.Text = "На стоянке";
            this.rbParked.UseVisualStyleBackColor = true;
            // 
            // rbDeparted
            // 
            this.rbDeparted.AutoSize = true;
            this.rbDeparted.Location = new System.Drawing.Point(250, 105);
            this.rbDeparted.Name = "rbDeparted";
            this.rbDeparted.Size = new System.Drawing.Size(67, 21);
            this.rbDeparted.TabIndex = 16;
            this.rbDeparted.TabStop = true;
            this.rbDeparted.Text = "Уехали";
            this.rbDeparted.UseVisualStyleBackColor = true;
            // 
            // labelCarCount
            // 
            this.labelCarCount.AutoSize = true;
            this.labelCarCount.Location = new System.Drawing.Point(17, 531);
            this.labelCarCount.Name = "labelCarCount";
            this.labelCarCount.Size = new System.Drawing.Size(130, 17);
            this.labelCarCount.TabIndex = 17;
            this.labelCarCount.Text = "Машин на стоянке:0";
            // 
            // labelRevenue
            // 
            this.labelRevenue.AutoSize = true;
            this.labelRevenue.Location = new System.Drawing.Point(187, 531);
            this.labelRevenue.Name = "labelRevenue";
            this.labelRevenue.Size = new System.Drawing.Size(115, 17);
            this.labelRevenue.TabIndex = 18;
            this.labelRevenue.Text = "Общая выручка:0";
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Location = new System.Drawing.Point(369, 105);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(92, 21);
            this.radioButton1.TabIndex = 19;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "По номеру";
            this.radioButton1.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Location = new System.Drawing.Point(494, 105);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(99, 21);
            this.radioButton2.TabIndex = 20;
            this.radioButton2.TabStop = true;
            this.radioButton2.Text = "По времени";
            this.radioButton2.UseVisualStyleBackColor = true;
            // 
            // toolStrip1
            // 
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(874, 25);
            this.toolStrip1.TabIndex = 21;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(874, 573);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.radioButton2);
            this.Controls.Add(this.radioButton1);
            this.Controls.Add(this.labelRevenue);
            this.Controls.Add(this.labelCarCount);
            this.Controls.Add(this.rbDeparted);
            this.Controls.Add(this.rbParked);
            this.Controls.Add(this.rbAll);
            this.Controls.Add(this.lblCars);
            this.Controls.Add(this.listBoxCars);
            this.Controls.Add(this.textBoxBackMinuts);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBoxBackHours);
            this.Controls.Add(this.lblBackTime);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.textBoxEntryMinuts);
            this.Controls.Add(this.lblEntryColor);
            this.Controls.Add(this.textBoxEntryHours);
            this.Controls.Add(this.textBoxCarNumber);
            this.Controls.Add(this.lblEntryTime);
            this.Controls.Add(this.btnEntry);
            this.Controls.Add(this.lblCarNumber);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Form1";
            this.Text = "Автостоянка";
            ((System.ComponentModel.ISupportInitialize)(this.fileSystemWatcher1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCarNumber;
        private System.Windows.Forms.Button btnEntry;
        private System.IO.FileSystemWatcher fileSystemWatcher1;
        private System.Windows.Forms.Label lblEntryTime;
        private System.Windows.Forms.TextBox textBoxCarNumber;
        private System.Windows.Forms.TextBox textBoxEntryHours;
        private System.Windows.Forms.Label lblEntryColor;
        private System.Windows.Forms.TextBox textBoxEntryMinuts;
        private System.Windows.Forms.TextBox textBoxBackMinuts;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxBackHours;
        private System.Windows.Forms.Label lblBackTime;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.RadioButton rbDeparted;
        private System.Windows.Forms.RadioButton rbParked;
        private System.Windows.Forms.RadioButton rbAll;
        private System.Windows.Forms.Label lblCars;
        private System.Windows.Forms.ListBox listBoxCars;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.Label labelRevenue;
        private System.Windows.Forms.Label labelCarCount;
        private System.Windows.Forms.ToolStrip toolStrip1;
    }
}

