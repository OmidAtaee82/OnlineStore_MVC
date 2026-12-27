using Entity;
using Online_Store.ViewModel.Address;

namespace Online_Store.ViewModel.Cart
{
    public class CartVM
    {

        public AddressVM Address { get; set; } = new AddressVM();

        public Entity.Cart? Cart { get; set; }

        public decimal TotalOriginalPrice { get; set; }
        public decimal? TotalDiscount { get; set; }
        public decimal? TotalFinalPrice { get; set; }

    }
}
