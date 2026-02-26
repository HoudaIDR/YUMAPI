using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YUMAPI.Models
{
    // Modèle représentant une recette simplifiée pour affichage dans une liste
    public sealed class MealListItem
    {
        // Identifiant unique de la recette (fourni par l'API)
        public string Id { get; set; } = "";

        // Nom de la recette
        public string Title { get; set; } = "";

        // Catégorie de la recette (ex: Dessert, Seafood, etc.)
        public string? Category { get; set; }

        // URL de la miniature (image affichée dans la liste)
        public string? Thumb { get; set; }
    }

    // Modèle représentant le détail complet d'une recette
    public sealed class RecipeDetail
    {
        // Identifiant unique de la recette
        public string Id { get; set; } = "";

        // Nom de la recette
        public string Title { get; set; } = "";

        // Catégorie de la recette
        public string? Category { get; set; }

        // Origine géographique de la recette (ex: Italian, Mexican, etc.)
        public string? Area { get; set; }

        // URL de l'image principale
        public string? ImageUrl { get; set; }

        // Liste des ingrédients formatés (quantité + nom)
        // ObservableCollection permet la mise à jour automatique de l'UI si modifiée
        public ObservableCollection<string> Ingredients { get; set; } = new();

        // Instructions de préparation de la recette
        public string Instructions { get; set; } = "";
    }
}

