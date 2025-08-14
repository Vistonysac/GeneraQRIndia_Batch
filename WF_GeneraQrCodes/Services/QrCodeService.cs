using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SAP.QrCodes.WinForms.Models;
using System.Globalization;

namespace SAP.QrCodes.WinForms.Services
{
    public class QrCodeService
    {
        private readonly string _baseUrl, _company, _user, _password;
        private readonly int _batchSize, _pageSize;

        public QrCodeService(string baseUrl, string company, string user, string password, int batchSize, int pageSize)
        {
            _baseUrl = baseUrl;
            _company = company;
            _user = user;
            _password = password;
            _batchSize = batchSize;
            _pageSize = pageSize;
        }

        public async Task RunAsync(int cantidad, string Grupo, DateTime validFrom, DateTime validTo, decimal amount, IProgress<(int done, int total, string phase)> progress)
        {
            void ReportSafe(int done, int total, string phase)
            {
                if (total <= 0) total = 1;
                if (done < 0) done = 0;
                if (done > total) done = total;
                progress?.Report((done, total, phase));
            }

            ReportSafe(0, cantidad, "Conectando...");

            using var sl = new ServiceLayerClient(_baseUrl);
            var login = await sl.LoginAsync(_company, _user, _password);
            if (!login.Success) throw new Exception("Login falló: " + login.ErrorMessage);

            ReportSafe(0, cantidad, "Leyendo existentes...");
            var existentes = await sl.LoadExistingAsync(_pageSize, progress);

            // Generar nuevos códigos
            ReportSafe(0, cantidad, "Generando...");
            var nuevos = new List<QrDraft>(capacity: cantidad);
            while (nuevos.Count < cantidad)
            {
                string fullCode = Guid.NewGuid().ToString().ToUpperInvariant();
                var parts = fullCode.Split('-');
                string shortCode = $"{parts[1]}-{parts[2]}-{parts[3]}";
                if (existentes.Codes.Contains(fullCode) || existentes.ShortCodes.Contains(shortCode)) continue;

                nuevos.Add(new QrDraft
                {
                    Code = fullCode,
                    Name = (existentes.Codes.Count + nuevos.Count + 1).ToString(),
                    U_ValidFrom = validFrom.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture),
                    U_ValidTo = validTo.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture),
                    U_Printed = "N",
                    U_Amount = amount,
                    U_ShortCode = shortCode,
                    U_Status = "Pending",
                    U_DocEntry = Grupo
                });
            }

            // Insertar en lotes
            int total = nuevos.Count, done = 0;
            for (int i = 0; i < total; i += _batchSize)
            {
                var lote = nuevos.Skip(i).Take(_batchSize).ToList();
                string boundary;
                var body = BatchBuilder.Build(_baseUrl, lote, out boundary);

                ReportSafe(done, total, "Insertando...");
                await sl.SendBatchAsync(body, boundary);
                done += lote.Count;
                ReportSafe(done, total, "Insertando...");
            }
        }


    }
}
