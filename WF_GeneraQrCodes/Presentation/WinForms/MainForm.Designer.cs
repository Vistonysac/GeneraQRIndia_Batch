namespace SAP.QrCodes.WinForms
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtServiceLayerUrl = new TextBox();
            label2 = new Label();
            txtCompany = new TextBox();
            label3 = new Label();
            txtUser = new TextBox();
            label4 = new Label();
            txtPassword = new TextBox();
            label5 = new Label();
            numCantidad = new NumericUpDown();
            label6 = new Label();
            dtpValidTo = new DateTimePicker();
            label7 = new Label();
            numAmount = new NumericUpDown();
            btnStart = new Button();
            progressBar = new ProgressBar();
            lblStatus = new Label();
            label8 = new Label();
            numBatch = new NumericUpDown();
            label9 = new Label();
            numPage = new NumericUpDown();
            dtpValidFrom = new DateTimePicker();
            label10 = new Label();
            txtGrupo = new TextBox();
            label11 = new Label();
            label12 = new Label();
            label13 = new Label();
            lblinicio = new Label();
            lblfin = new Label();
            ((System.ComponentModel.ISupportInitialize)numCantidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numAmount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numBatch).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPage).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(16, 18);
            label1.Name = "label1";
            label1.Size = new Size(99, 15);
            label1.TabIndex = 0;
            label1.Text = "Service Layer URL";
            // 
            // txtServiceLayerUrl
            // 
            txtServiceLayerUrl.Location = new Point(136, 15);
            txtServiceLayerUrl.Name = "txtServiceLayerUrl";
            txtServiceLayerUrl.Size = new Size(464, 23);
            txtServiceLayerUrl.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(16, 48);
            label2.Name = "label2";
            label2.Size = new Size(74, 15);
            label2.TabIndex = 0;
            label2.Text = "CompanyDB";
            // 
            // txtCompany
            // 
            txtCompany.Location = new Point(136, 45);
            txtCompany.Name = "txtCompany";
            txtCompany.Size = new Size(160, 23);
            txtCompany.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(316, 48);
            label3.Name = "label3";
            label3.Size = new Size(62, 15);
            label3.TabIndex = 0;
            label3.Text = "UserName";
            // 
            // txtUser
            // 
            txtUser.Location = new Point(388, 45);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(212, 23);
            txtUser.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(16, 78);
            label4.Name = "label4";
            label4.Size = new Size(57, 15);
            label4.TabIndex = 0;
            label4.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(136, 75);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '•';
            txtPassword.Size = new Size(160, 23);
            txtPassword.TabIndex = 4;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(16, 119);
            label5.Name = "label5";
            label5.Size = new Size(118, 15);
            label5.TabIndex = 0;
            label5.Text = "Cantidad de Códigos";
            // 
            // numCantidad
            // 
            numCantidad.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            numCantidad.Location = new Point(136, 114);
            numCantidad.Maximum = new decimal(new int[] { 2000000, 0, 0, 0 });
            numCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numCantidad.Name = "numCantidad";
            numCantidad.Size = new Size(160, 23);
            numCantidad.TabIndex = 5;
            numCantidad.Value = new decimal(new int[] { 500000, 0, 0, 0 });
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(316, 119);
            label6.Name = "label6";
            label6.Size = new Size(105, 15);
            label6.TabIndex = 0;
            label6.Text = "Fecha de caducida";
            // 
            // dtpValidTo
            // 
            dtpValidTo.CustomFormat = "yyyy-MM-dd";
            dtpValidTo.Format = DateTimePickerFormat.Custom;
            dtpValidTo.Location = new Point(459, 114);
            dtpValidTo.Name = "dtpValidTo";
            dtpValidTo.Size = new Size(142, 23);
            dtpValidTo.TabIndex = 6;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(16, 150);
            label7.Name = "label7";
            label7.Size = new Size(88, 15);
            label7.TabIndex = 0;
            label7.Text = "Valor (Amount)";
            // 
            // numAmount
            // 
            numAmount.DecimalPlaces = 2;
            numAmount.Location = new Point(136, 145);
            numAmount.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numAmount.Name = "numAmount";
            numAmount.Size = new Size(160, 23);
            numAmount.TabIndex = 7;
            numAmount.Value = new decimal(new int[] { 20, 0, 0, 0 });
            // 
            // btnStart
            // 
            btnStart.Location = new Point(19, 231);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(586, 34);
            btnStart.TabIndex = 10;
            btnStart.Text = "Generar e Insertar";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // progressBar
            // 
            progressBar.Location = new Point(19, 271);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(586, 23);
            progressBar.TabIndex = 11;
            // 
            // lblStatus
            // 
            lblStatus.Location = new Point(19, 297);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(277, 23);
            lblStatus.TabIndex = 12;
            lblStatus.Text = "Esperando...";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(16, 181);
            label8.Name = "label8";
            label8.Size = new Size(107, 15);
            label8.TabIndex = 0;
            label8.Text = "Batch Size ($batch)";
            // 
            // numBatch
            // 
            numBatch.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            numBatch.Location = new Point(136, 176);
            numBatch.Maximum = new decimal(new int[] { 2000, 0, 0, 0 });
            numBatch.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            numBatch.Name = "numBatch";
            numBatch.Size = new Size(160, 23);
            numBatch.TabIndex = 8;
            numBatch.Value = new decimal(new int[] { 500, 0, 0, 0 });
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(316, 181);
            label9.Name = "label9";
            label9.Size = new Size(99, 15);
            label9.TabIndex = 0;
            label9.Text = "Page Size (Query)";
            // 
            // numPage
            // 
            numPage.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            numPage.Location = new Point(459, 176);
            numPage.Maximum = new decimal(new int[] { 5000, 0, 0, 0 });
            numPage.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
            numPage.Name = "numPage";
            numPage.Size = new Size(142, 23);
            numPage.TabIndex = 9;
            numPage.Value = new decimal(new int[] { 2000, 0, 0, 0 });
            // 
            // dtpValidFrom
            // 
            dtpValidFrom.CustomFormat = "yyyy-MM-dd";
            dtpValidFrom.Format = DateTimePickerFormat.Custom;
            dtpValidFrom.Location = new Point(459, 86);
            dtpValidFrom.Name = "dtpValidFrom";
            dtpValidFrom.Size = new Size(142, 23);
            dtpValidFrom.TabIndex = 14;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(316, 91);
            label10.Name = "label10";
            label10.Size = new Size(102, 15);
            label10.TabIndex = 13;
            label10.Text = "Fecha de Vigencia";
            // 
            // txtGrupo
            // 
            txtGrupo.Location = new Point(459, 145);
            txtGrupo.Name = "txtGrupo";
            txtGrupo.Size = new Size(141, 23);
            txtGrupo.TabIndex = 16;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(320, 148);
            label11.Name = "label11";
            label11.Size = new Size(40, 15);
            label11.TabIndex = 15;
            label11.Text = "Grupo";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(316, 297);
            label12.Name = "label12";
            label12.Size = new Size(42, 15);
            label12.TabIndex = 17;
            label12.Text = "Inicio: ";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(316, 324);
            label13.Name = "label13";
            label13.Size = new Size(26, 15);
            label13.TabIndex = 18;
            label13.Text = "Fin:";
            // 
            // lblinicio
            // 
            lblinicio.AutoSize = true;
            lblinicio.Location = new Point(374, 296);
            lblinicio.Name = "lblinicio";
            lblinicio.Size = new Size(36, 15);
            lblinicio.TabIndex = 19;
            lblinicio.Text = "Inicio";
            // 
            // lblfin
            // 
            lblfin.AutoSize = true;
            lblfin.Location = new Point(374, 324);
            lblfin.Name = "lblfin";
            lblfin.Size = new Size(23, 15);
            lblfin.TabIndex = 20;
            lblfin.Text = "Fin";
            // 
            // MainForm
            // 
            ClientSize = new Size(616, 348);
            Controls.Add(lblfin);
            Controls.Add(lblinicio);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(txtGrupo);
            Controls.Add(label11);
            Controls.Add(dtpValidFrom);
            Controls.Add(label10);
            Controls.Add(numPage);
            Controls.Add(label9);
            Controls.Add(numBatch);
            Controls.Add(label8);
            Controls.Add(lblStatus);
            Controls.Add(progressBar);
            Controls.Add(btnStart);
            Controls.Add(numAmount);
            Controls.Add(label7);
            Controls.Add(dtpValidTo);
            Controls.Add(label6);
            Controls.Add(numCantidad);
            Controls.Add(label5);
            Controls.Add(txtPassword);
            Controls.Add(label4);
            Controls.Add(txtUser);
            Controls.Add(label3);
            Controls.Add(txtCompany);
            Controls.Add(label2);
            Controls.Add(txtServiceLayerUrl);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Generador QRs India";
            Load += MainForm_Load;
            ((System.ComponentModel.ISupportInitialize)numCantidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)numAmount).EndInit();
            ((System.ComponentModel.ISupportInitialize)numBatch).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPage).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtServiceLayerUrl;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtCompany;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown numCantidad;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DateTimePicker dtpValidTo;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown numAmount;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown numBatch;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.NumericUpDown numPage;
        private System.Windows.Forms.DateTimePicker dtpValidFrom;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtGrupo;
        private System.Windows.Forms.Label label11;
        private Label label12;
        private Label label13;
        private Label lblinicio;
        private Label lblfin;
    }
}