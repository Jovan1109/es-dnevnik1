using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace es_dnevnik_jovan_jovanovic
{
    public partial class Form1 : Form
    {
        int br_red;
        DataTable podaci;
        public Form1()
        {
            InitializeComponent();
            // najvise znakova koliko staje u kolone tabele Osoba
            textBox2.MaxLength = 20; // ime
            textBox3.MaxLength = 30; // prezime
            textBox4.MaxLength = 15; // jmbg
            textBox5.MaxLength = 30; // email
            textBox6.MaxLength = 20; // pass
            textBox7.MaxLength = 30; // adresa
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            podaci = new DataTable();
            br_red = 0;
            try
            {
                ucitaj();
            }
            catch (SqlException greska)
            {
                MessageBox.Show("Greska pri radu sa bazom: " + greska.Message);
            }
            prikaz();
        }

        // pokupi podatke sa servera
        private void ucitaj()
        {
            SqlConnection veza = konekcija.povezi();
            SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM Osoba WHERE uloga = 1 ORDER BY id", veza);
            podaci.Clear();
            adapter.Fill(podaci);
        }

        // izvrsava INSERT, UPDATE ili DELETE, vraca false ako ne uspe
        private bool izvrsi(SqlCommand komanda)
        {
            try
            {
                using (SqlConnection veza = konekcija.povezi())
                {
                    komanda.Connection = veza;
                    veza.Open();
                    komanda.ExecuteNonQuery();
                }
                ucitaj();
                return true;
            }
            catch (SqlException greska)
            {
                MessageBox.Show("Greska pri radu sa bazom: " + greska.Message);
                return false;
            }
        }

        // vrednosti iz polja se salju kao parametri (radi i kada tekst ima apostrof)
        private void dodajParametre(SqlCommand komanda)
        {
            komanda.Parameters.AddWithValue("@ime", textBox2.Text);
            komanda.Parameters.AddWithValue("@prezime", textBox3.Text);
            komanda.Parameters.AddWithValue("@jmbg", textBox4.Text);
            komanda.Parameters.AddWithValue("@email", textBox5.Text);
            komanda.Parameters.AddWithValue("@pass", textBox6.Text);
            komanda.Parameters.AddWithValue("@adresa", textBox7.Text);
            komanda.Parameters.AddWithValue("@uloga", textBox8.Text);
        }

        private bool imaImeIPrezime()
        {
            if (textBox2.Text.Trim() == "" || textBox3.Text.Trim() == "")
            {
                MessageBox.Show("Unesite ime i prezime.");
                return false;
            }
            return true;
        }

        private void prikaz()
        {
            if (podaci.Rows.Count == 0)
            {
                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                textBox4.Text = "";
                textBox5.Text = "";
                textBox6.Text = "";
                textBox7.Text = "";
                textBox8.Text = "";
            }
            else
            {
                textBox1.Text = podaci.Rows[br_red]["id"].ToString();
                textBox2.Text = podaci.Rows[br_red]["ime"].ToString();
                textBox3.Text = podaci.Rows[br_red]["prezime"].ToString();
                textBox4.Text = podaci.Rows[br_red]["jmbg"].ToString();
                textBox5.Text = podaci.Rows[br_red]["email"].ToString();
                textBox6.Text = podaci.Rows[br_red]["pass"].ToString();
                textBox7.Text = podaci.Rows[br_red]["adresa"].ToString();
                textBox8.Text = podaci.Rows[br_red]["uloga"].ToString();
            }
            btnFirst.Enabled = br_red > 0;
            btnPrev.Enabled = br_red > 0;
            btnNext.Enabled = br_red < podaci.Rows.Count - 1;
            btnLast.Enabled = br_red < podaci.Rows.Count - 1;
            btnUpd.Enabled = podaci.Rows.Count > 0;
            btnDel.Enabled = podaci.Rows.Count > 0;
        }
        private void btnNext_Click(object sender, EventArgs e)
        {
            br_red++;
            prikaz();
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            br_red--;
            prikaz();
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            br_red = 0;
            prikaz();
        }

        private void btnLast_Click(object sender, EventArgs e)
        {
            br_red = Math.Max(0, podaci.Rows.Count - 1);
            prikaz();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!imaImeIPrezime())
                return;

            SqlCommand komanda = new SqlCommand(
                "INSERT INTO Osoba (ime, prezime, jmbg, email, pass, adresa, uloga) " +
                "VALUES (@ime, @prezime, @jmbg, @email, @pass, @adresa, @uloga)");
            dodajParametre(komanda);
            komanda.Parameters["@uloga"].Value = 1; // novi je uvek ucenik
            if (izvrsi(komanda))
            {
                // prikazi novog ucenika
                br_red = Math.Max(0, podaci.Rows.Count - 1);
                prikaz();
            }
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            // brise se ucenik koji je ucitan, cak i ako je neko promenio polje ID
            string pitanje = "Obrisati ucenika " + podaci.Rows[br_red]["ime"] + " " + podaci.Rows[br_red]["prezime"] +
                "? Brisu se i njegove ocene i upis u odeljenje.";
            if (MessageBox.Show(pitanje, "Brisanje", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            // prvo se brisu redovi koji pokazuju na ucenika, sve u jednoj transakciji
            SqlCommand komanda = new SqlCommand(
                "SET XACT_ABORT ON; BEGIN TRANSACTION; " +
                "DELETE FROM Ocena WHERE ucenik_id = @id; " +
                "DELETE FROM Upisnica WHERE osoba_id = @id; " +
                "DELETE FROM Osoba WHERE id = @id; " +
                "COMMIT;");
            komanda.Parameters.AddWithValue("@id", podaci.Rows[br_red]["id"]);
            if (izvrsi(komanda))
            {
                if (br_red > podaci.Rows.Count - 1)
                    br_red = Math.Max(0, podaci.Rows.Count - 1);
                prikaz();
            }
        }

        private void btnUpd_Click(object sender, EventArgs e)
        {
            if (!imaImeIPrezime())
                return;

            SqlCommand komanda = new SqlCommand(
                "UPDATE Osoba SET ime = @ime, prezime = @prezime, jmbg = @jmbg, email = @email, " +
                "pass = @pass, adresa = @adresa, uloga = @uloga WHERE id = @id");
            dodajParametre(komanda);
            komanda.Parameters.AddWithValue("@id", podaci.Rows[br_red]["id"]);
            if (izvrsi(komanda))
            {
                // ako je uloga promenjena, osoba vise nije na spisku ucenika
                if (br_red > podaci.Rows.Count - 1)
                    br_red = Math.Max(0, podaci.Rows.Count - 1);
                prikaz();
            }
        }
    }
}
