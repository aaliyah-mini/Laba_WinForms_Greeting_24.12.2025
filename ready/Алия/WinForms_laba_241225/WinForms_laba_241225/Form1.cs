using System.Xml.Linq;

using System.Drawing;   // для графики и установки цвета
using System;
using System.Windows.Forms;

namespace WinForms_laba_241225
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            comboBox1.Items.Add("Мужской");
            comboBox1.Items.Add("Женский");
        }

        private void btn_greeting_Click(object sender, EventArgs e)
        {
            string FName = txt_FirstName.Text;
            string LName = txt_LastName.Text;
            string Patron = txt_Patronimyc.Text;

            //if (FName == "" && LName == "" && Patron = "")
            if( string.IsNullOrWhiteSpace(txt_FirstName.Text) || 
                string.IsNullOrWhiteSpace(txt_LastName.Text)  || 
                string.IsNullOrWhiteSpace(txt_Patronimyc.Text) ||
                string.IsNullOrEmpty(comboBox1.Text) ) 
            {
                MessageBox.Show("Введите Имя, Фамилию и Отчество Пользователя!\nНевозможно показать персональное поздравление!");
                return;
            }
            else
            {
                string greeting;

                if (comboBox1.Text == "Мужской")
                {
                    greeting = "Дорогой " + LName + " " + FName + " " + Patron + "!\n" +
                               "С Наступающим Новым 2026 Годом" + "!\n" +
                               "Пусть этот год станет годом твоего роста и прорыва" + "!\n" +
                               "Пусть он будет одним из самых успешных и счастливых в твоей жизни!";
                }
                else if (comboBox1.Text == "Женский")
                {
                    greeting = "Дорогая " + LName + " " + FName + " " + Patron + "!\n" +
                               "Поздравляю с Наступающим Новым 2026 Годом" + "!\n" +
                               "Желаю чтобы в новом году у тебя было больше возможностей и свершений" + "!\n" +
                               "Пусть вополтятся все мечты и станут реальностью все поставленные цели!";
                }
                else
                {
                    greeting = "Пол пользователя не указан!\nНевозможно показать персональное поздравление!";
                }


                lbl_PersonalGreeting.Text = greeting;
                
                Random random = new Random(); // генерации случайных чисел

                // массив цветов для смены фона формы
                Color[] colors1 = {
                    Color.Green,
                    Color.Blue,
                    Color.Red,
                    Color.MediumVioletRed,
                    Color.Purple,
                    Color.Olive,
                    Color.Chocolate                    
                };

                // массив цветов для смены цвета текста в лейбле для поздравления
                Color[] colors2 = {
                    Color.Yellow,
                    Color.Orange,
                    Color.Violet,
                    Color.Gold,
                    Color.DarkCyan,
                    Color.Pink,
                    Color.Lavender
                };

                // массив цветов для смены фона в лейбле для поздравления
                Color[] colors3 = {
                    Color.Brown,
                    Color.Aqua,
                    Color.LightYellow,
                    Color.BlueViolet,
                    Color.PowderBlue,
                    Color.Firebrick,
                    Color.Khaki
                };

                this.BackColor = colors1[random.Next(colors1.Length)]; // случайный цвет для фона формы

                lbl_PersonalGreeting.ForeColor = colors2[random.Next(colors2.Length)]; // случайный цвет для цвета текста лейбла
                lbl_PersonalGreeting.BackColor = colors3[random.Next(colors3.Length)]; // случайный цвет для фона лейбла

                pictureBox1.Visible = true; // делаем видимым pictureBox1 

                MessageBox.Show("Персональное поздравление создано!");

            }

        }


    }
}
