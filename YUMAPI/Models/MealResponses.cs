using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YUMAPI.Models
{
    public sealed class MealSearchResponse
    {
        public List<MealDto>? meals { get; set; }
    }
}
