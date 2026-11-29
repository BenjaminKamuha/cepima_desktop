namespace Cepima.MesUserCases.Comptabilité
{
    partial class Paiement_Hospitalisation
    {
        /// <summary> 
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur de composants

        /// <summary> 
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas 
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.bunifuRoundedPanel1 = new BunifuRoundedPanel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.panFlow = new BunifuRoundedPanel();
            this.flow_info = new System.Windows.Forms.FlowLayoutPanel();
            this.panEntete = new BunifuRoundedPanel();
            this.bt_add_ = new RoundedButton();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panTotal = new BunifuRoundedPanel();
            this.panPaye = new BunifuRoundedPanel();
            this.panNonPaye = new BunifuRoundedPanel();
            this.bunifuRoundedPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.panFlow.SuspendLayout();
            this.panEntete.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // bunifuRoundedPanel1
            // 
            this.bunifuRoundedPanel1.BorderColor = System.Drawing.Color.DarkBlue;
            this.bunifuRoundedPanel1.BorderRadius = 8;
            this.bunifuRoundedPanel1.BorderSize = 0;
            this.bunifuRoundedPanel1.Controls.Add(this.tableLayoutPanel2);
            this.bunifuRoundedPanel1.Controls.Add(this.panEntete);
            this.bunifuRoundedPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bunifuRoundedPanel1.Location = new System.Drawing.Point(0, 0);
            this.bunifuRoundedPanel1.Name = "bunifuRoundedPanel1";
            this.bunifuRoundedPanel1.ShadowColor = System.Drawing.Color.Gray;
            this.bunifuRoundedPanel1.ShadowDepth = 8;
            this.bunifuRoundedPanel1.Size = new System.Drawing.Size(1021, 519);
            this.bunifuRoundedPanel1.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.panFlow, 0, 0);
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 158);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(1015, 358);
            this.tableLayoutPanel2.TabIndex = 1;
            // 
            // panFlow
            // 
            this.panFlow.BorderColor = System.Drawing.Color.DarkBlue;
            this.panFlow.BorderRadius = 8;
            this.panFlow.BorderSize = 0;
            this.panFlow.Controls.Add(this.flow_info);
            this.panFlow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panFlow.Location = new System.Drawing.Point(3, 3);
            this.panFlow.Name = "panFlow";
            this.panFlow.ShadowColor = System.Drawing.Color.Gray;
            this.panFlow.ShadowDepth = 8;
            this.panFlow.Size = new System.Drawing.Size(1009, 352);
            this.panFlow.TabIndex = 0;
            // 
            // flow_info
            // 
            this.flow_info.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flow_info.Location = new System.Drawing.Point(3, 13);
            this.flow_info.Name = "flow_info";
            this.flow_info.Size = new System.Drawing.Size(995, 334);
            this.flow_info.TabIndex = 0;
            // 
            // panEntete
            // 
            this.panEntete.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panEntete.BorderColor = System.Drawing.Color.DarkBlue;
            this.panEntete.BorderRadius = 8;
            this.panEntete.BorderSize = 0;
            this.panEntete.Controls.Add(this.bt_add_);
            this.panEntete.Controls.Add(this.tableLayoutPanel1);
            this.panEntete.Location = new System.Drawing.Point(9, 14);
            this.panEntete.Name = "panEntete";
            this.panEntete.ShadowColor = System.Drawing.Color.Gray;
            this.panEntete.ShadowDepth = 8;
            this.panEntete.Size = new System.Drawing.Size(1006, 138);
            this.panEntete.TabIndex = 0;
            // 
            // bt_add_
            // 
            this.bt_add_.BackColor = System.Drawing.Color.Transparent;
            this.bt_add_.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(98)))), ((int)(((byte)(168)))));
            this.bt_add_.BorderRadius = 10;
            this.bt_add_.ButtonText = "Créer une facture";
            this.bt_add_.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_add_.DefaultBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.bt_add_.FlatAppearance.BorderSize = 0;
            this.bt_add_.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bt_add_.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bt_add_.ForeColor = System.Drawing.Color.White;
            this.bt_add_.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(98)))), ((int)(((byte)(168)))));
            this.bt_add_.Image = global::Cepima.Properties.Resources.add_30px;
            this.bt_add_.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bt_add_.Location = new System.Drawing.Point(14, 64);
            this.bt_add_.Name = "bt_add_";
            this.bt_add_.Size = new System.Drawing.Size(258, 41);
            this.bt_add_.TabIndex = 2;
            this.bt_add_.Text = "Créer une facture";
            this.bt_add_.TextColor = System.Drawing.Color.White;
            this.bt_add_.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.bt_add_.UseVisualStyleBackColor = false;
            this.bt_add_.Click += new System.EventHandler(this.bt_add__Click);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.Controls.Add(this.panTotal, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.panPaye, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.panNonPaye, 2, 0);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(292, 6);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(703, 127);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // panTotal
            // 
            this.panTotal.BorderColor = System.Drawing.Color.DarkBlue;
            this.panTotal.BorderRadius = 8;
            this.panTotal.BorderSize = 0;
            this.panTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panTotal.Location = new System.Drawing.Point(3, 3);
            this.panTotal.Name = "panTotal";
            this.panTotal.ShadowColor = System.Drawing.Color.Gray;
            this.panTotal.ShadowDepth = 8;
            this.panTotal.Size = new System.Drawing.Size(228, 121);
            this.panTotal.TabIndex = 0;
            this.panTotal.Paint += new System.Windows.Forms.PaintEventHandler(this.bunifuRoundedPanel2_Paint);
            // 
            // panPaye
            // 
            this.panPaye.BorderColor = System.Drawing.Color.DarkBlue;
            this.panPaye.BorderRadius = 8;
            this.panPaye.BorderSize = 0;
            this.panPaye.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panPaye.Location = new System.Drawing.Point(237, 3);
            this.panPaye.Name = "panPaye";
            this.panPaye.ShadowColor = System.Drawing.Color.Gray;
            this.panPaye.ShadowDepth = 8;
            this.panPaye.Size = new System.Drawing.Size(228, 121);
            this.panPaye.TabIndex = 0;
            // 
            // panNonPaye
            // 
            this.panNonPaye.BorderColor = System.Drawing.Color.DarkBlue;
            this.panNonPaye.BorderRadius = 8;
            this.panNonPaye.BorderSize = 0;
            this.panNonPaye.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panNonPaye.Location = new System.Drawing.Point(471, 3);
            this.panNonPaye.Name = "panNonPaye";
            this.panNonPaye.ShadowColor = System.Drawing.Color.Gray;
            this.panNonPaye.ShadowDepth = 8;
            this.panNonPaye.Size = new System.Drawing.Size(229, 121);
            this.panNonPaye.TabIndex = 0;
            // 
            // Paiement_Hospitalisation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.bunifuRoundedPanel1);
            this.Name = "Paiement_Hospitalisation";
            this.Size = new System.Drawing.Size(1021, 519);
            this.bunifuRoundedPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.panFlow.ResumeLayout(false);
            this.panEntete.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private BunifuRoundedPanel bunifuRoundedPanel1;
        private BunifuRoundedPanel panEntete;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private BunifuRoundedPanel panTotal;
        private BunifuRoundedPanel panPaye;
        private BunifuRoundedPanel panNonPaye;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private BunifuRoundedPanel panFlow;
        private System.Windows.Forms.FlowLayoutPanel flow_info;
        private RoundedButton bt_add_;
    }
}
