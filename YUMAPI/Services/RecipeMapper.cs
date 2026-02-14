using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YUMAPI.Models;

namespace YUMAPI.Services
{
    public static class RecipeMapper
    {
        public static MealListItem ToListItem(MealDto dto) => new()
        {
            Id = dto.idMeal ?? "",
            Title = dto.strMeal ?? "",
            Category = dto.strCategory,
            Thumb = dto.strMealThumb
        };

        public static RecipeDetail ToDetail(MealDto dto)
        {
            var detail = new RecipeDetail
            {
                Id = dto.idMeal ?? "",
                Title = dto.strMeal ?? "",
                Category = dto.strCategory,
                Area = dto.strArea,
                ImageUrl = dto.strMealThumb,
                Instructions = dto.strInstructions ?? ""
            };

            foreach (var line in ExtractIngredients(dto))
                detail.Ingredients.Add(line);

            return detail;
        }

        private static IEnumerable<string> ExtractIngredients(MealDto dto)
        {
            // Reflect strIngredient1..20 + strMeasure1..20
            var t = dto.GetType();

            for (int i = 1; i <= 20; i++)
            {
                var ing = (string?)t.GetProperty($"strIngredient{i}")?.GetValue(dto);
                var meas = (string?)t.GetProperty($"strMeasure{i}")?.GetValue(dto);

                if (string.IsNullOrWhiteSpace(ing)) continue;

                var m = string.IsNullOrWhiteSpace(meas) ? "" : meas.Trim();
                var line = string.IsNullOrWhiteSpace(m) ? ing.Trim() : $"{m} {ing.Trim()}";
                yield return line;
            }
        }
    }
}
