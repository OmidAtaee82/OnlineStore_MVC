using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesContract
{
    public interface ICartService
    {

        bool AddToCart(int productId , string userId);
        bool IsProductInCart(int productId , string userId);
        Cart? GetCart(string userId);
        bool RemoveProductCart(string userId, int productId);
        bool IncreaseProductQuantity(string userId, int productId);
        bool DecreaseProductQuantity(string userId, int productId);
        decimal TotalOriginalPrice(string userId);
        decimal? TotalDiscount(string userId);
        decimal? TotalFinalPrice(string userId);
        int GetCartItemsCount(string userId);

    }
}
