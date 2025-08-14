using System;
using System.Collections.Generic;

namespace SAP.QrCodes.WinForms.Models
{
    public class QrDraft
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string U_ValidFrom { get; set; }
        public string U_ValidTo { get; set; }
        public string U_Printed { get; set; }
        public decimal U_Amount { get; set; }
        public string U_ShortCode { get; set; }
        public string U_Status { get; set; }
        public string U_DocEntry { get; set; } // tu campo extra
    }

    public class ExistingCodes
    {
        public ExistingCodes()
        {
            Codes = new List<string>();
            ShortCodes = new List<string>();
        }
        public List<string> Codes { get; set; }
        public List<string> ShortCodes { get; set; }
    }

    public class LoginResult
    {
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }
        public string SessionId { get; set; }
        public string RouteId { get; set; }
    }
}
