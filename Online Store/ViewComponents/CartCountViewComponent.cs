using Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ServicesContract;

namespace Online_Store.ViewComponents
{
    public class CartCountViewComponent: ViewComponent
    {

        private readonly ICartService _cartService;
        private readonly UserManager<ApplicationUser> _userManager;

        public CartCountViewComponent(ICartService cartService , UserManager<ApplicationUser> userManager)
        {
            _cartService = cartService;
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {

            var user = await _userManager.GetUserAsync(HttpContext.User);

            if(user == null)
            {
                return View(0);
            }

            var count = _cartService.GetCartItemsCount(user.Id);

            return View(count);

        }

    }
}
