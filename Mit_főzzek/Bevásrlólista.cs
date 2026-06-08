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
    public partial class Bevásrlólista : Form
    {
        public Bevásrlólista()
        {
            InitializeComponent();
        }

        private void Bevásrlólista_Load(object sender, EventArgs e)
        {
           
            NpgsqlConnection kapcsolat = new NpgsqlConnection(Database.ConnectionString);
            kapcsolat.Open();

            string sql = @"
                        SELECT
                                alapanyagok.nev AS alapanyag,
                                SUM(bevasarlolista.hianyzo_mennyiseg) AS hianyzo_mennyiseg,
                                bevasarlolista.mertekegyseg
                        FROM bevasarlolista
                        JOIN alapanyagok
                        ON bevasarlolista.alapanyag_id = alapanyagok.id
                        GROUP BY
                                alapanyagok.nev,
                                bevasarlolista.mertekegyseg
                        ORDER BY alapanyagok.nev";

            NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(sql, kapcsolat);

            DataTable tabla = new DataTable();
            adapter.Fill(tabla);

            dataGridView1.DataSource = tabla;

            kapcsolat.Close();
        }
        

        private void button1_Click(object sender, EventArgs e)
        {
            Főmenü form = new Főmenü();
            form.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            NpgsqlConnection kapcsolat = new NpgsqlConnection(Database.ConnectionString);
            kapcsolat.Open();

            NpgsqlCommand parancs =
                new NpgsqlCommand("DELETE FROM bevasarlolista", kapcsolat);

            parancs.ExecuteNonQuery();

            kapcsolat.Close();

            dataGridView1.DataSource = null;

            MessageBox.Show("Törölve");
        }
    }
}
    

