using System.Text;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using menschKB.Models;
using menschKB.Services;


namespace MenschGUI
{
    public partial class MainWindow : Window
    {
        private List<Person> personen;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            personen = PersonService.GetSamplePersons();
            MessageBox.Show($"Es gibt {personen.Count} Personen in der Liste.");
        }

        private void BtnAnzeigen_Click(object sender, RoutedEventArgs e)
        {
            if (personen == null || personen.Count == 0)
            {
                MessageBox.Show("Bitte zuerst Daten laden!");
                return;
            }

            var anzeigenListe = personen.Select(p =>
            {
                var parts = new List<string>();
                if (chkVorname.IsChecked == true) parts.Add(p.Vorname);
                if (chkNachname.IsChecked == true) parts.Add(p.Nachname);
                if (chkWohnort.IsChecked == true) parts.Add(p.Wohnort);
                if (chkGeburtsort.IsChecked == true) parts.Add(p.Geburtsort);
                if (chkBeruf.IsChecked == true) parts.Add(p.Beruf);

                if (p is Student student)
                {
                    if (chkHochschule.IsChecked == true) parts.Add(student.Hochschule);
                    if (chkStudiengang.IsChecked == true) parts.Add(student.Studiengang);
                }
                if (p is Dozent dozent)
                {
                    if (chkInstitut.IsChecked == true) parts.Add(dozent.Institut);
                    if (chkFachbereich.IsChecked == true) parts.Add(dozent.Fachbereich);
                }
                if (p is Stadtbewohner stadtbewohner)
                {
                    if (chkStadtteil.IsChecked == true) parts.Add(stadtbewohner.Stadtteil);
                    if (chkOeffVerkehr.IsChecked == true) parts.Add(stadtbewohner.BenutztOeffentlicheVerkehrsmittel ? "ÖPNV" : "kein ÖPNV");
                }
                if (p is LaendlicherBewohner laendlicherBewohner)
                {
                    if (chkDorfname.IsChecked == true) parts.Add(laendlicherBewohner.Dorfname);
                    if (chkLandwirtschaft.IsChecked == true) parts.Add(laendlicherBewohner.HatLandwirtschaftlichenBetrieb ? "Landwirt" : "kein Landwirt");
                }

                return string.Join(" | ", parts);
            }).ToList();

            cmbErgebnis.ItemsSource = anzeigenListe;
        }
    

    private void BtnTabelle_Click(object sender, RoutedEventArgs e)
        {
            if (personen == null || personen.Count == 0)
            {
                MessageBox.Show("Bitte zuerst Daten laden!");
                return;
            }
            var tableWindow = new TableWindow(personen);
            tableWindow.Show();
        }
    }
}