using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Cepima.Controls;
using MySql.Data.MySqlClient;
namespace Cepima.MesUserCases.Comptabilité
{
    public partial class Paiement_Hospitalisation : UserControl
    {
        private Label lbTitreEntete;
        private Label lbDescriptionEntete;

        private Label lbTotalValeur;
        private Label lbPayeValeur;
        private Label lbNonPayeValeur;
        private Label lbTitreListe;
        private Label lbDescriptionListe;
        public Paiement_Hospitalisation()
        {
            InitializeComponent();
            ConstruireEntete();
            ConstruireListeFactures();
            ChargerFacturesHospitalisation();
        }
        private void ConstruireEntete()
        {
            // Configuration générale de l'en-tête
            panEntete.BackColor = Color.White;
            panEntete.Padding = new Padding(12);

            // Titre principal
            lbTitreEntete = new Label();
            lbTitreEntete.Text = "Paiements hospitalisation";
            lbTitreEntete.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lbTitreEntete.ForeColor = Color.FromArgb(35, 45, 60);
            lbTitreEntete.AutoSize = true;
            lbTitreEntete.BackColor = Color.Transparent;

            panEntete.Controls.Add(lbTitreEntete);
            //panEntete.Controls.Add(lbDescriptionEntete);

            // Configuration des trois cartes
            ConfigurerCarteStatistique(
                panTotal,
                "TOTAL DES FACTURES",
                out lbTotalValeur
            );

            ConfigurerCarteStatistique(
                panPaye,
                "FACTURES PAYÉES",
                out lbPayeValeur
            );

            ConfigurerCarteStatistique(
                panNonPaye,
                "FACTURES NON PAYÉES",
                out lbNonPayeValeur
            );

            // Valeurs initiales
            ActualiserStatistiques(0, 0, 0);

            // Positionnement automatique
            OrganiserEntete();

            panEntete.Resize += (s, e) => OrganiserEntete();
        }

        private void ConfigurerCarteStatistique(Panel panel,string titre,out Label valeur)
        {
            panel.Controls.Clear();

            panel.BackColor = Color.FromArgb(255, 255, 255);

            Label lbTitre = new Label();
            lbTitre.Text = titre;
            lbTitre.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lbTitre.ForeColor = Color.FromArgb(110, 120, 135);
            lbTitre.AutoSize = false;
            lbTitre.TextAlign = ContentAlignment.MiddleLeft;
            lbTitre.BackColor = Color.Transparent;

            // Création d'une variable locale
            Label lbValeur = new Label();

            lbValeur.Text = "0";
            lbValeur.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            lbValeur.ForeColor = Color.FromArgb(35, 45, 60);
            lbValeur.AutoSize = false;
            lbValeur.TextAlign = ContentAlignment.MiddleLeft;
            lbValeur.BackColor = Color.Transparent;

            // Affectation du paramètre out
            valeur = lbValeur;

            panel.Controls.Add(lbTitre);
            panel.Controls.Add(lbValeur);

            // Positionnement automatique
            panel.Resize += (s, e) =>
            {
                lbTitre.Location = new Point(15, 13);
                lbTitre.Size = new Size(panel.Width - 30, 25);

                lbValeur.Location = new Point(15, 40);
                lbValeur.Size = new Size(panel.Width - 30, 45);
            };
        }

        private void ActualiserStatistiques(int total,int paye,int nonPaye)
        {
            lbTotalValeur.Text = total.ToString("N0");
            lbPayeValeur.Text = paye.ToString("N0");
            lbNonPayeValeur.Text = nonPaye.ToString("N0");

            lbTotalValeur.ForeColor =
                Color.FromArgb(45, 105, 190);

            lbPayeValeur.ForeColor =
                Color.FromArgb(35, 155, 100);

            lbNonPayeValeur.ForeColor =
                Color.FromArgb(220, 145, 45);
        }
        private void OrganiserEntete()
        {
            if (panEntete.Width <= 0)
                return;

            int marge = 15;
            int espace = 10;

            int largeurDisponible = panEntete.ClientSize.Width;

            int largeurCarte = Math.Min(
                190,
                Math.Max(140, (largeurDisponible - 440) / 3)
            );

            int hauteurCarte = 95;

            // Positionnement des cartes
            int x = largeurDisponible - marge - largeurCarte;

            panNonPaye.SetBounds(
                x,
                15,
                largeurCarte,
                hauteurCarte
            );

            x -= largeurCarte + espace;

            panPaye.SetBounds(
                x,
                15,
                largeurCarte,
                hauteurCarte
            );

            x -= largeurCarte + espace;

            panTotal.SetBounds(
                x,
                15,
                largeurCarte,
                hauteurCarte
            );

            // Positionnement du titre et de la description
            lbTitreEntete.Location = new Point(
                marge,
                30
            );

            //lbDescriptionEntete.Location = new Point(
            //    marge + 2,
            //    68
            //);
        }
        private void ConstruireListeFactures()
        {
            // Configuration du conteneur général
            panFlow.BackColor = Color.White;
            panFlow.Padding = new Padding(12);

            // Titre
            lbTitreListe = new Label();
            lbTitreListe.Text = "Liste des factures";
            lbTitreListe.Font = new Font(
                "Segoe UI", 13F, FontStyle.Bold);
            lbTitreListe.ForeColor = Color.FromArgb(35, 45, 60);
            lbTitreListe.AutoSize = true;
            lbTitreListe.BackColor = Color.Transparent;

            // Description
            lbDescriptionListe = new Label();
            lbDescriptionListe.Text =
                "Consultez les factures des patients ayant terminé leur hospitalisation.";
            lbDescriptionListe.Font = new Font(
                "Segoe UI", 9F, FontStyle.Regular);
            lbDescriptionListe.ForeColor =
                Color.FromArgb(120, 125, 135);
            lbDescriptionListe.AutoSize = true;
            lbDescriptionListe.BackColor = Color.Transparent;

            panFlow.Controls.Add(lbTitreListe);
            panFlow.Controls.Add(lbDescriptionListe);

            // Configuration du FlowLayoutPanel
            flow_info.Controls.Clear();

            flow_info.BackColor = Color.White;
            flow_info.BorderStyle = BorderStyle.None;

            flow_info.FlowDirection = FlowDirection.LeftToRight;
            flow_info.WrapContents = true;
            flow_info.AutoScroll = true;

            // Positionnement
            OrganiserListeFactures();

            panFlow.Resize += (s, e) => OrganiserListeFactures();
        }
        private void OrganiserListeFactures()
        {
            int marge = 12;

            lbTitreListe.Location = new Point(marge, 12);

            lbDescriptionListe.Location = new Point(
                marge,
                42
            );

            int hauteurEntete = 75;

            flow_info.Location = new Point(
                marge,
                hauteurEntete
            );

            flow_info.Size = new Size(
                panFlow.ClientSize.Width - (marge * 2),
                panFlow.ClientSize.Height - hauteurEntete - marge
            );
        }

        private Panel CreerCarteFacture(int idFacture,string numeroFacture,string nomPatient,DateTime dateSortie,decimal montantTotal,decimal montantPaye,decimal reste,string statut)
        {
            BunifuRoundedPanel carte = new BunifuRoundedPanel();

            carte.Size = new Size(310, 190);
            carte.BackColor = Color.FromArgb(250, 251, 253);
            carte.Margin = new Padding(8);
            carte.BorderRadius = 8;
            carte.BorderSize = 0;
            carte.ShadowColor = Color.Gray;
            carte.ShadowDepth = 8;

            // Numéro de facture
            Label lbNumero = new Label();
            lbNumero.Text = numeroFacture;
            lbNumero.Font = new Font(
                "Segoe UI", 11F, FontStyle.Bold);
            lbNumero.ForeColor = Color.FromArgb(40, 75, 130);
            lbNumero.Location = new Point(12, 12);
            lbNumero.AutoSize = true;

            // Statut
            Label lbStatut = new Label();
            lbStatut.Text = statut;
            lbStatut.Font = new Font(
                "Segoe UI", 8F, FontStyle.Bold);
            lbStatut.AutoSize = true;
            lbStatut.Location = new Point(195, 15);

            if (statut == "Payé")
                lbStatut.ForeColor = Color.FromArgb(35, 155, 100);
            else if (statut == "Partiellement payé")
                lbStatut.ForeColor = Color.FromArgb(210, 145, 35);
            else
                lbStatut.ForeColor = Color.FromArgb(210, 75, 75);

            // Patient
            Label lbPatient = new Label();
            lbPatient.Text = "Patient : " + nomPatient;
            lbPatient.Font = new Font(
                "Segoe UI", 9F, FontStyle.Bold);
            lbPatient.ForeColor = Color.FromArgb(55, 60, 70);
            lbPatient.Location = new Point(12, 48);
            lbPatient.Size = new Size(280, 22);

            // Date de sortie
            Label lbDate = new Label();
            lbDate.Text = "Date de sortie : " +
                dateSortie.ToString("dd/MM/yyyy");
            lbDate.Font = new Font("Segoe UI", 8.5F);
            lbDate.ForeColor = Color.Gray;
            lbDate.Location = new Point(12, 75);
            lbDate.AutoSize = true;

            // Montant total
            Label lbTotal = new Label();
            lbTotal.Text = "Total : " + montantTotal.ToString("N2") + " $";
            lbTotal.Font = new Font(
                "Segoe UI", 9F, FontStyle.Bold);
            lbTotal.Location = new Point(12, 103);
            lbTotal.AutoSize = true;

            // Montant payé
            Label lbPaye = new Label();
            lbPaye.Text = "Payé : " + montantPaye.ToString("N2") + " $";
            lbPaye.Font = new Font("Segoe UI", 8.5F);
            lbPaye.Location = new Point(12, 128);
            lbPaye.AutoSize = true;

            // Bouton consulter
            RoundedButton btConsulter = new RoundedButton();
            btConsulter.Text = "Consulter";
            btConsulter.Size = new Size(105, 25);
            btConsulter.Location = new Point(12, 150);
            btConsulter.BorderRadius = 8;
            btConsulter.HoverBackColor = Color.FromArgb(45,105,190);
            btConsulter.DefaultBackColor = Color.FromArgb(45, 105, 190);
            btConsulter.BorderColor = Color.FromArgb(40,100,180);
            btConsulter.ForeColor = Color.White;
            btConsulter.FlatAppearance.BorderSize = 0;

            btConsulter.Click += (s, e) =>
            {
                using (MesForms.Compt.Form_Detail_Facture formulaire = new MesForms.Compt.Form_Detail_Facture(idFacture))
                {
                    if (formulaire.ShowDialog() == DialogResult.OK)
                    {
                        ChargerFacturesHospitalisation();
                    }
                }
            };

            // Bouton imprimer
            RoundedButton btImprimer = new RoundedButton();
            btImprimer.Text = "Imprimer";
            btImprimer.Size = new Size(105, 25);
            btImprimer.Location = new Point(175, 150);
            btImprimer.BorderRadius = 8;
            btImprimer.BorderColor = Color.FromArgb(255, 90, 100);
            btImprimer.DefaultBackColor = Color.FromArgb(255, 80, 70);
            btImprimer.HoverBackColor = Color.FromArgb(255,90,100);
            btImprimer.ForeColor = Color.FromArgb(45, 55, 70);
            btImprimer.FlatAppearance.BorderSize = 0;

            btImprimer.Click += (s, e) =>
            {
                MesForms.FormFacturePrint facture = new MesForms.FormFacturePrint(idFacture);
                facture.ShowDialog();
            };

            carte.Controls.Add(lbNumero);
            carte.Controls.Add(lbStatut);
            carte.Controls.Add(lbPatient);
            carte.Controls.Add(lbDate);
            carte.Controls.Add(lbTotal);
            carte.Controls.Add(lbPaye);
            carte.Controls.Add(btConsulter);
            carte.Controls.Add(btImprimer);

            return carte;
        }

        private void ConsulterFacture(int idFacture)
        {
            MessageBox.Show(
                "Consultation de la facture N° " + idFacture,
                "Détails de la facture",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void ChargerFacturesHospitalisation()
        {
            try
            {
                flow_info.Controls.Clear();

                decimal montantTotal = 0;
                decimal montantPaye = 0;
                decimal montantNonPaye = 0;

                using (MySqlConnection con = MesClasses.ManagerClasse.GetConnexion())
                {
                   
                    string requete = @"
                SELECT
                    f.id_facture,
                    f.date_facture,
                    f.montant_total,
                    f.montant_paye,
                    f.reste,
                    f.statut,
                    p.id_patient,
                    p.nom,
                    p.post_nom,
                    p.prenom,
                    p.numero_fiche
                FROM facture f
                INNER JOIN patients p
                    ON f.id_patient = p.id_patient
                WHERE f.type_facture = 'Hospitalisé'
                ORDER BY f.id_facture DESC";

                    using (MySqlCommand cmd = new MySqlCommand(requete, con))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int idFacture = Convert.ToInt32(reader["id_facture"]);

                            string numeroFacture = "FAC-" + idFacture.ToString("D5");

                            string nomPatient =
                                reader["nom"].ToString() + " " +
                                reader["post_nom"].ToString() + " " +
                                reader["prenom"].ToString();

                            DateTime dateFacture =
                                reader["date_facture"] == DBNull.Value
                                ? DateTime.MinValue
                                : Convert.ToDateTime(reader["date_facture"]);

                            decimal total = Convert.ToDecimal(reader["montant_total"]);
                            decimal paye = Convert.ToDecimal(reader["montant_paye"]);
                            decimal reste = Convert.ToDecimal(reader["reste"]);

                            string statut = reader["statut"].ToString();

                            montantTotal += total;
                            montantPaye += paye;
                            montantNonPaye += reste;

                            Panel carte = CreerCarteFacture(
                                idFacture,
                                numeroFacture,
                                nomPatient.Trim(),
                                dateFacture,
                                total,
                                paye,
                                reste,
                                statut
                            );

                            flow_info.Controls.Add(carte);
                        }
                    }
                }

                ActualiserStatistiques(
                    montantTotal,
                    montantPaye,
                    montantNonPaye
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors du chargement des factures :\n" + ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void ActualiserStatistiques(decimal total,decimal paye,decimal nonPaye)
        {
            lbTotalValeur.Text = total.ToString("N2") + " $";
            lbPayeValeur.Text = paye.ToString("N2") + " $";
            lbNonPayeValeur.Text = nonPaye.ToString("N2") + " $";
        }

        private void bunifuRoundedPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void bt_add__Click(object sender, EventArgs e)
        {
            using (MesForms.Hospitalisation.Form_Ajout_Facture add = new MesForms.Hospitalisation.Form_Ajout_Facture())
            {
                if (add.ShowDialog() == DialogResult.OK)
                {
                    ChargerFacturesHospitalisation();
                }
            }
        }

    }
}
