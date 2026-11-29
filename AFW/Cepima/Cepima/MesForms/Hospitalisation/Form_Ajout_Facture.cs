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
using System.Globalization;
namespace Cepima.MesForms.Hospitalisation
{
    public partial class Form_Ajout_Facture : Form
    {
        private DataTable tableMedicaments;
        public Form_Ajout_Facture()
        {
            InitializeComponent();
           
            ChargerTypesChambres();

            // Changement du type de chambre
            cbx_type_chambre.SelectedIndexChanged += (s, e) =>
            {
                ChargerNumerosChambres();
                ChargerTarifChambre();
            };

            // Changement de la date de début
            dt_debut.ValueChanged += (s, e) =>
            {
                CalculerMontantSejour();
            };

            // Changement de la date de fin
            dt_final.ValueChanged += (s, e) =>
            {
                CalculerMontantSejour();
            };
           
        }

        private void ChargerNumerosChambres()
        {
            try
            {
                numero_chambre.Items.Clear();
                numero_chambre.SelectedIndex = -1;

                if (cbx_type_chambre.SelectedIndex == -1)
                    return;

                using (MySqlConnection con =
                    MesClasses.ManagerClasse.GetConnexion())
                {

                    string requete = @"
                SELECT DISTINCT numero_chambre
                FROM chambre
                WHERE type_chambre = @type
                AND statut = 'Disponible'
                AND numero_chambre IS NOT NULL
                ORDER BY numero_chambre ASC";

                    using (MySqlCommand cmd = new MySqlCommand(requete, con))
                    {
                        cmd.Parameters.AddWithValue(
                            "@type", cbx_type_chambre.Text);

                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                numero_chambre.Items.Add("Chambre N° : " + dr["numero_chambre"].ToString());
                            }
                        }
                    }
                }

                if (numero_chambre.Items.Count > 0)
                    numero_chambre.SelectedIndex = 0;
                else
                    MessageBox.Show(
                        "Aucune chambre disponible pour ce type.",
                        "Information",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors du chargement des numéros de chambres :\n"
                    + ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ChargerTypesChambres()
        {
            try
            {
                using (MySqlConnection con =
                    MesClasses.ManagerClasse.GetConnexion())
                {

                    string requete = @"
                SELECT DISTINCT type_chambre
                FROM chambre
                WHERE type_chambre IS NOT NULL
                ORDER BY type_chambre ASC";

                    using (MySqlCommand cmd =
                        new MySqlCommand(requete, con))
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        cbx_type_chambre.Items.Clear();

                        while (dr.Read())
                        {
                            cbx_type_chambre.Items.Add(
                                dr["type_chambre"].ToString()
                            );
                        }
                    }
                }

                cbx_type_chambre.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors du chargement des types de chambres :\n" +
                    ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ChargerTarifChambre()
        {
            try
            {
                if (cbx_type_chambre.SelectedIndex == -1)
                {
                    tb_tarif.Clear();
                    CalculerMontantSejour();
                    return;
                }

                using (MySqlConnection con =
                    MesClasses.ManagerClasse.GetConnexion())
                {
                    

                    string requete = @"
                SELECT DISTINCT tarif_journalier
                FROM chambre
                WHERE type_chambre = @type
                AND tarif_journalier IS NOT NULL";

                    using (MySqlCommand cmd = new MySqlCommand(requete, con))
                    {
                        cmd.Parameters.AddWithValue(
                            "@type",
                            cbx_type_chambre.Text
                        );

                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            List<decimal> tarifs = new List<decimal>();

                            while (dr.Read())
                            {
                                tarifs.Add(Convert.ToDecimal(
                                    dr["tarif_journalier"]
                                ));
                            }

                            if (tarifs.Count == 0)
                            {
                                tb_tarif.Clear();
                                MessageBox.Show(
                                    "Aucun tarif trouvé pour ce type de chambre.",
                                    "Information",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information
                                );
                            }
                            else if (tarifs.Count > 1)
                            {
                                tb_tarif.Clear();
                                MessageBox.Show(
                                    "Ce type de chambre possède plusieurs tarifs. " +
                                    "Il faudra sélectionner une chambre précise.",
                                    "Tarifs différents",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning
                                );
                            }
                            else
                            {
                                tb_tarif.Text = tarifs[0].ToString("N2");
                            }
                        }
                    }
                }

                CalculerMontantSejour();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors du chargement du tarif :\n" + ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void CalculerMontantSejour()
        {
            try
            {
                DateTime dateDebut = dt_debut.Value.Date;
                DateTime dateFin = dt_final.Value.Date;

                if (dateFin < dateDebut)
                {
                    tb_jour.Text = "0";
                    tb_total.Text = "0.00";
                    return;
                }

                // Calcul de la durée du séjour
                int nombreJours = (dateFin - dateDebut).Days;

                // Un séjour effectué le même jour compte pour un jour
                if (nombreJours == 0)
                    nombreJours = 1;

                tb_jour.Text = nombreJours.ToString();

                // Récupération du tarif journalier
                decimal tarif = 0;

                if (!string.IsNullOrWhiteSpace(tb_tarif.Text))
                {
                    decimal.TryParse(
                        tb_tarif.Text,
                        System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.CurrentCulture,
                        out tarif
                    );
                }

                // Calcul du montant total
                decimal montantTotal = nombreJours * tarif;

                tb_total.Text = montantTotal.ToString("N2");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors du calcul du séjour :\n" + ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void bt_save_Click(object sender, EventArgs e)
        {
            // Vérification des informations du patient
            if (string.IsNullOrWhiteSpace(tb_nom.Text) ||
                string.IsNullOrWhiteSpace(tb_postnom.Text) ||
                string.IsNullOrWhiteSpace(tb_prenom.Text) ||
                cbx_sexe.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Veuillez compléter les informations du patient.",
                    "Informations manquantes",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // Vérification de la chambre
            if (cbx_type_chambre.SelectedIndex == -1 || numero_chambre.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Veuillez sélectionner une chambre.",
                    "Chambre manquante",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DateTime dateDebut = dt_debut.Value.Date;
            DateTime dateFin = dt_final.Value.Date;

            if (dateFin < dateDebut)
            {
                MessageBox.Show(
                    "La date de sortie ne peut pas être antérieure à la date d'entrée.",
                    "Dates incorrectes",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            decimal montantSejour;
            decimal montantMedicaments;

            if (!decimal.TryParse(
                tb_total.Text,
                NumberStyles.Any,
                CultureInfo.CurrentCulture,
                out montantSejour))
            {
                MessageBox.Show("Le montant du séjour est incorrect.");
                return;
            }

            if (!decimal.TryParse(
                tb_montant_medicaments.Text,
                NumberStyles.Any,
                CultureInfo.CurrentCulture,
                out montantMedicaments))
            {
                MessageBox.Show("Le montant des médicaments est incorrect.");
                return;
            }

            if (montantSejour < 0 || montantMedicaments < 0)
            {
                MessageBox.Show("Les montants ne peuvent pas être négatifs.");
                return;
            }

            decimal montantTotal = montantSejour + montantMedicaments;

            MySqlConnection con = null;
            MySqlTransaction transaction = null;

            try
            {
                con = MesClasses.ManagerClasse.GetConnexion();


                transaction = con.BeginTransaction();

                int idPatient;
                int idChambre;
                int idCentre;
                int idService;
                int idHospitalisation;
                int idFacture;

                decimal tarifJournalier;

                // =========================================
                // 1. ENREGISTRER LE PATIENT
                // =========================================

                // Nous récupérons d'abord les informations
                // de la chambre pour connaître son centre.

                string requeteChambre = @"
            SELECT
                id_chambre,
                id_centre,
                id_service,
                tarif_journalier
            FROM chambre
            WHERE numero_chambre = @numero
            AND type_chambre = @type
            AND statut = 'Disponible'
            FOR UPDATE";

                using (MySqlCommand cmd = new MySqlCommand(
                    requeteChambre, con, transaction))
                {
                    cmd.Parameters.AddWithValue(
                        "@numero", Convert.ToInt32(numero_chambre.Text.Split(':')[1].Trim()));

                    cmd.Parameters.AddWithValue(
                        "@type",
                        cbx_type_chambre.Text);

                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (!dr.Read())
                        {
                            throw new Exception(
                                "Cette chambre n'existe pas ou n'est pas disponible.");
                        }

                        idChambre = Convert.ToInt32(dr["id_chambre"]);

                        if (dr["id_centre"] == DBNull.Value)
                            throw new Exception(
                                "La chambre n'est associée à aucun centre.");

                        idCentre = Convert.ToInt32(dr["id_centre"]);
                        idService = Convert.ToInt32(dr["id_service"]);

                        tarifJournalier = dr["tarif_journalier"] == DBNull.Value
                            ? 0m
                            : Convert.ToDecimal(dr["tarif_journalier"]);

                        if (dr.Read())
                            throw new Exception(
                                "Plusieurs chambres correspondent à ce numéro et à ce type.");
                    }
                }

                // Enregistrement du patient

                string requetePatient = @"
            INSERT INTO patients
            (
                nom,
                post_nom,
                prenom,
                sexe,
                date_creation,
                id_centre
            )
            VALUES
            (
                @nom,
                @post_nom,
                @prenom,
                @sexe,
                CURDATE(),
                @id_centre
            )";

                using (MySqlCommand cmd = new MySqlCommand(
                    requetePatient, con, transaction))
                {
                    cmd.Parameters.AddWithValue("@nom", tb_nom.Text.Trim());
                    cmd.Parameters.AddWithValue("@post_nom", tb_postnom.Text.Trim());
                    cmd.Parameters.AddWithValue("@prenom", tb_prenom.Text.Trim());
                    cmd.Parameters.AddWithValue("@sexe", cbx_sexe.Text);
                    cmd.Parameters.AddWithValue("@id_centre", idCentre);

                    cmd.ExecuteNonQuery();

                    idPatient = Convert.ToInt32(cmd.LastInsertedId);
                }

                // =========================================
                // 2. ENREGISTRER L'HOSPITALISATION
                // =========================================

                string requeteHospitalisation = @"
            INSERT INTO hospitalisation
            (
                id_patient,
                id_centre,
                id_service,
                id_chambre,
                id_consultation,
                date_entree,
                date_sortie,
                motif,
                etat
            )
            VALUES
            (
                @patient,
                @centre,
                @service,
                @chambre,
                NULL,
                @date_entree,
                @date_sortie,
                NULL,
                @etat
            )";

                using (MySqlCommand cmd = new MySqlCommand(
                    requeteHospitalisation, con, transaction))
                {
                    cmd.Parameters.AddWithValue("@patient", idPatient);
                    cmd.Parameters.AddWithValue("@centre", idCentre);
                    cmd.Parameters.AddWithValue("@service", idService);
                    cmd.Parameters.AddWithValue("@chambre", idChambre);
                    cmd.Parameters.AddWithValue("@date_entree", dateDebut);
                    cmd.Parameters.AddWithValue("@date_sortie", dateFin);
                    cmd.Parameters.AddWithValue(
                        "@etat",
                        cbx_statut_hospi.Text);

                    cmd.ExecuteNonQuery();

                    idHospitalisation =
                        Convert.ToInt32(cmd.LastInsertedId);
                }

                // =========================================
                // 3. LIBÉRER LA CHAMBRE APRÈS LA SORTIE
                // =========================================

                string requeteStatutChambre = @"
                UPDATE chambre
                SET statut = 'Disponible'
                WHERE id_chambre = @chambre
                AND statut = 'Occupée'";

                using (MySqlCommand cmd = new MySqlCommand(
                    requeteStatutChambre, con, transaction))
                {
                    cmd.Parameters.AddWithValue("@chambre", idChambre);

                    if (cmd.ExecuteNonQuery() != 1)
                        throw new Exception(
                            "Impossible de libérer cette chambre. " +
                            "Vérifiez son statut actuel.");
                }

                // =========================================
                // 4. ENREGISTRER LA FACTURE
                // =========================================

                string requeteFacture = @"
            INSERT INTO facture
            (
                id_patient,
                id_consultation,
                id_centre,
                type_facture,
                date_facture,
                montant_total,
                montant_paye,
                reste,
                statut
            )
            VALUES
            (
                @patient,
                NULL,
                @centre,
                'Hospitalisé',
                CURDATE(),
                @total,
                0,
                @reste,
                'Non payé'
            )";

                using (MySqlCommand cmd = new MySqlCommand(
                    requeteFacture, con, transaction))
                {
                    cmd.Parameters.AddWithValue("@patient", idPatient);
                    cmd.Parameters.AddWithValue("@centre", idCentre);
                    cmd.Parameters.AddWithValue("@total", montantTotal);
                    cmd.Parameters.AddWithValue("@reste", montantTotal);

                    cmd.ExecuteNonQuery();

                    idFacture = Convert.ToInt32(cmd.LastInsertedId);
                }

                // =========================================
                // 5. ENREGISTRER LES DÉTAILS DE LA FACTURE
                // =========================================

                string requeteDetail = @"
            INSERT INTO detail_facture
            (
                id_facture,
                id_prestation,
                description,
                quantite,
                prix_unitaire,
                montant
            )
            VALUES
            (
                @facture,
                NULL,
                @description,
                1,
                @prix,
                @montant
            )";

                // Rubrique Hospitalisation
                using (MySqlCommand cmd = new MySqlCommand(
                    requeteDetail, con, transaction))
                {
                    cmd.Parameters.AddWithValue("@facture", idFacture);
                    cmd.Parameters.AddWithValue(
                        "@description", "Hospitalisation");
                    cmd.Parameters.AddWithValue("@prix", montantSejour);
                    cmd.Parameters.AddWithValue("@montant", montantSejour);

                    cmd.ExecuteNonQuery();
                }

                // Rubrique Médicaments
                if (montantMedicaments > 0)
                {
                    using (MySqlCommand cmd = new MySqlCommand(
                        requeteDetail, con, transaction))
                    {
                        cmd.Parameters.AddWithValue("@facture", idFacture);
                        cmd.Parameters.AddWithValue(
                            "@description", "Médicaments");
                        cmd.Parameters.AddWithValue("@prix", montantMedicaments);
                        cmd.Parameters.AddWithValue("@montant", montantMedicaments);

                        cmd.ExecuteNonQuery();
                    }
                }

                // =========================================
                // 6. VALIDATION DE LA TRANSACTION
                // =========================================

                transaction.Commit();

                MessageBox.Show(
                    "L'hospitalisation et la facture ont été enregistrées avec succès.\n\n" +
                    "Numéro de facture : " + idFacture +
                    "\nMontant du séjour : " + montantSejour.ToString("N2") + " $" +
                    "\nMédicaments : " + montantMedicaments.ToString("N2") + " $" +
                    "\nTotal : " + montantTotal.ToString("N2") + " $",
                    "Enregistrement réussi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                if (transaction != null)
                {
                    try
                    {
                        transaction.Rollback();
                    }
                    catch { }
                }

                MessageBox.Show(
                    "L'enregistrement a échoué :\n" + ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (transaction != null)
                    transaction.Dispose();
            }
        }
    }
}
