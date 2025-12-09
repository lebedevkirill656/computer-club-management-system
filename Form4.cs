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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            String komputer = textBox1.Text;
            String naushniki = textBox2.Text;
            String klaviatura = textBox3.Text;
            String kreslo = textBox4.Text;

            Место db = new Место();

            DataTable table = new DataTable();

            MySqlDataAdapter adapter = new MySqlDataAdapter();

            MySqlCommand command = new MySqlCommand("INSERT INTO `mesto` (`komputer`, `naushniki`,`klaviatura`,`kreslo`) VALUES(@komp, @ush, @klav, @kres)", db.GetConnection());
            command.Parameters.Add("@komp", MySqlDbType.VarChar).Value = komputer;
            command.Parameters.Add("@ush", MySqlDbType.VarChar).Value = naushniki;
            command.Parameters.Add("@klav", MySqlDbType.VarChar).Value = klaviatura;
            command.Parameters.Add("@kres", MySqlDbType.VarChar).Value = kreslo;

            db.openConnection();

            if (command.ExecuteNonQuery() == 1)
            {
                MessageBox.Show("Игровое место добавлено");
                this.Hide();
                Form3 form = new Form3();
                form.Show();
            }
            else
                MessageBox.Show("Есть ошибка");


            db.closeConnection();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form3 forma = new Form3();
            forma.Show();
        }
    }
}
