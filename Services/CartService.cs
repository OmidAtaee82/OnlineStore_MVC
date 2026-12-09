using Entity;
using ServicesContract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class CartService:ICartService
    {

        private readonly OmidOnlineStoreDB _OnlieStoreDb;

        public CartService(OmidOnlineStoreDB onlieStoreDb)
        {
            _OnlieStoreDb = onlieStoreDb;
        }

        public bool AddToCart(int productId , string userId)
        {

            var cart = _OnlieStoreDb.Carts.FirstOrDefault(x=>x.UserId == userId);

            if(cart == null)
            {
                cart = new Cart()
                {
                    UserId = userId
                };

                _OnlieStoreDb.Carts.Add(cart);
                _OnlieStoreDb.SaveChanges();

            }
            

            var cartItem = _OnlieStoreDb.CartItems
                .FirstOrDefault(x=>x.CartId == cart.Id && x.ProductId == productId);

            var product = _OnlieStoreDb.Products.FirstOrDefault(x=>x.Id == productId);

            if(product == null)
            {
                return false;
            }

            if(cartItem == null)
            {
                cartItem = new CartItem()
                {
                    CartId = cart.Id ,
                    ProductId = productId , 
                    Quantity = 1 , 
                    Price = product.Discount > 0 ? (decimal)product.Discount.Value : product.Price
                    
                };

                _OnlieStoreDb.CartItems.Add(cartItem);

            }
            else
            {
                cartItem.Quantity = cartItem.Quantity + 1;
            }

            _OnlieStoreDb.SaveChanges();
            return true;

        }


        public bool IsProductInCart(int productId, string userId)
        {

            var cart = _OnlieStoreDb.Carts.FirstOrDefault(x=>x.UserId == userId);

            if(cart == null)
            {
                return false;
            }

            bool result = _OnlieStoreDb.CartItems
                .Any(x=>x.ProductId == productId && x.CartId == cart.Id);

            return result;
            

        }

        public Cart? GetCart(string userId)
        {
            return _OnlieStoreDb.Carts
                .Where(x=>x.UserId == userId)
                .Select(x => new Cart
            {
                Id = x.Id,
                CartItems = x.CartItems.Select(y => new CartItem
                {
                    Id = y.Id,
                    ProductId = y.ProductId , 
                    CartId = y.CartId , 
                    Price = y.Price,
                    Quantity = y.Quantity,
                    Product = y.Product
                }).ToList()

            }).FirstOrDefault();
        }


        public bool RemoveProductCart(string userId , int productId)
        {

            var cart = _OnlieStoreDb.Carts.FirstOrDefault(x=>x.UserId == userId);

            if(cart == null)
            {
                return false;
            }

            var product = _OnlieStoreDb.CartItems.FirstOrDefault(x=>x.ProductId == productId && x.CartId == cart.Id);

            if(product != null)
            {
                _OnlieStoreDb.CartItems.Remove(product);
                _OnlieStoreDb.SaveChanges();

                return true;
            }

            return false;

        }


        public bool IncreaseProductQuantity(string userId , int productId)
        {

            var cart = _OnlieStoreDb.Carts.FirstOrDefault(x=>x.UserId == userId);

            if(cart == null)
            {
                return false;
            }

            var cartItem = _OnlieStoreDb.CartItems.FirstOrDefault(x=>x.ProductId == productId && x.CartId == cart.Id);

            if(cartItem != null)
            {
                cartItem.Quantity++;
                _OnlieStoreDb.SaveChanges();

                return true;
            }

            return false;

        }


        public bool DecreaseProductQuantity(string userId , int productId)
        {

            var cart = _OnlieStoreDb.Carts.FirstOrDefault(x => x.UserId == userId);

            if (cart == null)
            {
                return false;
            }

            var cartItem = _OnlieStoreDb.CartItems.FirstOrDefault(x => x.ProductId == productId && x.CartId == cart.Id);

            if(cartItem != null)
            {
                
                if(cartItem.Quantity > 1)
                {
                    cartItem.Quantity--;
                    _OnlieStoreDb.SaveChanges();

                    return true;
                }

                return false;

            }

            return false;

        }


    }
}
