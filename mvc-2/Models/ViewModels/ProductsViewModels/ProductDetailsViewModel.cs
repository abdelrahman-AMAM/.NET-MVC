namespace mvc_2.Models.ViewModels.ProductsViewModels
{
    public class ProductDetailsViewModel
    {
        public string? Name { get; set; }

        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public Category Category { get; set; }
        public bool IsAvailable { get; set; }
        public string PageTitle { get; set; } = "Product Detail";

        public string? SupplierName { get; set; }
    }
}
