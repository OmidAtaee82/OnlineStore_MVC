using Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Online_Store.ViewModel.Product;
using ServicesContract;

namespace Online_Store.Controllers
{
    public class ProductsController : Controller
    {

        protected readonly IProductService _productService;
        private readonly ICartService _cartService;
        private readonly UserManager<ApplicationUser> _userManager;

        public ProductsController(IProductService product , ICartService cartService , UserManager<ApplicationUser> userManager)
        {
            _productService = product;
            _cartService = cartService;
            _userManager = userManager;
        }

        [Route("/products/{id}")]
        public async Task<IActionResult> Details(int id)
        {
            var product = _productService.GetProduct(id);

            if(product == null)
            {
                return NotFound();
            }

            bool isInCart = false;
            var user = await _userManager.GetUserAsync(User);

            if(user != null)
            {
                isInCart = _cartService.IsProductInCart(product.Id , user.Id);
            }

            var model = new ProductVM();

            model.Id = product.Id;
            model.Name = product.Name;
            model.Description = product.Description;
            model.ProductImage = product.ProductImage;
            model.Price = product.Price;
            model.Discount = product.Discount;
            model.Color = product.Color;
            model.BrandName = product.Brand?.Name;
            model.CategoryName = product.Category?.Name;
            model.IsInCart = isInCart;

            return View(model);
        }
    }
}
