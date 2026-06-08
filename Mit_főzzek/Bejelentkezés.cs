using Mit_fozzek;
using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mit_főzzek
{
    public partial class Bejelentkezés : Form
    {
        public Bejelentkezés()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
           
            string felhasznalonev = textBox1.Text;
            string jelszo = textBox2.Text;

            using (NpgsqlConnection conn = new NpgsqlConnection(Database.ConnectionString))
            {
                conn.Open();

                string sql = @"SELECT COUNT(*) 
                       FROM felhasznalok
                       WHERE felhasznalonev = @felhasznalonev
                       AND jelszo = @jelszo";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@felhasznalonev", felhasznalonev);
                    cmd.Parameters.AddWithValue("@jelszo", jelszo);

                    int db = Convert.ToInt32(cmd.ExecuteScalar());

                    if (db > 0)
                    {
                        MessageBox.Show("Sikeres bejelentkezés!");
                        Főmenü menu = new Főmenü();
                        menu.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Hibás felhasználónév vagy jelszó!");
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
    }

