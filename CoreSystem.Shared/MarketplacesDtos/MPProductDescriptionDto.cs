using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.Shared.DTOs
{
    public class MPProductDescriptionDto
    {
        public string ShortDescription { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public MPProductDTO ProductDTO { get; set; } 
        public MPLanguageDto LanguageDto { get; set; } 
    }
}
