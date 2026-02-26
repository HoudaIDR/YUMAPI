using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YUMAPI.Models;

namespace YUMAPI.Services
{
    // Classe utilitaire statique responsable du mapping
    // entre les DTO provenant de l'API et les modèles utilisés par l'UI
    public static class RecipeMapper
    {
        // Convertit un MealDto (objet API) en MealListItem (objet simplifié pour la liste)
        public static MealListItem ToListItem(MealDto dto) => new()
        {
            // Sécurise les valeurs null avec ""
            Id = dto.idMeal ?? "",
            Title = dto.strMeal ?? "",
            Category = dto.strCategory,
            Thumb = dto.strMealThumb
        };

        // Convertit un MealDto en RecipeDetail (modèle complet pour affichage détaillé)
        public static RecipeDetail ToDetail(MealDto dto)
        {
            var detail = new RecipeDetail
            {
                // Mapping direct des propriétés principales
                Id = dto.idMeal ?? "",
                Title = dto.strMeal ?? "",
                Category = dto.strCategory,
                Area = dto.strArea,
                ImageUrl = dto.strMealThumb,
                Instructions = dto.strInstructions ?? ""
            };

            // Extraction et ajout des ingrédients formatés
            foreach (var line in ExtractIngredients(dto))
                detail.Ingredients.Add(line);

            return detail;
        }

        // Méthode privée qui extrait dynamiquement les ingrédients et mesures
        // depuis les propriétés strIngredient1..20 et strMeasure1..20
        private static IEnumerable<string> ExtractIngredients(MealDto dto)
        {
            // Récupère le type de l'objet pour utiliser la réflexion (reflection)
            var t = dto.GetType();

            // L'API TheMealDB fournit jusqu'à 20 ingrédients
            for (int i = 1; i <= 20; i++)
            {
                // Accède dynamiquement aux propriétés via reflection
                var ing = (string?)t.GetProperty($"strIngredient{i}")?.GetValue(dto);
                var meas = (string?)t.GetProperty($"strMeasure{i}")?.GetValue(dto);

                // Ignore si l'ingrédient est vide/null
                if (string.IsNullOrWhiteSpace(ing)) continue;

                // Nettoyage de la mesure
                var m = string.IsNullOrWhiteSpace(meas) ? "" : meas.Trim();

                // Format final :
                // - "ingredient" si pas de mesure
                // - "measure ingredient" sinon
                var line = string.IsNullOrWhiteSpace(m)
                    ? ing.Trim()
                    : $"{m} {ing.Trim()}";

                // Retourne la ligne générée (yield pour itération progressive)
                yield return line;
            }
        }
    }
}
