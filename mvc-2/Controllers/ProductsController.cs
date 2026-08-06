using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using mvc_2.Data;
using mvc_2.Models;
using mvc_2.Models.ViewModels.ProductsViewModels;

namespace mvc_2.Controllers
{
    public class ProductsController : Controller
    {
        private readonly AppDbContext _context;

        public ProductsController(AppDbContext context)
        {
            _context = context;
        }
        public ActionResult Details(int id)
        {
            var product = _context.Products
                .Include(p => p.Supplier)
                .FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                TempData["ErrorMessage"] = "Product not found!";
                return RedirectToAction("Index");
            }

            var viewModel = new ProductDetailsViewModel
            {
                Name = product.Name,
                Price = product.Price,
                Quantity = product.StockQuantity,
                Category = product.Category,
                IsAvailable = product.IsAvailable,
                SupplierName = product.Supplier?.Name ?? "Unknown",
                PageTitle = product.Name
            };

            return View(viewModel);
        }
        [HttpGet]
        public IActionResult Create()
        {
            var model = new ProductAddViewModel
            {
                SupplierList = _context.Suppliers
                    .Select(s => new SelectListItem
                    {
                        Value = s.SupplierId.ToString(),
                        Text = s.Name
                    }).ToList(),
                PageTitle = "Add New Product"
            };


            return View(model);
        }

        [HttpPost]
        public IActionResult Create(ProductAddViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.SupplierList = _context.Suppliers
                    .Select(s => new SelectListItem
                    {
                        Value = s.SupplierId.ToString(),
                        Text = s.Name
                    }).ToList();
                model.PageTitle = "Add New Product";
                return View(model);
            }

            var product = new Product
            {
                Name = model.Name,
                Category = model.Category.Value,
                Price = model.Price,
                StockQuantity = model.StockQuantity,
                IsAvailable = model.IsAvailable,
                SupplierId = model.SupplierId,
            };

            _context.Products.Add(product);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }



        [HttpGet]
		public IActionResult Edit(int id)
		{
			var product = _context.Products.FirstOrDefault(p => p.Id == id);
			if (product == null)
            {
                TempData["ErrorMessage"] = "can't found";
                return RedirectToAction("Index");
            }
            var viewModel = new ProductEditViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                Category = product.Category,      
                SupplierId = product.SupplierId,
                IsAvailable = product.IsAvailable,

                SupplierList = _context.Suppliers
                .Select(s => new SelectListItem
                {
                    Value = s.SupplierId.ToString(),
                    Text = s.Name
                }).ToList()
            };
            return View(viewModel);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(ProductEditViewModel productEditViewModel)
        {
            if (!ModelState.IsValid)
            {
                productEditViewModel.SupplierList = _context.Suppliers
               .Select(s => new SelectListItem
               {
                   Value = s.SupplierId.ToString(),
                   Text = s.Name,
                   Selected = s.SupplierId == productEditViewModel.SupplierId
               }).ToList();

                productEditViewModel.PageTitle = "Edit Product";
                return View(productEditViewModel);
            }

            var product = _context.Products.FirstOrDefault(p => p.Id == productEditViewModel.Id);
            if (product == null)
            {
                TempData["ErrorMessage"] = "Product not found.";
                return RedirectToAction("Index");
            }

            product.Name = productEditViewModel.Name;
            product.Price = productEditViewModel.Price;
            product.StockQuantity = productEditViewModel.StockQuantity;
            product.Category = productEditViewModel.Category;
            product.IsAvailable = productEditViewModel.IsAvailable;
            product.SupplierId = productEditViewModel.SupplierId;

            _context.Products.Update(product);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Product updated successfully.";
            return RedirectToAction("Index");
        }


        [HttpGet]
        public IActionResult Delete(int id)
        {
            var product = _context.Products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                TempData["ErrorMessage"] = "Product not found.";
                return RedirectToAction("Index");
            }

            return View(product); 
        }
        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var product = _context.Products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                TempData["ErrorMessage"] = "Product not found.";
                return RedirectToAction("Index");
            }

            _context.Products.Remove(product);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Product deleted successfully.";
            return RedirectToAction("Index");
        }








        public async Task<IActionResult> Index(int? supplierId)
        {
            var query = _context.Products.Include(p => p.Supplier).AsQueryable();

            if (supplierId.HasValue)
            {
                query = query.Where(p => p.SupplierId == supplierId.Value);
            }

            var products = await query.ToListAsync();
            return View(products);
        }




    }

}
