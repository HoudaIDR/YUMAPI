using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace YUMAPI.Services
{
    public sealed class TranslationClient
    {
        private readonly HttpClient _http = new();

        public async Task<string> TranslateAsync(string text, string from, string to)
        {
            if (string.IsNullOrWhiteSpace(text) || from == to) return text;

            var url =
                $"https://api.mymemory.translated.net/get?q={Uri.EscapeDataString(text)}&langpair={from}|{to}";

            var json = await _http.GetStringAsync(url);
            var jo = JObject.Parse(json);

            var translated = jo["responseData"]?["translatedText"]?.ToString();
            return string.IsNullOrWhiteSpace(translated) ? text : translated!;
        }
    }
}
