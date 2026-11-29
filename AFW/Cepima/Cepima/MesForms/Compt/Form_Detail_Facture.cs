using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Cepima.Controls;
using System.Globalization;
namespace Cepima.MesForms.Compt
{
    public partial class Form_Detail_Facture : Form
    {
        private readonly int idFacture;

        private BunifuRoundedPanel panPrincipal;
        private BunifuRoundedPanel panEntete;
        private BunifuRoundedPanel panPatient;
        private BunifuRoundedPanel panFrais;
        private BunifuRoundedPanel panPaiement;
        private BunifuRoundedPanel panHistorique;

        private Label lbNumeroFacture;
        private Label lbPatient;
        private Label lbDate;
        private Label lbStatut;

        private Label lbTotal;
        private Label lbPaye;
        private Label lbReste;

        private TextBox tb_montant_paiement;

        private DataGridView dgvDetails;
        private DataGridView dgvPaiements;

        private RoundedButton btEnregistrer;
        private RoundedButton btFermer;

        private decimal montantTotal;
        private decimal montantPaye;
        private decimal reste;

        public Form_Detail_Facture(int id)
        {
            InitializeComponent();
            idFacture = id;

            InitialiserFormulaire();
            ConstruireInterface();

            ChargerInformationsFacture();
            ChargerDetailsFacture();
            ChargerHistoriquePaiements();
        }


        // =========================================
        // INITIALISATION DU FORMULAIRE
        // =========================================

        private void InitialiserFormulaire()
        {
            Text = "Détails de la facture";
            Size = new Size(890, 740);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.FromArgb(242, 245, 250);
            Font = new Font("Segoe UI", 9F);
        }

        // =========================================
        // CONSTRUCTION DE L'INTERFACE
        // =========================================


        private void ConstruireInterface()
        {
            panPrincipal = new BunifuRoundedPanel();
            panPrincipal.Dock = DockStyle.Fill;
            panPrincipal.Padding = new Padding(18);
            panPrincipal.BackColor = Color.FromArgb(242, 245, 249);
            panPrincipal.BorderRadius = 8;
            panPrincipal.BorderSize = 0;

            Controls.Add(panPrincipal);

            // =========================================
            // EN-TETE
            // =========================================

            panEntete = CreerPanel(
                new Point(18, 15),
                new Size(980, 75),
                Color.White);

            Label titre = new Label();
            titre.Text = "DÉTAILS DE LA FACTURE";
            titre.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            titre.ForeColor = Color.FromArgb(40, 75, 130);
            titre.Location = new Point(20, 12);
            titre.AutoSize = true;

            Label sousTitre = new Label();
            sousTitre.Text = "Consultation et suivi des paiements";
            sousTitre.Font = new Font("Segoe UI", 9F);
            sousTitre.ForeColor = Color.Gray;
            sousTitre.Location = new Point(22, 43);
            sousTitre.AutoSize = true;

            panEntete.Controls.Add(titre);
            panEntete.Controls.Add(sousTitre);

            // =========================================
            // INFORMATIONS PATIENT
            // =========================================

            panPatient = CreerPanel(
                new Point(18, 95),
                new Size(980, 90),
                Color.White);

            lbNumeroFacture = CreerLabel(
                "Facture : -", 20, 15, 11F, true);

            lbPatient = CreerLabel(
                "Patient : -", 20, 48, 10F, true);

            lbDate = CreerLabel(
                "Date : -", 480, 15, 9F, false);

            lbStatut = CreerLabel(
                "Statut : -", 480, 48, 9F, true);

            panPatient.Controls.Add(lbNumeroFacture);
            panPatient.Controls.Add(lbPatient);
            panPatient.Controls.Add(lbDate);
            panPatient.Controls.Add(lbStatut);

            // =========================================
            // DETAIL DES FRAIS
            // =========================================

            panFrais = CreerPanel(
                new Point(18, 193),
                new Size(980, 220),
                Color.White);

            Label titreFrais = CreerLabel(
                "DÉTAIL DES FRAIS", 15, 12, 11F, true);

            dgvDetails = CreerGrille();
            dgvDetails.Location = new Point(15, 40);
            dgvDetails.Size = new Size(950, 100);

            dgvDetails.Columns.Add("description", "Désignation");
            dgvDetails.Columns.Add("quantite", "Quantité");
            dgvDetails.Columns.Add("prix", "Prix unitaire");
            dgvDetails.Columns.Add("montant", "Montant");

            dgvDetails.Columns["description"].FillWeight = 45;
            dgvDetails.Columns["quantite"].FillWeight = 15;
            dgvDetails.Columns["prix"].FillWeight = 20;
            dgvDetails.Columns["montant"].FillWeight = 20;

            panFrais.Controls.Add(titreFrais);
            panFrais.Controls.Add(dgvDetails);

            // =========================================
            // SITUATION FINANCIERE
            // =========================================

            panPaiement = CreerPanel(
                new Point(18, 418),
                new Size(980, 80),
                Color.White);

            lbTotal = CreerLabel(
                "TOTAL : 0,00 $", 20, 18, 13F, true);

            lbPaye = CreerLabel(
                "PAYÉ : 0,00 $", 350, 18, 13F, true);

            lbReste = CreerLabel(
                "RESTE : 0,00 $", 680, 18, 13F, true);

            lbTotal.ForeColor = Color.FromArgb(40, 75, 130);
            lbPaye.ForeColor = Color.FromArgb(35, 155, 100);
            lbReste.ForeColor = Color.FromArgb(210, 75, 75);

            panPaiement.Controls.Add(lbTotal);
            panPaiement.Controls.Add(lbPaye);
            panPaiement.Controls.Add(lbReste);

            // =========================================
            // HISTORIQUE DES PAIEMENTS
            // =========================================

            panHistorique = CreerPanel(
                new Point(18, 505),
                new Size(980, 220),
                Color.White);

            Label titreHistorique = CreerLabel(
                "HISTORIQUE DES PAIEMENTS",
                15, 10, 10F, true);

            dgvPaiements = CreerGrille();

            dgvPaiements.Location = new Point(15, 38);

            // Le tableau occupe toute la surface disponible
            dgvPaiements.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            dgvPaiements.Size = new Size(
                panHistorique.ClientSize.Width - 30,
                panHistorique.ClientSize.Height - 48
            );

            dgvPaiements.Columns.Add("date", "Date");
            dgvPaiements.Columns.Add("montant", "Montant payé");
            dgvPaiements.Columns.Add("reste", "Reste");
            dgvPaiements.Columns.Add("type", "Type");

            dgvPaiements.Columns["date"].FillWeight = 20;
            dgvPaiements.Columns["montant"].FillWeight = 25;
            dgvPaiements.Columns["reste"].FillWeight = 25;
            dgvPaiements.Columns["type"].FillWeight = 20;

            panHistorique.Controls.Add(titreHistorique);
            panHistorique.Controls.Add(dgvPaiements);

            // =========================================
            // ZONE NOUVEAU PAIEMENT
            // =========================================

            Label titreVersement = CreerLabel(
                "NOUVEAU PAIEMENT", 20, 740, 10F, true);

            tb_montant_paiement = new TextBox();
            tb_montant_paiement.Location = new Point(180, 737);
            tb_montant_paiement.Size = new Size(500, 30);
            tb_montant_paiement.Font = new Font("Segoe UI", 10F);

            btEnregistrer = CreerBouton(
                "Enregistrer paiement",
                new Point(700, 732),
                new Size(190, 35),
                Color.FromArgb(45, 105, 190),
                Properties.Resources.save_30px);

            btEnregistrer.Click += (s, e) =>
            {
                EnregistrerPaiement();
            };

            // =========================================
            // AJOUT DES CONTROLES AU PANEL PRINCIPAL
            // =========================================

            panPrincipal.Controls.Add(panEntete);
            panPrincipal.Controls.Add(panPatient);
            panPrincipal.Controls.Add(panFrais);
            panPrincipal.Controls.Add(panPaiement);
            panPrincipal.Controls.Add(panHistorique);
            panPrincipal.Controls.Add(titreVersement);
            panPrincipal.Controls.Add(tb_montant_paiement);
            panPrincipal.Controls.Add(btEnregistrer);
        }
        // =========================================
        // CREATION DES PANELS
        // =========================================

        private BunifuRoundedPanel CreerPanel(Point position, Size taille, Color couleur)
        {
            BunifuRoundedPanel panel = new BunifuRoundedPanel();

            panel.Location = position;
            panel.Size = taille;
            panel.BackColor = couleur;
            panel.BorderRadius = 8;
            panel.BorderSize = 0;
            panel.ShadowColor = Color.Gray;
            panel.ShadowDepth = 8;

            return panel;
        }

        private Label CreerLabel(string texte, int x, int y,float taille, bool gras)
        {
            Label label = new Label();

            label.Text = texte;
            label.Location = new Point(x, y);
            label.AutoSize = true;
            label.Font = new Font(
                "Segoe UI",
                taille,
                gras ? FontStyle.Bold : FontStyle.Regular);

            label.ForeColor = Color.FromArgb(55, 65, 80);

            return label;
        }

        private DataGridView CreerGrille()
        {
            DataGridView dgv = new DataGridView();

            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.ReadOnly = true;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(40, 75, 130);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);

            dgv.DefaultCellStyle.Font =
                new Font("Segoe UI", 9F);
            dgv.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(225, 239, 252);
            dgv.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(35, 43, 55);

            dgv.RowTemplate.Height = 32;
            dgv.ColumnHeadersHeight = 35;

            return dgv;
        }

        private RoundedButton CreerBouton(string texte, Point position,Size taille, Color couleur,Image image)
        {
            RoundedButton bouton = new RoundedButton();

            bouton.Text = texte;
            bouton.Location = position;
            bouton.Size = taille;
            bouton.BorderRadius = 8;
            bouton.DefaultBackColor = couleur;
            bouton.HoverBackColor = Color.FromArgb(
                Math.Min(couleur.R + 15, 255),
                Math.Min(couleur.G + 15, 255),
                Math.Min(couleur.B + 15, 255));

            bouton.ForeColor = Color.White;
            bouton.BorderColor = couleur;
            bouton.Font = new System.Drawing.Font("Segoe UI",10,FontStyle.Bold);
            bouton.FlatAppearance.BorderSize = 0;
            bouton.Image = image;

            return bouton;
        }

        // =========================================
        // CHARGER INFORMATIONS FACTURE ET PATIENT
        // =========================================

        private void ChargerInformationsFacture()
        {
            try
            {
                using (MySqlConnection con =
                    MesClasses.ManagerClasse.GetConnexion())
                {
                    if (con.State != ConnectionState.Open)
                        con.Open();

                    string requete = @"
                        SELECT
                            f.id_facture,
                            f.date_facture,
                            f.montant_total,
                            f.montant_paye,
                            f.reste,
                            f.statut,
                            p.nom,
                            p.post_nom,
                            p.prenom
                        FROM facture f
                        INNER JOIN patients p
                            ON p.id_patient = f.id_patient
                        WHERE f.id_facture = @id";

                    using (MySqlCommand cmd =
                        new MySqlCommand(requete, con))
                    {
                        cmd.Parameters.AddWithValue("@id", idFacture);

                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (!dr.Read())
                                throw new Exception(
                                    "Facture introuvable.");

                            string nomPatient =
                                dr["nom"].ToString() + " " +
                                dr["post_nom"].ToString() + " " +
                                dr["prenom"].ToString();

                            montantTotal =
                                Convert.ToDecimal(dr["montant_total"]);

                            montantPaye =
                                Convert.ToDecimal(dr["montant_paye"]);

                            reste =
                                Convert.ToDecimal(dr["reste"]);

                            lbNumeroFacture.Text =
                                "Facture N° : " + dr["id_facture"];

                            lbPatient.Text =
                                "Patient : " + nomPatient;

                            lbDate.Text =
                                "Date facture : " +
                                Convert.ToDateTime(
                                    dr["date_facture"]).ToString("dd/MM/yyyy");

                            lbStatut.Text =
                                "Statut : " + dr["statut"];
                        }
                    }
                }

                lbTotal.Text =
                    "TOTAL : " + montantTotal.ToString("N2") + " $";

                lbPaye.Text =
                    "PAYÉ : " + montantPaye.ToString("N2") + " $";

                lbReste.Text =
                    "RESTE : " + reste.ToString("N2") + " $";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors du chargement de la facture :\n" +
                    ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================
        // CHARGER LES DETAILS DE FACTURE
        // =========================================

        private void ChargerDetailsFacture()
        {
            try
            {
                dgvDetails.Rows.Clear();

                using (MySqlConnection con =
                    MesClasses.ManagerClasse.GetConnexion())
                {
                    if (con.State != ConnectionState.Open)
                        con.Open();

                    string requete = @"
                        SELECT
                            description,
                            quantite,
                            prix_unitaire,
                            montant
                        FROM detail_facture
                        WHERE id_facture = @id
                        ORDER BY id_detail_facture";

                    using (MySqlCommand cmd =
                        new MySqlCommand(requete, con))
                    {
                        cmd.Parameters.AddWithValue("@id", idFacture);

                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                dgvDetails.Rows.Add(
                                    dr["description"].ToString(),
                                    dr["quantite"].ToString(),
                                    Convert.ToDecimal(
                                        dr["prix_unitaire"]).ToString("N2") + " $",
                                    Convert.ToDecimal(
                                        dr["montant"]).ToString("N2") + " $"
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors du chargement des détails :\n" +
                    ex.Message);
            }
        }

        // =========================================
        // CHARGER HISTORIQUE DES PAIEMENTS
        // =========================================

        private void ChargerHistoriquePaiements()
        {
            try
            {
                dgvPaiements.Rows.Clear();

                using (MySqlConnection con =
                    MesClasses.ManagerClasse.GetConnexion())
                {
                    if (con.State != ConnectionState.Open)
                        con.Open();

                    string requete = @"
                        SELECT
                            date_paiement,
                            montant,
                            reste,
                            type_paiement
                        FROM paiement
                        WHERE id_facture = @id
                        ORDER BY date_paiement DESC, id_paiement DESC";

                    using (MySqlCommand cmd =
                        new MySqlCommand(requete, con))
                    {
                        cmd.Parameters.AddWithValue("@id", idFacture);

                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                dgvPaiements.Rows.Add(
                                    Convert.ToDateTime(
                                        dr["date_paiement"]).ToString("dd/MM/yyyy"),
                                    Convert.ToDecimal(
                                        dr["montant"]).ToString("N2") + " $",
                                    Convert.ToDecimal(
                                        dr["reste"]).ToString("N2") + " $",
                                    dr["type_paiement"].ToString()
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors du chargement des paiements :\n" +
                    ex.Message);
            }
        }

        private void EnregistrerPaiement()
        {
            decimal montant;

            if (!decimal.TryParse(
                tb_montant_paiement.Text.Trim(),
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out montant))
            {
                MessageBox.Show(
                    "Veuillez saisir un montant valide.",
                    "Paiement",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                tb_montant_paiement.Focus();
                return;
            }

            if (montant <= 0)
            {
                MessageBox.Show(
                    "Le montant doit être supérieur à zéro.",
                    "Paiement",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            MySqlConnection con = null;
            MySqlTransaction tr = null;

            try
            {
                con = MesClasses.ManagerClasse.GetConnexion();
                tr = con.BeginTransaction();

                // Verrouiller la facture pendant le paiement
                string query = @"
            SELECT montant_total
            FROM facture
            WHERE id_facture = @id
            FOR UPDATE";

                decimal totalFacture;

                using (MySqlCommand cmd = new MySqlCommand(query, con, tr))
                {
                    cmd.Parameters.AddWithValue("@id", idFacture);

                    object resultat = cmd.ExecuteScalar();

                    if (resultat == null || resultat == DBNull.Value)
                        throw new Exception("Facture introuvable.");

                    totalFacture = Convert.ToDecimal(resultat);
                }

                // Enregistrer le paiement général
                MesClasses.ReceptionManager.PayerFactureGenerale(
                    idFacture,
                    montant,
                    DateTime.Now,
                    con,
                    tr
                );

                // Ajouter la recette dans le livre de caisse
                MesClasses.ReceptionManager.AjouterLivreCaisse(
                    montant,
                    0m,
                    "Hospitalisation",
                    "Paiement de la facture N° " + idFacture,
                    con,
                    tr
                );

                // Valider les deux opérations ensemble
                tr.Commit();

                MessageBox.Show(
                    "Paiement enregistré avec succès.",
                    "Paiement",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                tb_montant_paiement.Clear();

                // Actualiser les informations affichées
                ChargerInformationsFacture();
                ChargerHistoriquePaiements();

            }
            catch (Exception ex)
            {
                if (tr != null)
                {
                    try
                    {
                        tr.Rollback();
                    }
                    catch { }
                }

                MessageBox.Show(
                    "Erreur lors de l'enregistrement du paiement :\n" +
                    ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (tr != null)
                    tr.Dispose();
            }
        }

    }
}
