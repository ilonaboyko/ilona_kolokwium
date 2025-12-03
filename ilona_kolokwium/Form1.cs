using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace Ilona_kolokwium
{
    public partial class Form1 : Form
    {
        private List<Prezent> prezenty = new List<Prezent>();
        private string plik = "prezenty.json";

        public Form1()
        {
            InitializeComponent();
            WczytajDane();
            OdswiezListe();
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtImie.Text) ||
                string.IsNullOrWhiteSpace(txtNazwa.Text) ||
                string.IsNullOrWhiteSpace(txtCena.Text))
            {
                MessageBox.Show("Wypełnij wszystkie pola!");
                return;
            }

            if (!decimal.TryParse(txtCena.Text, out decimal cena))
            {
                MessageBox.Show("Cena musi być liczbą!");
                return;
            }

            prezenty.Add(new Prezent(txtImie.Text, txtNazwa.Text, cena));
            ZapiszDane();
            OdswiezListe();

            txtImie.Clear();
            txtNazwa.Clear();
            txtCena.Clear();
        }

        private void OdswiezListe()
        {
            listBoxPrezenty.Items.Clear();

            foreach (var p in prezenty)
            {
                listBoxPrezenty.Items.Add($"{p.Imie} - {p.Nazwa} - {p.Cena} zł");
            }

            lblIlosc.Text = $"Ilość prezentów: {prezenty.Count}";
            lblSuma.Text = $"Łączny koszt: {ObliczSume()} zł";
        }

        private decimal ObliczSume()
        {
            decimal suma = 0;
            foreach (var p in prezenty)
                suma += p.Cena;
            return suma;
        }

        private void ZapiszDane()
        {
            File.WriteAllText(plik, JsonSerializer.Serialize(prezenty));
        }

        private void WczytajDane()
        {
            if (File.Exists(plik))
            {
                string json = File.ReadAllText(plik);
                prezenty = JsonSerializer.Deserialize<List<Prezent>>(json);
            }
        }
    }
}
