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
    // Client responsable des appels à l'API TheMealDB
    public sealed class MealDbClient
    {
        // Instance HttpClient utilisée pour effectuer les requêtes HTTP
        private readonly HttpClient _http;

        // Constructeur : initialise HttpClient avec l'adresse de base de l'API
        public MealDbClient()
        {
            _http = new HttpClient
            {
                // Base URL de l'API TheMealDB
                BaseAddress = new Uri("https://www.themealdb.com/api/json/v1/1/")
            };
        }

        // Recherche des recettes par nom
        // Retourne une liste de MealDto correspondant à la requête
        public async Task<List<MealDto>> SearchByNameAsync(string query)
        {
            // Appel GET vers search.php avec paramètre s (search)
            // Uri.EscapeDataString sécurise la requête pour l'URL
            var json = await _http.GetStringAsync($"search.php?s={Uri.EscapeDataString(query)}");

            // Désérialisation du JSON en objet MealSearchResponse
            var resp = JsonConvert.DeserializeObject<MealSearchResponse>(json);

            // Si aucune recette trouvée → retourne une liste vide (évite null)
            return resp?.meals ?? new List<MealDto>();
        }

        // Recherche d'une recette par son identifiant unique
        public async Task<MealDto?> LookupByIdAsync(string id)
        {
            // Appel GET vers lookup.php avec paramètre i (id)
            var json = await _http.GetStringAsync($"lookup.php?i={Uri.EscapeDataString(id)}");

            // Désérialisation de la réponse JSON
            var resp = JsonConvert.DeserializeObject<MealSearchResponse>(json);

            // Retourne la première recette trouvée (ou null si aucune)
            return resp?.meals?.FirstOrDefault();
        }
    }
}
