using Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Online_Store.ViewModel.Address;
using Online_Store.ViewModel.Cart;
using Services;
using ServicesContract;
using System.Threading.Tasks;

namespace Online_Store.Controllers
{
    public class CartController : Controller
    {

        private readonly ICartService _cartService;
        private readonly IAddressService _addressService;
        private readonly UserManager<ApplicationUser> _userManager;

        public CartController(ICartService cartService , IAddressService addressService ,  UserManager<ApplicationUser> userManager)
        {
            _cartService = cartService;
            _userManager = userManager;
            _addressService = addressService;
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
            var address = _addressService.GetAddress(user.Id);

            var model = new CartVM
            {

                Cart = cart,

                Address = new AddressVM
                {
                    Province = address?.Province ?? "",
                    City = address?.City,
                    FullAddress = address?.FullAddress ?? "",
                    PhoneNumber = address?.PhoneNumber ?? "",
                    LicensePlate = address?.LicensePlate ?? "",
                    Unit = address?.Unit ?? "",
                    PostalCode = address?.PostalCode ?? "",
                    Provinces = IranLocations.Provinces
                },

                TotalOriginalPrice = _cartService.TotalOriginalPrice(user.Id),
                TotalDiscount = _cartService.TotalDiscount(user.Id),
                TotalFinalPrice = _cartService.TotalFinalPrice(user.Id)
            };

            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveAddress(CartVM model)
        {

            var user = await _userManager.GetUserAsync(User);

            if(user == null)
            {
                return Redirect("/account/login");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.openAddressModal = true;
                return View("Cart" , model);
            }

            var address = new Address()
            {
                Id = model.Address.Id , 
                Province = model.Address.Province , 
                City = model.Address.City , 
                FullAddress = model.Address.FullAddress , 
                PhoneNumber = model.Address.PhoneNumber , 
                LicensePlate = model.Address.LicensePlate , 
                Unit = model.Address.Unit , 
                PostalCode = model.Address.PostalCode
            };

            _addressService.SaveAddress(address , user.Id);

            return RedirectToAction("Cart");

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
