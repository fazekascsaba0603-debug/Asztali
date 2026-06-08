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
    public partial class Regisztráció : Form
    {
        public Regisztráció()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
            string felhasznalonev = textBox1.Text;
            string jelszo = textBox2.Text;

            if (felhasznalonev == "" || jelszo == "")
            {
                MessageBox.Show("Tölts ki minden mezőt!");
                return;
            }

            using (NpgsqlConnection conn = new NpgsqlConnection(Database.ConnectionString))
            {
                conn.Open();

                string ellenorzesSql = "SELECT COUNT(*) FROM felhasznalok WHERE felhasznalonev = @felhasznalonev";

                using (NpgsqlCommand ellenorzesCmd = new NpgsqlCommand(ellenorzesSql, conn))
                {
                    ellenorzesCmd.Parameters.AddWithValue("@felhasznalonev", felhasznalonev);

                    int db = Convert.ToInt32(ellenorzesCmd.ExecuteScalar());

                    if (db > 0)
                    {
                        MessageBox.Show("Ez a felhasználónév már foglalt!");
                        return;
                    }
                }

                string beszurasSql = "INSERT INTO felhasznalok (felhasznalonev, jelszo) VALUES (@felhasznalonev, @jelszo)";

                using (NpgsqlCommand beszurasCmd = new NpgsqlCommand(beszurasSql, conn))
                {
                    beszurasCmd.Parameters.AddWithValue("@felhasznalonev", felhasznalonev);
                    beszurasCmd.Parameters.AddWithValue("@jelszo", jelszo);

                    beszurasCmd.ExecuteNonQuery();
                }

                MessageBox.Show("Sikeres regisztráció!");

                Bejelentkezés bejelentkezes = new Bejelentkezés();
                bejelentkezes.Show();
                this.Hide();
            }
        }
    }
    }

