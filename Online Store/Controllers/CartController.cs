using Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Services;
using ServicesContract;
using System.Threading.Tasks;

namespace Online_Store.Controllers
{
    public class CartController : Controller
    {

        private readonly ICartService _cartService;
        private readonly UserManager<ApplicationUser> _userManager;

        public CartController(ICartService cartService , UserManager<ApplicationUser> userManager)
        {
            _cartService = cartService;
            _userManager = userManager;
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(int productId)
        {

            var user = await _userManager.GetUserAsync(User);


            if(user == null)
            {
                return Unauthorized(new
                {
                    success = false , 
                    message = "برای افزودن محصول ابتدا وارد حساب کاربری شوید"
                });
            }

            bool isAdded = _cartService.AddToCart(productId , user.Id);

            if (!isAdded)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "افزودن محصول به سبد خرید ناموفق بود"
                });
            }

            return Json(new
            {
                success = true,
                message = "محصول با موفقیت به سبد خرید اضافه شد"
            });

        }


        [HttpGet]
        [Route("/cart")]
        public async Task<IActionResult> Cart()
        {

            var user = await _userManager.GetUserAsync(User);

            if(user == null)
            {
                Redirect("/account/login");
            }

            var cart = _cartService.GetCart(user.Id);

            return View(cart);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("/cart/delete")]
        public async Task<IActionResult> DeleteProductCart(int productId)
        {

            var user = await _userManager.GetUserAsync(User);

            if(user == null)
            {
                return Redirect("/account/login");
            }

            var remove = _cartService.RemoveProductCart(user.Id , productId);

            if(remove == true)
            {
                return RedirectToAction("Cart");
            }
            else
            {
                return RedirectToAction("Cart");
            }

        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> IncreaseProductQuantity(int productId)
        {

            var user = await _userManager.GetUserAsync(User);

            if(user == null)
            {
                return Redirect("/account/login");
            }

            _cartService.IncreaseProductQuantity(user.Id, productId);

            return RedirectToAction("Cart");

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DecreaseProductQuantity(int productId)
        {

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Redirect("/account/login");
            }

            _cartService.DecreaseProductQuantity(user.Id, productId);

            return RedirectToAction("Cart");

        }

    }
}
