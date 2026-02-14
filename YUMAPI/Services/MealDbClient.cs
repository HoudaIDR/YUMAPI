using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using YUMAPI.Models;

namespace YUMAPI.Services
{
    public sealed class MealDbClient
    {
        private readonly HttpClient _http;

        public MealDbClient()
        {
            _http = new HttpClient
            {
                BaseAddress = new Uri("https://www.themealdb.com/api/json/v1/1/")
            };
        }

        public async Task<List<MealDto>> SearchByNameAsync(string query)
        {
            var json = await _http.GetStringAsync($"search.php?s={Uri.EscapeDataString(query)}");
            var resp = JsonConvert.DeserializeObject<MealSearchResponse>(json);
            return resp?.meals ?? new List<MealDto>();
        }

        public async Task<MealDto?> LookupByIdAsync(string id)
        {
            var json = await _http.GetStringAsync($"lookup.php?i={Uri.EscapeDataString(id)}");
            var resp = JsonConvert.DeserializeObject<MealSearchResponse>(json);
            return resp?.meals?.FirstOrDefault();
        }
    }
}
