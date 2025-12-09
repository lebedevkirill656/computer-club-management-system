using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 form = new Form1();
            form.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            String fio = textBox1.Text;
            String pochta = textBox2.Text;
            String login = textBox3.Text;
            String pass = textBox4.Text;

            Авторизация db = new Авторизация();
            MySqlCommand command = new MySqlCommand("INSERT INTO `avtorizaciya` (`fio`, `pochta`,`login`, `pass`) VALUES(@fio, @pochta, @log, @pas)", db.GetConnection());

            command.Parameters.Add("@fio", MySqlDbType.VarChar).Value = fio;
            command.Parameters.Add("@pochta", MySqlDbType.VarChar).Value = pochta;
            command.Parameters.Add("@log", MySqlDbType.VarChar).Value = login;
            command.Parameters.Add("@pas", MySqlDbType.VarChar).Value = pass;


            db.openConnection();

            if (command.ExecuteNonQuery() == 1)
            {
                MessageBox.Show("Вы успешно зарегистрировались!");
                this.Hide();
                Form1 forms = new Form1();
                forms.Show();
            }
            else
                MessageBox.Show("Регистрация не прошла, проверьте данные!");

            db.closeConnection();
        }
    }
}
