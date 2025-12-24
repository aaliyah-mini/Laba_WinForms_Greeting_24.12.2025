namespace WinForms_laba_241225
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txt_FirstName = new TextBox();
            lbl_FirstName = new Label();
            lbl_LastName = new Label();
            txt_LastName = new TextBox();
            lbl_Patronimyc = new Label();
            txt_Patronimyc = new TextBox();
            pictureBox1 = new PictureBox();
            btn_greeting = new Button();
            lbl_PersonalGreeting = new Label();
            comboBox1 = new ComboBox();
            lbl_Gender = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // txt_FirstName
            // 
            txt_FirstName.BackColor = Color.LightGray;
            txt_FirstName.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txt_FirstName.Location = new Point(359, 35);
            txt_FirstName.Name = "txt_FirstName";
            txt_FirstName.Size = new Size(327, 35);
            txt_FirstName.TabIndex = 0;
            // 
            // lbl_FirstName
            // 
            lbl_FirstName.AutoSize = true;
            lbl_FirstName.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lbl_FirstName.Location = new Point(35, 35);
            lbl_FirstName.Name = "lbl_FirstName";
            lbl_FirstName.Size = new Size(210, 26);
            lbl_FirstName.TabIndex = 1;
            lbl_FirstName.Text = "Имя пользователя";
            // 
            // lbl_LastName
            // 
            lbl_LastName.AutoSize = true;
            lbl_LastName.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lbl_LastName.Location = new Point(35, 99);
            lbl_LastName.Name = "lbl_LastName";
            lbl_LastName.Size = new Size(265, 26);
            lbl_LastName.TabIndex = 2;
            lbl_LastName.Text = "Фамилия пользователя";
            // 
            // txt_LastName
            // 
            txt_LastName.BackColor = Color.LightGray;
            txt_LastName.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txt_LastName.Location = new Point(359, 99);
            txt_LastName.Name = "txt_LastName";
            txt_LastName.Size = new Size(327, 35);
            txt_LastName.TabIndex = 3;
            // 
            // lbl_Patronimyc
            // 
            lbl_Patronimyc.AutoSize = true;
            lbl_Patronimyc.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lbl_Patronimyc.Location = new Point(35, 164);
            lbl_Patronimyc.Name = "lbl_Patronimyc";
            lbl_Patronimyc.Size = new Size(264, 26);
            lbl_Patronimyc.TabIndex = 4;
            lbl_Patronimyc.Text = "Отчество пользователя";
            // 
            // txt_Patronimyc
            // 
            txt_Patronimyc.BackColor = Color.LightGray;
            txt_Patronimyc.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txt_Patronimyc.Location = new Point(359, 164);
            txt_Patronimyc.Name = "txt_Patronimyc";
            txt_Patronimyc.Size = new Size(327, 35);
            txt_Patronimyc.TabIndex = 5;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.NewYearAliya2026_2;
            pictureBox1.Location = new Point(186, 527);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(853, 561);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            pictureBox1.Visible = false;
            // 
            // btn_greeting
            // 
            btn_greeting.BackColor = Color.Brown;
            btn_greeting.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btn_greeting.ForeColor = SystemColors.Window;
            btn_greeting.Location = new Point(870, 77);
            btn_greeting.Name = "btn_greeting";
            btn_greeting.Size = new Size(267, 133);
            btn_greeting.TabIndex = 7;
            btn_greeting.Text = "Получи Персональное поздравление!";
            btn_greeting.UseVisualStyleBackColor = false;
            btn_greeting.Click += btn_greeting_Click;
            // 
            // lbl_PersonalGreeting
            // 
            lbl_PersonalGreeting.AutoSize = true;
            lbl_PersonalGreeting.BorderStyle = BorderStyle.FixedSingle;
            lbl_PersonalGreeting.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lbl_PersonalGreeting.Location = new Point(219, 353);
            lbl_PersonalGreeting.Name = "lbl_PersonalGreeting";
            lbl_PersonalGreeting.Size = new Size(524, 29);
            lbl_PersonalGreeting.TabIndex = 8;
            lbl_PersonalGreeting.Text = "Строки для вашего Персонального поздравления!";
            lbl_PersonalGreeting.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(360, 232);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(182, 33);
            comboBox1.TabIndex = 9;
            // 
            // lbl_Gender
            // 
            lbl_Gender.AutoSize = true;
            lbl_Gender.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lbl_Gender.Location = new Point(36, 239);
            lbl_Gender.Name = "lbl_Gender";
            lbl_Gender.Size = new Size(206, 26);
            lbl_Gender.TabIndex = 11;
            lbl_Gender.Text = "Пол пользователя";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.YellowGreen;
            ClientSize = new Size(1230, 1140);
            Controls.Add(lbl_Gender);
            Controls.Add(comboBox1);
            Controls.Add(lbl_PersonalGreeting);
            Controls.Add(btn_greeting);
            Controls.Add(pictureBox1);
            Controls.Add(txt_Patronimyc);
            Controls.Add(lbl_Patronimyc);
            Controls.Add(txt_LastName);
            Controls.Add(lbl_LastName);
            Controls.Add(lbl_FirstName);
            Controls.Add(txt_FirstName);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txt_FirstName;
        private Label lbl_FirstName;
        private Label lbl_LastName;
        private TextBox txt_LastName;
        private Label lbl_Patronimyc;
        private TextBox txt_Patronimyc;
        private PictureBox pictureBox1;
        private Button btn_greeting;
        private Label lbl_PersonalGreeting;
        private ComboBox comboBox1;
        private Label lbl_Gender;
    }
}
