using System.ComponentModel.DataAnnotations;

namespace CharhemWeb.Models
{
    public class Product
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string Ingredients { get; set; } = string.Empty;
        public string Size { get; set; } = "50cl"; // Match bottle sizes
        public bool IsAvailable { get; set; } = true;
    }
}