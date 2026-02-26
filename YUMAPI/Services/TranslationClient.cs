using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace YUMAPI.Services
{
    // Client responsable des appels à l'API de traduction (MyMemory)
    public sealed class TranslationClient
    {
        // Instance HttpClient utilisée pour effectuer les requêtes HTTP
        // Réutilisée pour éviter de recréer une connexion à chaque appel
        private readonly HttpClient _http = new();

        // Méthode asynchrone permettant de traduire un texte
        // text : texte à traduire
        // from : langue source (ex: "en")
        // to   : langue cible (ex: "fr")
        public async Task<string> TranslateAsync(string text, string from, string to)
        {
            // Si le texte est vide/null OU si la langue source et cible sont identiques,
            // on retourne directement le texte original (pas besoin d'appel API)
            if (string.IsNullOrWhiteSpace(text) || from == to)
                return text;

            // Construction de l'URL pour l'API MyMemory
            // Uri.EscapeDataString permet d’encoder correctement le texte pour une URL
            var url =
                $"https://api.mymemory.translated.net/get?q={Uri.EscapeDataString(text)}&langpair={from}|{to}";

            // Appel HTTP GET pour récupérer la réponse JSON
            var json = await _http.GetStringAsync(url);

            // Parsing du JSON avec Newtonsoft.Json (JObject)
            var jo = JObject.Parse(json);

            // Extraction du texte traduit depuis la structure JSON :
            // responseData.translatedText
            var translated = jo["responseData"]?["translatedText"]?.ToString();

            // Si la traduction est vide/null → retourne le texte original
            // Sinon retourne le texte traduit
            return string.IsNullOrWhiteSpace(translated) ? text : translated!;
        }
    }
}
