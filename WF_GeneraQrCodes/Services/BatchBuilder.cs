using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.Json;
using SAP.QrCodes.WinForms.Models;

namespace SAP.QrCodes.WinForms.Services
{
    public static class BatchBuilder
    {
        /// <summary>
        /// Construye el cuerpo multipart/mixed para $batch y devuelve el body.
        /// boundaryBatch se retorna por out para que el llamador lo use en el header Content-Type.
        /// Usa CRLF (\r\n) explícitos para cumplir con OData/SAP Service Layer.
        /// </summary>
        public static string Build(string baseUrl, List<QrDraft> items, out string boundaryBatch)
        {
            boundaryBatch = "batch_" + Guid.NewGuid().ToString("N");
            string boundaryChange = "changeset_" + Guid.NewGuid().ToString("N");

            var sb = new StringBuilder();
            string crlf = "\r\n";

            // Inicio del batch
            sb.Append($"--{boundaryBatch}").Append(crlf);
            sb.Append($"Content-Type: multipart/mixed; boundary={boundaryChange}").Append(crlf);
            sb.Append(crlf);

            var options = new JsonSerializerOptions { PropertyNamingPolicy = null };

            foreach (var item in items)
            {
                // Serializar con nombres tal cual
                var dto = new
                {
                    Code = item.Code,
                    Name = item.Name,
                    U_ValidFrom = item.U_ValidFrom,
                    U_ValidTo = item.U_ValidTo,
                    U_Printed = item.U_Printed,
                    U_Amount = item.U_Amount,
                    U_ShortCode = item.U_ShortCode,
                    U_Status = item.U_Status,
                    U_DocEntry = item.U_DocEntry
                };

                string json = JsonSerializer.Serialize(dto, options);

                sb.Append($"--{boundaryChange}").Append(crlf);
                sb.Append("Content-Type: application/http; msgtype=request").Append(crlf);
                sb.Append("Content-Transfer-Encoding: binary").Append(crlf);
                sb.Append(crlf);

                // RUTA RELATIVA dentro del changeset (IMPORTANTE)
                sb.Append("POST QrCodes HTTP/1.1").Append(crlf);
                sb.Append("Content-Type: application/json; charset=utf-8").Append(crlf);
                sb.Append(crlf);

                sb.Append(json).Append(crlf);
            }

            // Cierre del changeset y cierre del batch
            sb.Append($"--{boundaryChange}--").Append(crlf).Append(crlf);
            sb.Append($"--{boundaryBatch}--").Append(crlf);

            return sb.ToString();
        }
    }
}
