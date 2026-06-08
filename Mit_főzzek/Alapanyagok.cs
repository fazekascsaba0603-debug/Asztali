using Mit_fozzek;
using Npgsql;
using System;
using System.Data;
using System.Windows.Forms;

namespace Mit_főzzek
{
    public partial class Alapanyagok : Form
    {
        public Alapanyagok()
        {
            InitializeComponent();
        }

        private void Alapanyagok_Load(object sender, EventArgs e)
        {
            AlapanyagokBetoltese();
            MertekegysegekBetoltese();
            KeszletBetoltese();
        }

        private void AlapanyagokBetoltese()
        {
            comboBox2.Items.Clear();

            NpgsqlConnection kapcsolat = new NpgsqlConnection(Database.ConnectionString);
            kapcsolat.Open();

            string sql = "SELECT nev FROM alapanyagok ORDER BY nev";
            NpgsqlCommand parancs = new NpgsqlCommand(sql, kapcsolat);
            NpgsqlDataReader olvaso = parancs.ExecuteReader();

            while (olvaso.Read())
            {
                comboBox2.Items.Add(olvaso["nev"].ToString());
            }

            kapcsolat.Close();
        }

        private void MertekegysegekBetoltese()
        {
            comboBox1.Items.Clear();

            comboBox1.Items.Add("db");
            comboBox1.Items.Add("kg");
            comboBox1.Items.Add("g");
            comboBox1.Items.Add("l");
            comboBox1.Items.Add("ml");
        }

        private void KeszletBetoltese()
        {
            NpgsqlConnection kapcsolat = new NpgsqlConnection(Database.ConnectionString);
            kapcsolat.Open();

            string sql =
                @"
                SELECT
                    alapanyagok.nev 
                    AS 
                    alapanyag,
                    keszlet.mennyiseg,
                    keszlet.mertekegyseg
                FROM keszlet
                JOIN alapanyagok
                ON keszlet.alapanyag_id = alapanyagok.id
                ORDER BY alapanyagok.nev;
                ";

            NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(sql, kapcsolat);
            DataTable tabla = new DataTable();
            adapter.Fill(tabla);

            dataGridView1.DataSource = tabla;

            kapcsolat.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox2.SelectedItem == null || comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Válassz alapanyagot és mértékegységet!");
                return;
            }

            string alapanyagNev = comboBox2.SelectedItem.ToString();
            decimal mennyiseg = numericUpDown1.Value;
            string mertekegyseg = comboBox1.SelectedItem.ToString();

            if (mennyiseg <= 0)
            {
                MessageBox.Show("A mennyiség legyen nagyobb mint 0!");
                return;
            }

            NpgsqlConnection kapcsolat = new NpgsqlConnection(Database.ConnectionString);
            kapcsolat.Open();

            string sql = 
                @"
                INSERT INTO keszlet (alapanyag_id, mennyiseg, mertekegyseg)
                VALUES (
                    (SELECT id FROM alapanyagok WHERE nev = @nev),
                    @mennyiseg,
                    @mertekegyseg
                )
                ON CONFLICT (alapanyag_id)
                DO UPDATE SET mennyiseg = keszlet.mennyiseg + @mennyiseg
                ";

            NpgsqlCommand parancs = new NpgsqlCommand(sql, kapcsolat);
            parancs.Parameters.AddWithValue("nev", alapanyagNev);
            parancs.Parameters.AddWithValue("mennyiseg", mennyiseg);
            parancs.Parameters.AddWithValue("mertekegyseg", mertekegyseg);

            parancs.ExecuteNonQuery();

            kapcsolat.Close();

            KeszletBetoltese();

            MessageBox.Show("Sikeres mentés!");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Főmenü form = new Főmenü();
            form.Show();
            this.Hide();
        }
    }
}