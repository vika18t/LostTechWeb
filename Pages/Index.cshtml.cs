using LostTechWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LostTechWeb.Pages
{
    public class IndexModel : PageModel
    {
        public List<Equipment> Items { get; set; } = new();
        public string Error { get; set; } = "";
        public async Task OnGetAsync()
        {
            try
            {
                var r = await ApiClient.Client.GetFromJsonAsync<
                    ApiResponse<List<Equipment>>>(
                        "api/equipment/");
                Items = r?.Data ?? new();
            }
            catch (Exception ex) { Error = ex.Message; }
        }

    }
}
