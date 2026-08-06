using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace mvc_2.Models.ViewModels.ProductsViewModels
{
	public class ProductEditViewModel
	{
		[ValidateNever]
		public int Id { get; set; }

		[Required(ErrorMessage = "Name is required")]
		public string Name { get; set; }

		[Range(0.01, 10000, ErrorMessage = "Price must be between 0.01 and 10000")]
		public decimal Price { get; set; }

		[Range(0, int.MaxValue, ErrorMessage = "Stock Quantity must be 0 or more")]
		public int StockQuantity { get; set; }

		[Required(ErrorMessage = "Category is required")]
		public Category Category { get; set; }

		[Required(ErrorMessage = "Supplier is required")]
		public int SupplierId { get; set; }

		public bool IsAvailable { get; set; }

        //public c CategoryList { get; set; }
        [ValidateNever]
		public List<SelectListItem> SupplierList { get; set; }

		public string PageTitle { get; set; } = "Edit Product";
	}
}
