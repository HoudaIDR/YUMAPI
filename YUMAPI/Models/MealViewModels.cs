using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YUMAPI.Models
{
    public sealed class MealListItem
    {
        public string Id { get; set; } = "";
        public string Title { get; set; } = "";
        public string? Category { get; set; }
        public string? Thumb { get; set; }
    }

    public sealed class RecipeDetail
    {
        public string Id { get; set; } = "";
        public string Title { get; set; } = "";
        public string? Category { get; set; }
        public string? Area { get; set; }
        public string? ImageUrl { get; set; }

        public ObservableCollection<string> Ingredients { get; set; } = new();
        public string Instructions { get; set; } = "";
    }
}

