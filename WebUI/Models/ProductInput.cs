using System.ComponentModel.DataAnnotations;

namespace Omu.StoreAwesome.WebUI.Models
{
    public class ProductInput
    {
        public int? Id { get; set; }

        public bool IsActive { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public decimal Price { get; set; }

        public string Description { get; set; }

        public int Priority { get; set; }
    }
}