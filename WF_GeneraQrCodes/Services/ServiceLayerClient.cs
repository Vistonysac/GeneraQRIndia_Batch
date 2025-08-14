using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SAP.QrCodes.WinForms.Services
{
    public class ServiceLayerClient : IDisposable
    {
        private readonly HttpClient _http;
        private readonly CookieContainer _cookies;

        /// <summary>
        /// baseUrl puede venir como "https://ecs-sls-vistony:50000" o con "/b1s/v1".
        /// La clase normaliza para dejar BaseAddress en ".../b1s/v1/".
        /// </summary>
        public ServiceLayerClient(string baseUrl)
        {
            if (string.IsNullOrWhiteSpace(baseUrl)) throw new ArgumentNullException(nameof(baseUrl));
            var normalized = baseUrl.TrimEnd('/');

            // asegurar que BaseAddress termina en /b1s/v1/
            string baseAddressStr = normalized.EndsWith("/b1s/v1", StringComparison.OrdinalIgnoreCase)
                ? normalized + "/"
                : normalized + "/b1s/v1/";

            _cookies = new CookieContainer();
            var handler = new HttpClientHandler
            {
                CookieContainer = _cookies,
                ServerCertificateCustomValidationCallback = (sender, cert, chain, errors) => true // dev only
            };

            _http = new HttpClient(handler)
            {
                BaseAddress = new Uri(baseAddressStr),
                Timeout = TimeSpan.FromMinutes(5)
            };
        }

        public async Task<SAP.QrCodes.WinForms.Models.LoginResult> LoginAsync(string companyDb, string user, string password)
        {
            var body = new { CompanyDB = companyDb, UserName = user, Password = password };
            var options = new JsonSerializerOptions { PropertyNamingPolicy = null };
            string json = JsonSerializer.Serialize(body, options);

            var resp = await _http.PostAsync("Login", new StringContent(json, Encoding.UTF8, "application/json"));
            var txt = await resp.Content.ReadAsStringAsync();

            if (!resp.IsSuccessStatusCode)
                return new SAP.QrCodes.WinForms.Models.LoginResult { Success = false, ErrorMessage = $"HTTP {(int)resp.StatusCode}: {txt}" };

            // Intentar leer SessionId/RouteId del body (si se incluyen)
            string sid = null, rid = null;
            try
            {
                var dict = JsonSerializer.Deserialize<Dictionary<string, object>>(txt);
                object s = null;
                object r = null;
                dict?.TryGetValue("SessionId", out  s);
                dict?.TryGetValue("RouteId", out  r);
                sid = s?.ToString();
                rid = r?.ToString();
            }
            catch { }

            // Cookies B1SESSION/ROUTEID estarán en CookieContainer automáticamente
            return new SAP.QrCodes.WinForms.Models.LoginResult { Success = true, SessionId = sid, RouteId = rid };
        }

        public async Task<SAP.QrCodes.WinForms.Models.ExistingCodes> LoadExistingAsync(int pageSize, IProgress<(int done, int total, string phase)> progress = null)
        {
            var result = new SAP.QrCodes.WinForms.Models.ExistingCodes();
            int skip = 0, total = 0;

            while (true)
            {
                string url = $"QrCodes?$select=Code,U_ShortCode&$orderby=Code&$top={pageSize}&$skip={skip}";
                var resp = await _http.GetAsync(url);
                var txt = await resp.Content.ReadAsStringAsync();

                if (!resp.IsSuccessStatusCode)
                    throw new Exception("Error al leer QrCodes existentes: " + txt);

                var doc = JsonSerializer.Deserialize<Dictionary<string, System.Text.Json.JsonElement>>(txt);
                if (!doc.TryGetValue("value", out var valueList) || valueList.ValueKind != System.Text.Json.JsonValueKind.Array) break;

                int count = 0;
                foreach (var row in valueList.EnumerateArray())
                {
                    if (row.TryGetProperty("Code", out var codeProp)) result.Codes.Add(codeProp.GetString()?.ToUpperInvariant() ?? "");
                    if (row.TryGetProperty("U_ShortCode", out var scProp)) result.ShortCodes.Add(scProp.GetString()?.ToUpperInvariant() ?? "");
                    count++; total++;
                }

                progress?.Report((total, -1, "Leyendo existentes..."));
                if (count < pageSize) break;
                skip += pageSize;
            }

            return result;
        }

        public async Task SendBatchAsync(string batchBody, string boundaryBatch)
        {
            // Usar ByteArrayContent y TryAddWithoutValidation para evitar que .NET cambie el header
            var bytes = Encoding.UTF8.GetBytes(batchBody);
            using var content = new ByteArrayContent(bytes);
            // Add header exactly as Service Layer expects (no extra quotes)
            content.Headers.TryAddWithoutValidation("Content-Type", $"multipart/mixed; boundary={boundaryBatch}");

            var req = new HttpRequestMessage(HttpMethod.Post, "$batch")
            {
                Content = content
            };

            // OData preference opcional
            req.Headers.TryAddWithoutValidation("Prefer", "odata.maxpagesize=0");

            // Ejecutar y leer respuesta completa
            var resp = await _http.SendAsync(req, HttpCompletionOption.ResponseContentRead);
            var respText = await resp.Content.ReadAsStringAsync();

            if (!resp.IsSuccessStatusCode)
            {
                throw new Exception($"Error en $batch HTTP {(int)resp.StatusCode}: {respText}");
            }
        }

        public void Dispose() => _http?.Dispose();
    }
}
