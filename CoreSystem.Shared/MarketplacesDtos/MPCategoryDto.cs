using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.Shared.DTOs
{
    public class MPCategoryDto
    {
        public string Name { get; set; } = string.Empty;
        public MPCategoryDto? UpperCategory { get; set; } = null;
    }
}
