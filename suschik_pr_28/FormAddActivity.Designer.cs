namespace suschik_pr_28
{
    partial class FormAddActivity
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
            this.components = new System.ComponentModel.Container();
            this.buttonLeave = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.labelName = new System.Windows.Forms.Label();
            this.label = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.Titletb = new System.Windows.Forms.TextBox();
            this.TimeDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.Daytb = new System.Windows.Forms.TextBox();
            this.PlanComboBox = new System.Windows.Forms.ComboBox();
            this.ModeratorComboBox = new System.Windows.Forms.ComboBox();
            this.JuriComboBox = new System.Windows.Forms.ComboBox();
            this.buttonAddJuri = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.eventBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.userBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.userBindingSource2 = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.eventBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.userBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.userBindingSource2)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonLeave
            // 
            this.buttonLeave.Location = new System.Drawing.Point(12, 12);
            this.buttonLeave.Name = "buttonLeave";
            this.buttonLeave.Size = new System.Drawing.Size(75, 23);
            this.buttonLeave.TabIndex = 0;
            this.buttonLeave.Text = "Назад";
            this.buttonLeave.UseVisualStyleBackColor = true;
            this.buttonLeave.Click += new System.EventHandler(this.buttonLeave_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(129, 48);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(164, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Добавление новой активности";
            // 
            // labelName
            // 
            this.labelName.AutoSize = true;
            this.labelName.Location = new System.Drawing.Point(32, 98);
            this.labelName.Name = "labelName";
            this.labelName.Size = new System.Drawing.Size(57, 13);
            this.labelName.TabIndex = 2;
            this.labelName.Text = "Название";
            // 
            // label
            // 
            this.label.AutoSize = true;
            this.label.Location = new System.Drawing.Point(32, 127);
            this.label.Name = "label";
            this.label.Size = new System.Drawing.Size(79, 13);
            this.label.TabIndex = 3;
            this.label.Text = "План события";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(32, 160);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(34, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "День";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(32, 191);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(70, 13);
            this.label4.TabIndex = 5;
            this.label4.Text = "Начало мер.";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(32, 222);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(63, 13);
            this.label5.TabIndex = 6;
            this.label5.Text = "Модератор";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(32, 251);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(38, 13);
            this.label6.TabIndex = 7;
            this.label6.Text = "Жюри";
            // 
            // Titletb
            // 
            this.Titletb.Location = new System.Drawing.Point(132, 95);
            this.Titletb.Name = "Titletb";
            this.Titletb.Size = new System.Drawing.Size(161, 20);
            this.Titletb.TabIndex = 8;
            // 
            // TimeDateTimePicker
            // 
            this.TimeDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.TimeDateTimePicker.Location = new System.Drawing.Point(132, 191);
            this.TimeDateTimePicker.Name = "TimeDateTimePicker";
            this.TimeDateTimePicker.Size = new System.Drawing.Size(161, 20);
            this.TimeDateTimePicker.TabIndex = 10;
            // 
            // Daytb
            // 
            this.Daytb.Location = new System.Drawing.Point(132, 160);
            this.Daytb.Name = "Daytb";
            this.Daytb.Size = new System.Drawing.Size(161, 20);
            this.Daytb.TabIndex = 11;
            // 
            // PlanComboBox
            // 
            this.PlanComboBox.DataSource = this.eventBindingSource;
            this.PlanComboBox.DisplayMember = "Title";
            this.PlanComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.PlanComboBox.FormattingEnabled = true;
            this.PlanComboBox.Location = new System.Drawing.Point(132, 124);
            this.PlanComboBox.Name = "PlanComboBox";
            this.PlanComboBox.Size = new System.Drawing.Size(161, 21);
            this.PlanComboBox.TabIndex = 12;
            this.PlanComboBox.ValueMember = "ID";
            // 
            // ModeratorComboBox
            // 
            this.ModeratorComboBox.DataSource = this.userBindingSource;
            this.ModeratorComboBox.DisplayMember = "Surname";
            this.ModeratorComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ModeratorComboBox.FormattingEnabled = true;
            this.ModeratorComboBox.Location = new System.Drawing.Point(132, 219);
            this.ModeratorComboBox.Name = "ModeratorComboBox";
            this.ModeratorComboBox.Size = new System.Drawing.Size(161, 21);
            this.ModeratorComboBox.TabIndex = 13;
            this.ModeratorComboBox.ValueMember = "ID";
            // 
            // JuriComboBox
            // 
            this.JuriComboBox.DataSource = this.userBindingSource2;
            this.JuriComboBox.DisplayMember = "Surname";
            this.JuriComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.JuriComboBox.FormattingEnabled = true;
            this.JuriComboBox.Location = new System.Drawing.Point(132, 248);
            this.JuriComboBox.Name = "JuriComboBox";
            this.JuriComboBox.Size = new System.Drawing.Size(161, 21);
            this.JuriComboBox.TabIndex = 14;
            this.JuriComboBox.ValueMember = "ID";
            // 
            // buttonAddJuri
            // 
            this.buttonAddJuri.Location = new System.Drawing.Point(309, 248);
            this.buttonAddJuri.Name = "buttonAddJuri";
            this.buttonAddJuri.Size = new System.Drawing.Size(70, 21);
            this.buttonAddJuri.TabIndex = 15;
            this.buttonAddJuri.Text = "Добавить";
            this.buttonAddJuri.UseVisualStyleBackColor = true;
            this.buttonAddJuri.Click += new System.EventHandler(this.buttonAddJuri_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(132, 275);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(161, 34);
            this.button1.TabIndex = 16;
            this.button1.Text = "Добавить активность";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // eventBindingSource
            // 
            this.eventBindingSource.DataSource = typeof(suschik_pr_28.Event);
            // 
            // userBindingSource
            // 
            this.userBindingSource.DataSource = typeof(suschik_pr_28.User);
            // 
            // userBindingSource2
            // 
            this.userBindingSource2.DataSource = typeof(suschik_pr_28.User);
            // 
            // FormAddActivity
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(402, 325);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.buttonAddJuri);
            this.Controls.Add(this.JuriComboBox);
            this.Controls.Add(this.ModeratorComboBox);
            this.Controls.Add(this.PlanComboBox);
            this.Controls.Add(this.Daytb);
            this.Controls.Add(this.TimeDateTimePicker);
            this.Controls.Add(this.Titletb);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label);
            this.Controls.Add(this.labelName);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonLeave);
            this.Name = "FormAddActivity";
            this.Text = "FormAddActivity";
            this.Load += new System.EventHandler(this.FormAddActivity_Load);
            ((System.ComponentModel.ISupportInitialize)(this.eventBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.userBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.userBindingSource2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonLeave;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.Label label;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox Titletb;
        private System.Windows.Forms.DateTimePicker TimeDateTimePicker;
        private System.Windows.Forms.TextBox Daytb;
        private System.Windows.Forms.ComboBox PlanComboBox;
        private System.Windows.Forms.ComboBox ModeratorComboBox;
        private System.Windows.Forms.ComboBox JuriComboBox;
        private System.Windows.Forms.Button buttonAddJuri;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.BindingSource eventBindingSource;
        private System.Windows.Forms.BindingSource userBindingSource;
        private System.Windows.Forms.BindingSource userBindingSource2;
    }
}