using Microsoft.AspNetCore.Mvc.Rendering;
using mvc_2.Models;
using System.ComponentModel.DataAnnotations;
namespace mvc_2.Models.ViewModels.ProductsViewModels
{
    public class ProductAddViewModel
    {
        [Required(ErrorMessage = "Product name is required")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Category is required")]
        public Category? Category { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Range(0, double.MaxValue, ErrorMessage = "Price must be a positive number")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Stock quantity is required")]
        [Range(0, int.MaxValue, ErrorMessage = "Stock quantity must be a non-negative number")]
        public int StockQuantity { get; set; }

        [Display(Name = "Is Available?")]
        public bool IsAvailable { get; set; }

        [Required(ErrorMessage = "Supplier is required")]
        [Display(Name = "Supplier")]
        public int SupplierId { get; set; }

        public List<SelectListItem> SupplierList { get; set; }

        public string PageTitle { get; set; }
    }


}

