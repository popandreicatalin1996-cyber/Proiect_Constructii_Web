using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace Proiect_Devize_Web.Pages
{
    public class ViesCheckModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public ViesCheckModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        public async Task<IActionResult> OnGetAsync(string countryCode, string vatNumber)
        {
            try
            {
                var url = $"https://ec.europa.eu/taxation_customs/vies/rest-api/ms/{countryCode}/vat/{vatNumber}";
                var response = await _httpClient.GetAsync(url);
                var json = await response.Content.ReadAsStringAsync();
                var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                bool isValid = root.TryGetProperty("isValid", out var validProp) && validProp.GetBoolean();
                string name = root.TryGetProperty("name", out var nameProp) ? nameProp.GetString() ?? "" : "";
                string address = root.TryGetProperty("address", out var addrProp) ? addrProp.GetString() ?? "" : "";

                return new JsonResult(new
                {
                    isValid = isValid,
                    companyName = name,
                    companyAddress = address
                });
            }
            catch (Exception ex)
            {
                return new JsonResult(new
                {
                    isValid = false,
                    companyName = "",
                    companyAddress = "",
                    error = ex.Message
                });
            }
        }
    }
}