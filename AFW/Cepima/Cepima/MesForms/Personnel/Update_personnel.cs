
using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Cepima.Data;
using Cepima.Services;

namespace Cepima.MesForms.Personnel
{
    public partial class Update_personnel : Form
    {
        private string id_personnel;
        private Database db = new Database();
        private bool remplacementEnCours = false;

        public Update_personnel(string id_)
        {
            InitializeComponent();
            this.id_personnel = id_;
        }

        // ======================================================
        // FERMER LE FORMULAIRE
        // ======================================================

        private void bt_delete_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ======================================================
        // MODIFIER LES INFORMATIONS DU PERSONNEL
        // ======================================================

        private void bt_modifier_Click(object sender, EventArgs e)
        {
            try
            {
                string queryUpdate = @"
                    UPDATE personnels
                    SET nom=@nom,
                        post_nom=@post,
                        prenom=@prenom,
                        sexe=@sexe,
                        situation_familliale=@sifa,
                        date_naissance=@naissance,
                        date_embauche=@embauche,
                        fonction=@fonction,
                        telephone=@phone,
                        adresse=@adresse
                    WHERE id_personnel=@id";

                MesClasses.ManagerClasse.request_params.Clear();

                MesClasses.ManagerClasse.request_params.Add("@nom", tb_mod_nom.Text);
                MesClasses.ManagerClasse.request_params.Add("@post", tb_mod_post.Text);
                MesClasses.ManagerClasse.request_params.Add("@prenom", tb_mod_prenom.Text);
                MesClasses.ManagerClasse.request_params.Add("@sexe", tb_mod_sexe.Text);
                MesClasses.ManagerClasse.request_params.Add("@sifa", tb_mod_sifa.Text);
                MesClasses.ManagerClasse.request_params.Add("@naissance", dt_naissance.Value.Date.ToString("yyyy-MM-dd"));
                MesClasses.ManagerClasse.request_params.Add("@embauche", dt_embauche.Value.Date.ToString("yyyy-MM-dd"));
                MesClasses.ManagerClasse.request_params.Add("@fonction", tb_mod_fonction.Text);
                MesClasses.ManagerClasse.request_params.Add("@phone", tb_mod_phone.Text);
                MesClasses.ManagerClasse.request_params.Add("@adresse", tb_mod_adresse.Text);
                MesClasses.ManagerClasse.request_params.Add("@id", this.id_personnel);

                MesClasses.ManagerClasse.CRUD(
                    queryUpdate,
                    MesClasses.ManagerClasse.request_params);

                MessageBox.Show(
                    "Modification réussie avec succès !",
                    "CEPIMA",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                MesForms.Personnel.Detail_Test.btRefresh.PerformClick();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur : " + ex.Message,
                    "CEPIMA",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ======================================================
        // CHARGEMENT DES INFORMATIONS DU PERSONNEL
        // ======================================================

        private void Update_personnel_Load(object sender, EventArgs e)
        {
            using (MySqlConnection con = MesClasses.ManagerClasse.GetConnexion())
            {
                try
                {
                    string query = @"
                        SELECT nom, post_nom, prenom, sexe,
                               date_naissance, situation_familliale,
                               date_embauche, adresse, telephone,
                               fonction, fingerprint_id
                        FROM personnels
                        WHERE id_personnel = @id";

                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@id", this.id_personnel);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                tb_mod_nom.Text = reader["nom"].ToString();
                                tb_mod_post.Text = reader["post_nom"].ToString();
                                tb_mod_prenom.Text = reader["prenom"].ToString();
                                tb_mod_sexe.Text = reader["sexe"].ToString();
                                tb_mod_sifa.Text = reader["situation_familliale"].ToString();
                                tb_mod_phone.Text = reader["telephone"].ToString();
                                tb_mod_adresse.Text = reader["adresse"].ToString();
                                tb_mod_fonction.Text = reader["fonction"].ToString();

                                if (reader["date_embauche"] != DBNull.Value)
                                    dt_embauche.Value = Convert.ToDateTime(reader["date_embauche"]);

                                if (reader["date_naissance"] != DBNull.Value)
                                    dt_naissance.Value = Convert.ToDateTime(reader["date_naissance"]);

                                picture_fingerprint.Visible =
                                    reader["fingerprint_id"] != DBNull.Value;
                            }
                            else
                            {
                                MessageBox.Show(
                                    "Personnel introuvable.",
                                    "CEPIMA",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Erreur lors du chargement : " + ex.Message,
                        "CEPIMA",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // ======================================================
        // ETAT DU FORMULAIRE
        // ======================================================

        private void SetFormBusy(bool busy, string message)
        {
            this.UseWaitCursor = busy;

            // On désactive le formulaire pendant l'opération.
            this.Enabled = !busy;

            if (busy)
                this.Text = "CEPIMA - " + message;
            else
                this.Text = "CEPIMA - Modification du personnel";
        }

        // ======================================================
        // OBTENIR OU GENERER LE FINGERPRINT ID
        // ======================================================

        private int ObtenirFingerprintId(int idPersonnel)
        {
            using (MySqlConnection con = db.GetConnection())
            {
                con.Open();

                // 1. Vérifier le personnel et son éventuel ID.
                string sqlExistant = @"
                    SELECT fingerprint_id
                    FROM personnels
                    WHERE id_personnel = @id
                    LIMIT 1";

                using (MySqlCommand cmd = new MySqlCommand(sqlExistant, con))
                {
                    cmd.Parameters.AddWithValue("@id", idPersonnel);

                    object resultat = cmd.ExecuteScalar();

                    if (resultat == null)
                        throw new Exception("Ce personnel n'existe pas.");

                    // Si un ID existe déjà, le conserver.
                    if (resultat != DBNull.Value)
                    {
                        int fingerprintId = Convert.ToInt32(resultat);

                        if (fingerprintId <= 0)
                            throw new Exception("Le fingerprint_id enregistré est invalide.");

                        return fingerprintId;
                    }
                }

                // 2. Aucun ID : chercher le prochain ID disponible.
                string sqlSuivant = @"
                    SELECT COALESCE(MAX(fingerprint_id), 0) + 1
                    FROM personnels";

                using (MySqlCommand cmd = new MySqlCommand(sqlSuivant, con))
                {
                    int nouvelId = Convert.ToInt32(cmd.ExecuteScalar());

                    if (nouvelId <= 0)
                        throw new Exception("Impossible de générer un Fingerprint ID.");

                    return nouvelId;
                }
            }
        }

        // ======================================================
        // ENREGISTRER LE FINGERPRINT ID DANS MYSQL
        // ======================================================

        private bool Save_fingerprint_id(
            int personnelId,
            int fingerprintId)
        {
            using (MySqlConnection con = db.GetConnection())
            {
                con.Open();

                using (MySqlTransaction tr = con.BeginTransaction())
                {
                    try
                    {
                        // Vérifier que cet ID n'appartient pas à un autre personnel.
                        string sqlDoublon = @"
                            SELECT COUNT(*)
                            FROM personnels
                            WHERE fingerprint_id = @fingerprint_id
                              AND id_personnel <> @personnel_id";

                        using (MySqlCommand cmd = new MySqlCommand(sqlDoublon, con, tr))
                        {
                            cmd.Parameters.AddWithValue("@fingerprint_id", fingerprintId);
                            cmd.Parameters.AddWithValue("@personnel_id", personnelId);

                            if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                            {
                                tr.Rollback();
                                return false;
                            }
                        }

                        // Affecter l'ID uniquement si le champ est libre
                        // ou contient déjà cet ID.
                        string sqlUpdate = @"
                            UPDATE personnels
                            SET fingerprint_id = @fingerprint_id
                            WHERE id_personnel = @personnel_id
                              AND (
                                  fingerprint_id IS NULL
                                  OR fingerprint_id = @fingerprint_id
                              )";

                        using (MySqlCommand cmd = new MySqlCommand(sqlUpdate, con, tr))
                        {
                            cmd.Parameters.AddWithValue("@fingerprint_id", fingerprintId);
                            cmd.Parameters.AddWithValue("@personnel_id", personnelId);

                            cmd.ExecuteNonQuery();
                        }

                        // Vérifier le résultat réel dans la base.
                        string sqlVerifier = @"
                            SELECT COUNT(*)
                            FROM personnels
                            WHERE id_personnel = @personnel_id
                              AND fingerprint_id = @fingerprint_id";

                        using (MySqlCommand cmd = new MySqlCommand(sqlVerifier, con, tr))
                        {
                            cmd.Parameters.AddWithValue("@personnel_id", personnelId);
                            cmd.Parameters.AddWithValue("@fingerprint_id", fingerprintId);

                            bool ok = Convert.ToInt32(cmd.ExecuteScalar()) == 1;

                            if (ok)
                                tr.Commit();
                            else
                                tr.Rollback();

                            return ok;
                        }
                    }
                    catch
                    {
                        tr.Rollback();
                        throw;
                    }
                }
            }
        }

        // ======================================================
        // REMPLACEMENT DE L'EMPREINTE
        // ======================================================

        private async Task<bool> RemplacerEmpreinteAsync(int fingerprintId)
        {
            if (fingerprintId <= 0)
                throw new Exception("Fingerprint ID invalide.");

            int personnelId = Convert.ToInt32(id_personnel);

            try
            {
                SetFormBusy(
                    true,
                    "Envoi de la demande au capteur...");

                // 1. Envoyer la requête POST à l'ESP32.
                bool demarre =
                    await FingerprintApi.StartFingerprintReplacement(fingerprintId);

                if (!demarre)
                {
                    MessageBox.Show(
                        "L'ESP32 n'a pas accepté la demande de remplacement.\n\n" +
                        "Vérifiez la connexion réseau, l'adresse IP de l'ESP32 " +
                        "et son état.",
                        "CEPIMA - R307",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return false;
                }

                // 2. Attendre la capture et l'enregistrement dans le R307.
                SetFormBusy(
                    true,
                    "Placez votre doigt sur le capteur...");

                string resultat =
                    await FingerprintApi.WaitEnrollmentResult(
                        fingerprintId,
                        "replace");

                if (resultat != "success")
                {
                    MessageBox.Show(
                        "Le remplacement de l'empreinte n'a pas abouti.\n\n" +
                        "Résultat : " + resultat,
                        "CEPIMA - R307",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return false;
                }

                // 3. Le R307 a confirmé le succès.
                // Maintenant seulement, enregistrer l'ID dans MySQL.
                SetFormBusy(
                    true,
                    "Mise à jour de la base de données...");

                bool sauvegarde =
                    Save_fingerprint_id(personnelId, fingerprintId);

                if (!sauvegarde)
                {
                    MessageBox.Show(
                        "Le capteur a confirmé l'enregistrement, mais MySQL " +
                        "n'a pas pu associer cet ID à ce personnel.\n\n" +
                        "Fingerprint ID : " + fingerprintId +
                        "\nVérifiez la fiche du personnel avant de recommencer.",
                        "CEPIMA - Base de données",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return false;
                }

                picture_fingerprint.Visible = true;

                MessageBox.Show(
                    "L'empreinte a été enregistrée avec succès !\n\n" +
                    "Fingerprint ID : " + fingerprintId,
                    "CEPIMA",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return true;
            }
            finally
            {
                SetFormBusy(false, "");
            }
        }

        // ======================================================
        // BOUTON REMPLACER L'EMPREINTE
        // ======================================================

        private async void btn_remplacer_empreinte_Click(
            object sender,
            EventArgs e)
        {
            if (remplacementEnCours)
                return;

            DialogResult confirmation = MessageBox.Show(
                "Voulez-vous remplacer l'empreinte de ce personnel ?",
                "CEPIMA - Remplacement",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmation != DialogResult.Yes)
                return;

            remplacementEnCours = true;

            try
            {
                int personnelId = Convert.ToInt32(id_personnel);

                // Réutiliser l'ID existant ou générer un nouvel ID.
                int fingerprintId =
                    ObtenirFingerprintId(personnelId);

                await RemplacerEmpreinteAsync(fingerprintId);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "CEPIMA - Remplacement",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            finally
            {
                remplacementEnCours = false;
                SetFormBusy(false, "");
            }
        }
    }
}
