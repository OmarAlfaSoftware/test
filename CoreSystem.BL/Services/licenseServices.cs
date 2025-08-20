using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace CoreSystem.BL.Services
{
    public class licenseServices
    {
        private static string keyWawiHost;
        private static string emailWawiHost;

        // Call this once at app startup
        public static void LoadConfiguration(IConfiguration config)
        {
            keyWawiHost = config["WawiHost:LicenseKey"] != null ? config["WawiHost:LicenseKey"] : string.Empty;
            emailWawiHost = config["WawiHost:Email"] !=null  ? config["WawiHost:Email"] : string.Empty;
        }

        //Prüfe nach, ob der Produktkey Gültig ist
        public static bool pruefeProductKey(string licensekey, string email)
        {
            try
            {
                using WebClient webclient = new WebClient();
                const string domain_url = "https://wawihost.com/modules/servers/licensing/check_license";

                webclient.Headers.Add(HttpRequestHeader.UserAgent, "TecSeeClient/1.0");

                string sentKey = string.IsNullOrWhiteSpace(keyWawiHost) ? licensekey.Trim() : keyWawiHost.Trim();
                string sentEmail = string.IsNullOrWhiteSpace(emailWawiHost) ? email.Trim() : emailWawiHost.Trim();

                //MessageBox.Show($"🔑 Sending license key: {sentKey}");
                //MessageBox.Show($"📧 Sending email: {sentEmail}");


                NameValueCollection uebertragung = new NameValueCollection
                {
                    { "licensekey", sentKey },
                    { "email", sentEmail }
                };

                byte[] empfangeneDaten = webclient.UploadValues(domain_url, uebertragung);
                string rawResponse = Encoding.UTF8.GetString(empfangeneDaten);
                //MessageBox.Show("🧾 Raw Response: " + rawResponse);

                // Extract license status from broken HTML/XML
                string licenseStatus = null;
                int start = rawResponse.IndexOf("<license>");
                int end = rawResponse.IndexOf("</license>");
                if (start != -1 && end != -1 && end > start)
                {
                    licenseStatus = rawResponse.Substring(start + 9, end - start - 9).Trim();
                    //MessageBox.Show($"🔍 Extracted license status: {licenseStatus}");
                }

                if (licenseStatus != null && licenseStatus.Equals("Valid", StringComparison.OrdinalIgnoreCase) && (
                    (sentKey.Contains("ADL-") || licensekey.Contains("ADL-")) ||
                    (sentKey.Contains("ADLM-") || licensekey.Contains("ADLM-"))
                    ))
                {
                    return true;
                }

                //MessageBox.Show("❌ License is not valid");
                return false;
            }
            catch (Exception ex)
            {
                //MessageBox.Show("⚠️ License check failed: " + ex.Message);
                return false;
            }

        }

        }
}
