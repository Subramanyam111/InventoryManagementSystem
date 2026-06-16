using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.Text.Json.Serialization;

namespace InventoryManagementSystem1.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required]
        [StringLength(100)]
        public string CategoryName { get; set; } = string.Empty;

        // Navigation Property
        [ValidateNever]
        [JsonIgnore]
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
