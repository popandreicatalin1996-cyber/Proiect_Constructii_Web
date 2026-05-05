using System.Text.Json;

namespace Proiect_Devize_Web.Services
{
    public class ViesService
    {
        private readonly HttpClient _httpClient;

        // 1. Conectare HTTP Client
        public ViesService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // 2. Verificare cod TVA prin API-ul european VIES
        public async Task<ViesResult> CheckVATAsync(string countryCode, string vatNumber)
        {
            try
            {
                // 3. Construim URL-ul pentru API
                var url = $"https://ec.europa.eu/taxation_customs/vies/rest-api/ms/{countryCode}/vat/{vatNumber}";

                var response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    return new ViesResult { IsValid = false, ErrorMessage = "Serviciul VIES nu este disponibil momentan." };
                }

                // 4. Citim răspunsul JSON
                var json = await response.Content.ReadAsStringAsync();
                var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                // 5. Extragem datele din răspuns
                bool isValid = root.TryGetProperty("isValid", out var validProp) && validProp.GetBoolean();
                string name = root.TryGetProperty("name", out var nameProp) ? nameProp.GetString() ?? "" : "";
                string address = root.TryGetProperty("address", out var addrProp) ? addrProp.GetString() ?? "" : "";

                return new ViesResult
                {
                    IsValid = isValid,
                    CompanyName = name,
                    CompanyAddress = address,
                    ErrorMessage = isValid ? "" : "Codul TVA nu este valid sau nu este activ."
                };
            }
            catch (Exception)
            {
                return new ViesResult { IsValid = false, ErrorMessage = "Eroare la conectarea cu serviciul VIES." };
            }
        }
    }

    // 6. Clasa care stochează rezultatul verificării
    public class ViesResult
    {
        public bool IsValid { get; set; }
        public string CompanyName { get; set; } = "";
        public string CompanyAddress { get; set; } = "";
        public string ErrorMessage { get; set; } = "";
    }
}