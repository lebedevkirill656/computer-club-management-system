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
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            String imya = textBox1.Text;
            String nomer = textBox2.Text;
            String data = textBox3.Text;
            String mesto = textBox4.Text;

            Бронирование db = new Бронирование();

            DataTable table = new DataTable();

            MySqlDataAdapter adapter = new MySqlDataAdapter();

            MySqlCommand command = new MySqlCommand("INSERT INTO `bronirovanie` (`imya`, `nomer`,`data`,`mesto`) VALUES(@im, @nom, @data, @mes)", db.GetConnection());
            command.Parameters.Add("@im", MySqlDbType.VarChar).Value = imya;
            command.Parameters.Add("@nom", MySqlDbType.VarChar).Value = nomer;
            command.Parameters.Add("@data", MySqlDbType.VarChar).Value = data;
            command.Parameters.Add("@mes", MySqlDbType.VarChar).Value = mesto;

            db.openConnection();

            if (command.ExecuteNonQuery() == 1)
            {
                MessageBox.Show("Место для игрока забронировано!");
                this.Hide();
                Form3 form = new Form3();
                form.Show();
            }
            else
                MessageBox.Show("Есть ошибка");


            db.closeConnection();
        }
    }
}
