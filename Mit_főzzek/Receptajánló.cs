using Mit_fozzek;
using Npgsql;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Mit_főzzek
{
    public partial class Receptajánló : Form
    {
        int kivalasztottReceptId = 0;

        public Receptajánló()
        {
            InitializeComponent();
        }

        private void Receptajánló_Load(object sender, EventArgs e)
        {
            NpgsqlConnection kapcsolat = new NpgsqlConnection(Database.ConnectionString);
            kapcsolat.Open();

            string sql = @"
                SELECT
                    id,
                    nev
                FROM receptek
                ORDER BY nev";



            NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(sql, kapcsolat);
            DataTable tabla = new DataTable();
            adapter.Fill(tabla);

            dataGridView1.DataSource = tabla;

            dataGridView1.Columns[0].Visible = false;
            dataGridView1.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            
            kapcsolat.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Főmenü form = new Főmenü();
            form.Show();
            this.Hide();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
            if (e.RowIndex < 0)
            {
                return;
            }

            kivalasztottReceptId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["id"].Value);

            NpgsqlConnection kapcsolat = new NpgsqlConnection(Database.ConnectionString);
            kapcsolat.Open();

            string sql = @"
                SELECT
                    leiras,
                    kep_utvonal
                FROM receptek
                WHERE id = @id";

            NpgsqlCommand parancs = new NpgsqlCommand(sql, kapcsolat);
            parancs.Parameters.AddWithValue("id", kivalasztottReceptId);

            NpgsqlDataReader olvaso = parancs.ExecuteReader();

            if (olvaso.Read())
            {
               
                textBox1.Text = olvaso["leiras"].ToString();

                string kepUrl = olvaso["kep_utvonal"].ToString();

                pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                pictureBox1.Load(kepUrl);
                
            }

            olvaso.Close();

            string sql2 = @"
                SELECT COUNT(*)
                FROM recept_alapanyagok
                LEFT JOIN keszlet
                ON recept_alapanyagok.alapanyag_id = keszlet.alapanyag_id
                WHERE recept_alapanyagok.recept_id = @id
                AND (
                    keszlet.mennyiseg IS NULL
                    OR keszlet.mennyiseg < recept_alapanyagok.szukseges_mennyiseg
                )";

            NpgsqlCommand parancs2 = new NpgsqlCommand(sql2, kapcsolat);
            parancs2.Parameters.AddWithValue("id", kivalasztottReceptId);

            int hianyokSzama = Convert.ToInt32(parancs2.ExecuteScalar());

            if (hianyokSzama == 0)
            {
                textBox2.Text = "Elkészíthető";
            }
            else
            {
                textBox2.Text = "Nem elkészíthető";
            }

            kapcsolat.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (kivalasztottReceptId == 0)
            {
                MessageBox.Show("Először válassz ki egy receptet!");
                return;
            }

            NpgsqlConnection kapcsolat = new NpgsqlConnection(Database.ConnectionString);
            kapcsolat.Open();

            string sql = @"
                INSERT INTO bevasarlolista
                (alapanyag_id, hianyzo_mennyiseg, mertekegyseg)
                SELECT
                    recept_alapanyagok.alapanyag_id,
                    recept_alapanyagok.szukseges_mennyiseg - COALESCE(keszlet.mennyiseg, 0),
                    recept_alapanyagok.mertekegyseg
                FROM recept_alapanyagok
                LEFT JOIN keszlet
                ON recept_alapanyagok.alapanyag_id = keszlet.alapanyag_id
                WHERE recept_alapanyagok.recept_id = @id
                AND (
                    keszlet.mennyiseg IS NULL
                OR keszlet.mennyiseg < recept_alapanyagok.szukseges_mennyiseg
                )";

            NpgsqlCommand parancs = new NpgsqlCommand(sql, kapcsolat);
            parancs.Parameters.AddWithValue("id", kivalasztottReceptId);

            parancs.ExecuteNonQuery();

            kapcsolat.Close();

            MessageBox.Show("Hiányzó alapanyagok mentve a bevásárlólistába!");
        }
    }
}