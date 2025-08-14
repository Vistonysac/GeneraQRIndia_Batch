using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Net;


namespace SAP.QrCodes.WinForms
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {

            // Bypass SSL para certificados autofirmados (solo desarrollo)
            ServicePointManager.ServerCertificateValidationCallback +=
                (sender, cert, chain, sslPolicyErrors) => true;

            ServicePointManager.SecurityProtocol =
          SecurityProtocolType.Tls12 |
          SecurityProtocolType.Tls13;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Crear el contenedor de inyección de dependencias
            var host = Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    // Configurar IConfiguration desde appsettings.json (opcional)
                    var configuration = new ConfigurationBuilder()
                        .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                        .Build();
                    services.AddSingleton<IConfiguration>(configuration);

                    // Agregar IMemoryCache
                    services.AddMemoryCache();

                    // Registrar formularios en el contenedor de servicios
                    services.AddSingleton<MainForm>();  // Se abre primero

                })
                .Build(); // <- IMPORTANTE: Llamar a Build() directamente aquí

            // To customize application configuration such as set high DPI settings or default font,
            //Application.EnableVisualStyles();
            //Application.SetCompatibleTextRenderingDefault(false);
            //ApplicationConfiguration.Initialize();


            var loginForm = host.Services.GetRequiredService<MainForm>();
            Application.Run(loginForm);



            //frmRindeGasto_Con form = new frmRindeGasto_Con();
            //form.ShowDialog();


        }
    }
}