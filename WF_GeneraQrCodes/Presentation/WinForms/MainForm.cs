using System;
using System.Configuration;
using System.Threading.Tasks;
using System.Windows.Forms;
using SAP.QrCodes.WinForms.Services;



namespace SAP.QrCodes.WinForms
{
    public partial class MainForm : Form
    {
        private  Services.QrCodeService _service;

        public MainForm()
        {
            InitializeComponent();
            txtServiceLayerUrl.Text = ConfigurationManager.AppSettings["ServiceLayerUrl"];
            txtCompany.Text = ConfigurationManager.AppSettings["CompanyDB"];
            txtUser.Text = ConfigurationManager.AppSettings["UserName"];
            txtPassword.Text = ConfigurationManager.AppSettings["Password"];
            numBatch.Value = decimal.Parse(ConfigurationManager.AppSettings["BatchSize"]);
            numPage.Value = decimal.Parse(ConfigurationManager.AppSettings["PageSize"]);
            dtpValidTo.Value = DateTime.UtcNow.Date.AddYears(2);
            dtpValidFrom.Value = DateTime.UtcNow.Date; // inicializo el campo fecha desde
            txtGrupo.Text = string.Empty; // inicializar grupo vacío por defecto
        }

        private async void btnStart_Click(object sender, EventArgs e)
        {
            ToggleUI(false);
            progressBar.Value = 0;
            lblStatus.Text = "Conectando...";
            lblinicio.Text = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss:FFF");

            try
            {
                _service = new Services.QrCodeService(
                    txtServiceLayerUrl.Text.Trim(),
                    txtCompany.Text.Trim(),
                    txtUser.Text.Trim(),
                    txtPassword.Text,
                    (int)numBatch.Value,
                    (int)numPage.Value
                );

                int total = (int)numCantidad.Value;
                DateTime validTo = dtpValidTo.Value.Date;
                DateTime validfrom = dtpValidFrom.Value.Date;
                string Grupo = txtGrupo.Text?.Trim() ?? string.Empty;
                decimal amount = numAmount.Value;

                var progress = new Progress<(int done, int total, string phase)>(p =>
                {
                    // Evitar valores inválidos
                    int doneSafe = p.done < 0 ? 0 : p.done;
                    int totalSafe = p.total <= 0 ? 1 : p.total;

                    // Calcular porcentaje
                    int percent = (int)((doneSafe * 100.0) / totalSafe);

                    // Asegurar que esté dentro del rango permitido
                    if (percent < progressBar.Minimum) percent = progressBar.Minimum;
                    if (percent > progressBar.Maximum) percent = progressBar.Maximum;

                    progressBar.Value = percent;
                    lblStatus.Text = $"{p.phase}  {doneSafe}/{p.total}";
                });


                await _service.RunAsync(total, Grupo, validfrom, validTo, amount, progress);

                lblStatus.Text = "¡Proceso terminado!";
                lblfin.Text = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss:FFF");

            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Error";
            }
            finally
            {
                ToggleUI(true);
            }
        }


        private void ToggleUI(bool enabled)
        {
            btnStart.Enabled = enabled;
            txtServiceLayerUrl.Enabled = enabled;
            txtCompany.Enabled = enabled;
            txtUser.Enabled = enabled;
            txtPassword.Enabled = enabled;
            numCantidad.Enabled = enabled;
            dtpValidTo.Enabled = enabled;
            dtpValidFrom.Enabled = enabled;
            txtGrupo.Enabled = enabled;
            numAmount.Enabled = enabled;
            numBatch.Enabled = enabled;
            numPage.Enabled = enabled;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
}
