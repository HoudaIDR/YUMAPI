using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YUMAPI.Models
{
    // Modèle représentant la réponse JSON complète retournée par l'API TheMealDB
    // pour les endpoints search.php et lookup.php
    public sealed class MealSearchResponse
    {
        // Liste des recettes trouvées
        // Peut être null si aucune recette ne correspond à la recherche
        public List<MealDto>? meals { get; set; }
    }
}
